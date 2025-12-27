
function BindAccTypeApi(Ctrl, Accessory, args) {
    //Type 1- SAMPLE MERCHANDISER
    //Type 2- PROD MERCHANDISER

    args = args || {};
    args.dropDownWidth = args.dropDownWidth || 400;
    args.dropDownHeight = args.dropDownHeight || 150;
    args.checkboxes = args.checkboxes || false;
    args.width = args.width || 200;
    args.height = args.height || 22;
    args.placeHolder = args.placeHolder || "Type";
    args.searchMode = args.searchMode || "containsignorecase";
    args.autoComplete = args.autoComplete || true;
    args.SelectedValue = args.SelectedValue || 0;

    var URL = "";
    $.get('/URL.txt', function (data) {
        URL = data;

        URL += "/api/Type/" + Accessory;

        //var URL = "http://192.168.41.19:97/api/Type/" + Accessory;
        //var URL = "http://192.168.41.19:93/api/Type/" + Accessory;
        // var URL = "http://localhost:50229/api/Brand/";

        $.get(URL, function (data) {
            var sou = data;
            $("#" + Ctrl).jqxComboBox({
                source: sou, dropDownWidth: args.dropDownWidth, dropDownHeight: args.dropDownHeight, displayMember: "TYPE1"
                , valueMember: "id", checkboxes: args.checkboxes, width: args.width, height: args.height, selectedIndex: -1
                , placeHolder: args.placeHolder, searchMode: args.searchMode, autoComplete: args.autoComplete

            });

            if (args.SelectedValue != "0") {
                $("#" + Ctrl).jqxComboBox('val', args.SelectedValue);
            }

        });

        $("#" + Ctrl + " input").focus(function () {
            if ($(this).val().trim() == '') {
                $("#" + Ctrl).jqxComboBox('clearSelection');
            }
        });

        $("#" + Ctrl + " input").keyup(function () {
            if ($(this).val().trim() == '') {
                //  $("#" + Ctrl).jqxComboBox('val', "0");
                $("#" + Ctrl).jqxComboBox('clearSelection');
            }
        });


        //$("#" + Ctrl + " input").blur(function () {
        //    if ($(this).val().trim() == '') {
        //        $("#" + Ctrl).jqxComboBox('val', "0");
        //    }
        //});

        //$("#" + Ctrl + " input").keyup(function (e) {
        //    if ($(this).val().trim() == '') {
        //        $("#" + Ctrl).jqxComboBox({ selectedIndex: -1 });
        //    }
        //});

    }, 'text');
};

function BindAccTypeMultiApi(Ctrl, Accessory, args) {
    //Type 1- SAMPLE MERCHANDISER
    //Type 2- PROD MERCHANDISER

    args = args || {};
    args.dropDownWidth = args.dropDownWidth || 400;
    args.dropDownHeight = args.dropDownHeight || 150;
    args.checkboxes = args.checkboxes || false;
    args.width = args.width || 200;
    args.height = args.height || 22;
    args.placeHolder = args.placeHolder || "Type";
    args.searchMode = args.searchMode || "containsignorecase";
    args.autoComplete = args.autoComplete || true;
    args.SelectedValue = args.SelectedValue || 0;
    args.selectionMode = args.selectionMode || "";

    var URL = "";
    $.get('/URL.txt', function (data) {
        URL = data;


        URL += "/api/Type/" + Accessory;

        //var URL = "http://192.168.41.19:93/api/User/" + Type;
        // var URL = "http://localhost:50229/api/Brand/";

        $.get(URL, function (data) {
            var sou = data;

            var options = {
                dataSource: sou,
                //width: args.width,
                //height: args.height,
                //dropDownWidth: args.dropDownWidth,
                //dropDownHeight: args.dropDownHeight,
                textKey: "DataValue",
                valueKey: "DataID",
                //filteringType: "local",
                //filteringCondition: "contains",
                //highlightMatchesMode: "contains",
                //locale: { placeHolder: args.placeHolder, noMatchFoundText: "Data selection Incorrect" },
                //dropDownOrientation: "bottom",
                //headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;display:" + (args.checkboxes == true ? 'block' : 'none') + " '><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                //footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                //itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",

                //multiSelection: {
                //    enabled: args.checkboxes,
                //    showCheckboxes: args.checkboxes,
                //},
            };


            $("#" + Ctrl).igCombo(options);

            /// setTimeout(function () {
            $("#" + Ctrl).igCombo('value', args.SelectedValue);
            //  }, 1000);

            $('.ui-igcombo-field').keyup(function (e) {
                if (e.keyCode == 13) {
                    StyleChangeEvent(13, Ctrl, Buyer);
                    e.preventDefault();
                    e.stopPropagation();
                }
            });


        });


    }, 'text');
};

function CheckedAllItems(Ctrl, CtrlDDL) {

    if ($(Ctrl).prop('checked')) {
        $("#" + CtrlDDL).igCombo("selectAll");
    }
    else {
        $("#" + CtrlDDL).igCombo("deselectAll");
    }
}
