function BindKeyNoApi(Ctrl, Style, StatusCheck, Status, args) {
    args = args || {};
    args.dropDownWidth = args.dropDownWidth || 400;
    args.dropDownHeight = args.dropDownHeight || 150;
    args.checkboxes = args.checkboxes || false;
    args.disabled = args.disabled || false;

    args.width = args.width || 200;
    args.height = args.height || 22;
    args.placeHolder = args.placeHolder || "Key Number";
    args.searchMode = args.searchMode || "containsignorecase";
    args.autoComplete = args.autoComplete || true;
    args.OrderType = args.OrderType || 0;
    args.SelectedValue = args.SelectedValue || "";

    var URL = "";
    $.get('/URL.txt', function (data) {
        URL = data;


        URL += "/api/ExportOrderDetail/";

        //var URL = "http://192.168.41.19:93/api/ExportOrderDetail/";
        //var URL = "http://192.168.41.19:93/api/ExportOrderDetail/";
        // var URL = "http://localhost:50229/api/style/";

        if (StatusCheck == 0)
            URL += "?Style=" + Style + "&StatusCheck=0&Status=0&OrderType=" + args.OrderType;

        if (StatusCheck == 1)
            URL += "?Style=" + Style + "&StatusCheck=" + StatusCheck + "&Status=" + Status + "&OrderType=" + args.OrderType;

        $.get(URL, function (data) {
            var sou = data;

            // alert(sou);

            $("#" + Ctrl).jqxComboBox({
                dropDownWidth: args.dropDownWidth, dropDownHeight: args.dropDownHeight, selectedIndex: -1, displayMember: "DataValue"
                , valueMember: "DataID", checkboxes: args.checkboxes, source: sou, width: args.width, height: args.height
               , placeHolder: args.placeHolder, searchMode: args.searchMode, autoComplete: args.autoComplete, disabled: args.disabled
            });

            if (args.SelectedValue != "" && args.SelectedValue != "0") {
                $("#" + Ctrl).jqxComboBox('val', args.SelectedValue);
            }

        });

        $("#" + Ctrl + " input").focus(function () {
            if ($(this).val().trim() == '') {
                $("#" + Ctrl).jqxComboBox('clearSelection');
            }
        });

        $("#" + Ctrl + " input").blur(function () {
            if ($(this).val().trim() == '') {
                $("#" + Ctrl).jqxComboBox('clearSelection');
            }
        });

        //$("#" + Ctrl + " input").keyup(function (e) {
        //    if ($(this).val().trim() == '') {
        //        $("#" + Ctrl).jqxComboBox({ selectedIndex: -1 });
        //    }
        //});
    }, 'text');
};

function BindMultiKeyNoApi(Ctrl, Style, StatusCheck, Status, args) {   
    args = args || {};
    args.dropDownWidth = args.dropDownWidth || 400;
    args.dropDownHeight = args.dropDownHeight || 150;
    args.checkboxes = args.checkboxes || false;
    args.disabled = args.disabled || false;

    args.width = args.width || 200;
    args.height = args.height || 22;
    args.placeHolder = args.placeHolder || "Key Number";
    args.searchMode = args.searchMode || "containsignorecase";
    args.autoComplete = args.autoComplete || true;
    args.OrderType = args.OrderType || 0;
    args.SelectedValue = args.SelectedValue || "";
    args.SelectedAll = args.SelectedAll || false;

    var URL = "";
    $.get('/URL.txt', function (data) {
        URL = data;


        URL += "/api/ExportOrderDetail/";

        //var URL = "http://192.168.41.19:93/api/ExportOrderDetail/";
        //var URL = "http://192.168.41.19:93/api/ExportOrderDetail/";
        // var URL = "http://localhost:50229/api/style/";

        if (StatusCheck == 0)
            URL += "?Style=" + Style + "&StatusCheck=0&Status=0&OrderType=" + args.OrderType;

        if (StatusCheck == 1)
            URL += "?Style=" + Style + "&StatusCheck=" + StatusCheck + "&Status=" + Status + "&OrderType=" + args.OrderType;
               
            $.get(URL, function (data) {
                var sou = data;
                //  var Ctrl = 'DDLKeyNumber';

                $("#" + Ctrl).igCombo({
                    dataSource: sou,
                    width: args.width,
                    height: args.height,
                    dropDownWidth: args.dropDownWidth,
                    dropDownHeight: args.dropDownHeight,

                    textKey: "DataValue",
                    valueKey: "DataID",
                    filteringType: "local",
                    filteringCondition: "contains",
                    highlightMatchesMode: "contains",
                    placeHolder: "Please select a Item",
                    dropDownOrientation: "bottom",
                    headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;display:" + (args.SelectedAll == true ? 'block' : 'none') + " '><input type='checkbox' id='ChkDDlCheckAllKeyNumber' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                    itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
                    footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                    multiSelection: {
                        enabled: args.checkboxes,
                        showCheckboxes: args.checkboxes,
                    },

                });

                setTimeout(function () {
                    if (args.SelectedValue != 0)
                        $("#" + Ctrl).igCombo('value', args.SelectedValue);

                    $('#ChkDDlCheckAllKeyNumber').prop('checked', false);
                    $('#ChkDDlCheckAllKeyNumber').change(function () {
                        try {
                            SelectAllKeyNo();
                        }
                        catch (err) {

                        }
                    });


                }, 1000);

            });

    }, 'text');
}
function CheckedAllItems(Ctrl, CtrlDDL) {

    if ($(Ctrl).prop('checked')) {
        $("#" + CtrlDDL).igCombo("selectAll");
    }
    else {
        $("#" + CtrlDDL).igCombo("deselectAll");
    }
}