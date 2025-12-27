
function BindUserApi(Ctrl, Type, args) {
    //Type 1- SAMPLE MERCHANDISER
    //Type 2- PROD MERCHANDISER

    args = args || {};
    args.dropDownWidth = args.dropDownWidth || 400;
    args.dropDownHeight = args.dropDownHeight || 150;
    args.checkboxes = args.checkboxes || false;
    args.width = args.width || 200;
    args.height = args.height || 22;
    args.placeHolder = args.placeHolder || "User";
    args.searchMode = args.searchMode || "containsignorecase";
    args.autoComplete = args.autoComplete || true;
    args.SelectedValue = args.SelectedValue || 0;
    args.selectionMode = args.selectionMode || "";

    var URL = "";
    $.get('/URL.txt', function (data) {
        URL = data;


        URL += "/api/User/" + Type;

        //var URL = "http://192.168.41.19:93/api/User/" + Type;
        // var URL = "http://localhost:50229/api/Brand/";

        $.get(URL, function (data) {
            var sou = data;
            $("#" + Ctrl).jqxComboBox({
                source: sou, displayMember: "User", valueMember: "id"
                , dropDownHeight: args.dropDownHeight, dropDownWidth: args.dropDownWidth, selectedIndex: -1, checkboxes: args.checkboxes
                , width: args.width, height: args.height, placeHolder: args.placeHolder, searchMode: args.searchMode, autoComplete: args.autoComplete
            });

          
        });

        setTimeout(function () {
            var items = $("#" + Ctrl).jqxComboBox('getItems');

            var chkcnt = 1;

            if ($("#" + Ctrl).jqxComboBox('getItems') != null) {
                $.each(items, function () {
                    if (this.value == args.SelectedValue) {
                        $("#" + Ctrl).jqxComboBox('val', args.SelectedValue);
                    }
                })
            }

        }, 500);


        $("#" + Ctrl + " input").focus(function () {
            if ($(this).val().trim() == '') {
                $("#" + Ctrl).jqxComboBox('clearSelection');
            }
        });


        $("#" + Ctrl + " input").blur(function () {
            if ($(this).val().trim() == '') {
                $("#" + Ctrl).jqxComboBox('clearSelection');

                //$("#" + Ctrl).jqxComboBox('val', "0");
            }
        });

        //$("#" + Ctrl + " input").keyup(function (e) {
        //    if ($(this).val().trim() == '') {
        //        $("#" + Ctrl).jqxComboBox({ selectedIndex: -1 });
        //    }
        //});

    }, 'text');
};


function BindUserMultiApi(Ctrl, Type, args) {
    //Type 1- SAMPLE MERCHANDISER
    //Type 2- PROD MERCHANDISER

    args = args || {};
    args.dropDownWidth = args.dropDownWidth || 400;
    args.dropDownHeight = args.dropDownHeight || 150;
    args.checkboxes = args.checkboxes || false;
    args.width = args.width || 200;
    args.height = args.height || 22;
    args.placeHolder = args.placeHolder || "User";
    args.searchMode = args.searchMode || "containsignorecase";
    args.autoComplete = args.autoComplete || true;
    args.SelectedValue = args.SelectedValue || 0;
    args.selectionMode = args.selectionMode || "";

    var URL = "";
    $.get('/URL.txt', function (data) {
        URL = data;


        URL += "/api/User/" + Type;

        //var URL = "http://192.168.41.19:93/api/User/" + Type;
        // var URL = "http://localhost:50229/api/Brand/";

        $.get(URL, function (data) {
            var sou = data;      

            var options = {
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
                locale: { placeHolder: args.placeHolder, noMatchFoundText: "Data selection Incorrect" },
                dropDownOrientation: "bottom",
                headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;display:" + (args.checkboxes == true ? 'block' : 'none') + " '><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",

                multiSelection: {
                    enabled: args.checkboxes,
                    showCheckboxes: args.checkboxes,
                },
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
