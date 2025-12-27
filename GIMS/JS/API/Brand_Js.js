
function BindBrandApi(Ctrl, BuyerID, args) {
    args = args || {};
    args.dropDownWidth = args.dropDownWidth || 400;
    args.dropDownHeight = args.dropDownHeight || 150;
    args.checkboxes = args.checkboxes || false;
    args.width = args.width || 200;
    args.height = args.height || 22;
    args.placeHolder = args.placeHolder || "Brand";
    args.searchMode = args.searchMode || "containsignorecase";
    args.autoComplete = args.autoComplete || true;
    args.SelectedValue = args.SelectedValue || 0;

    var URL = "";
    $.get('/URL.txt', function (data) {
        URL = data;


        URL += "/api/Brand/" + BuyerID;

        //var URL = "http://192.168.41.19:97/api/Brand/" + BuyerID;
        // var URL = "http://192.168.41.19:93/api/Brand/" + BuyerID;
        // var URL = "http://localhost:50229/api/Brand/";


        $.get(URL, function (data) {
            var sou = data;


            $("#" + Ctrl).jqxComboBox({
                source: sou, dropDownWidth: args.dropDownWidth, dropDownHeight: args.dropDownHeight, selectedIndex: -1, displayMember: "brand1"
                , valueMember: "id", checkboxes: args.checkboxes, width: args.width, height: args.height
                , placeHolder: args.placeHolder, searchMode: args.searchMode, autoComplete: args.autoComplete, selectionMode: "dropDownList"
            });


            //setTimeout(function () {
            if (args.SelectedValue != 0)
                $("#" + Ctrl).jqxComboBox('val', args.SelectedValue);
            //}, 20)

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



function BindMultiBrandApi(Ctrl, BuyerID, args) {
    args = args || {};
    args.dropDownWidth = args.dropDownWidth || 400;
    args.dropDownHeight = args.dropDownHeight || 150;
    args.checkboxes = args.checkboxes || false;
    args.width = args.width || 200;
    args.height = args.height || 22;
    args.placeHolder = args.placeHolder || "Brand";
    args.searchMode = args.searchMode || "contains";
    args.autoComplete = args.autoComplete || true;
    args.SelectedValue = args.SelectedValue || 0;

    var URL = "";
    $.get('/URL.txt', function (data) {
        URL = data;


        URL += "/api/Brand/" + BuyerID;

        //var URL = "http://192.168.41.19:97/api/Brand/" + BuyerID;
        // var URL = "http://192.168.41.19:93/api/Brand/" + BuyerID;
        // var URL = "http://localhost:50229/api/Brand/";


        $.get(URL, function (data) {
            var sou = data;

            $("#" + Ctrl).igCombo({
                dataSource: sou,
                width: args.width,
                height: args.height,
                dropDownWidth: args.dropDownWidth,
                dropDownHeight: args.dropDownHeight,
                textKey: "DataValue",
                valueKey: "DataID",
                filteringType: "local",
                //    visibleItemsCount: 15,
                filteringCondition: args.searchMode,
                //    autoSelectFirstMatch: false,
                //highlightMatchesMode: "contains",                
                //dropDownOrientation: "bottom",
                // headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                multiSelection: {
                    enabled: args.checkboxes,
                    showCheckboxes: args.checkboxes,
                },
                locale: { placeHolder: args.placeHolder }
            });


        });

        //$("#" + Ctrl + " input").focus(function () {
        //    if ($(this).val().trim() == '') {
        //        $("#" + Ctrl).jqxComboBox('clearSelection');
        //    }
        //});

        //$("#" + Ctrl + " input").blur(function () {
        //    if ($(this).val().trim() == '') {
        //        $("#" + Ctrl).jqxComboBox('clearSelection');
        //    }
        //});

        //$("#" + Ctrl + " input").keyup(function (e) {
        //    if ($(this).val().trim() == '') {
        //        $("#" + Ctrl).jqxComboBox({ selectedIndex: -1 });
        //    }
        //});
    }, 'text');

};
