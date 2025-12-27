//PartyType = 1 --Buyer
//PartyType = 2 --Fabric Supplier Local
//PartyType = 3 --Accessory Supplier Local
//PartyType = 4 --Fabric Supplier Import
//PartyType = 5 --Accessory Supplier Import

function BindPartyApi(Crtl, PartyType, args) {
    args = args || {};
    args.dropDownWidth = args.dropDownWidth || 400;
    args.dropDownHeight = args.dropDownHeight || 150;
    args.checkboxes = args.checkboxes || false;
    args.width = args.width || 200;
    args.height = args.height || 22;
    args.placeHolder = args.placeHolder || '';
    args.searchMode = args.searchMode || 'containsignorecase';
    args.autoComplete = args.autoComplete || false;

    var URL = "";
    $.get('/URL.txt', function (data) {
        URL = data;


        URL += "/api/Buyer/" + PartyType;

        //var URL = "http://192.168.41.19:97/api/Buyer/" + PartyType;
        //var URL = "http://192.168.41.19:93/api/Buyer/" + PartyType;
        // var URL = "http://localhost:50229/api/style/";

        $.get(URL, function (data) {
            var sou = data;
            $("#" + Crtl).jqxComboBox({
                dropDownWidth: args.dropDownWidth, dropDownHeight: args.dropDownHeight, selectedIndex: -1, displayMember: "Alias"
                , valueMember: "Id", checkboxes: args.checkboxes, source: sou, width: args.width, height: args.height
                , placeHolder: args.placeHolder, searchMode: args.searchMode, autoComplete: args.autoComplete, selectionMode: "dropDownList"
            });

            $("#" + Crtl + " input").focus(function () {
                if ($(this).val().trim() == '') {
                    //   $(this).val('');
                    $("#" + Crtl).jqxComboBox('clearSelection');
                }
            });

            $("#" + Crtl + " input").keyup(function () {
                if ($(this).val().trim() == '') {
                    //  $("#" + Crtl).jqxComboBox('val', "0");
                    $("#" + Crtl).jqxComboBox('clearSelection');
                }
            });



        });

    }, 'text');

};


function BindMultiPartyApi(Ctrl, PartyType, args) {

    args = args || {};
    args.dropDownWidth = args.dropDownWidth || 400;
    args.dropDownHeight = args.dropDownHeight || 400;
    args.checkboxes = args.checkboxes || false;
    args.width = args.width || 200;
    args.height = args.height || 22;
    args.placeHolder = args.placeHolder || '';
    args.searchMode = args.searchMode || 'contains';
    args.autoComplete = args.autoComplete || false;
    args.visibleItemsCount = args.visibleItemsCount || 15;
    PartyType = PartyType || 1;

    var URL = "";
    $.get('/URL.txt', function (data) {
        URL = data.trim();
        URL += "/api/Buyer/" + PartyType;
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
                //autoComplete: autoComplete,
                //    visibleItemsCount: 15,
                filteringCondition: args.searchMode,
              //  autoSelectFirstMatch: true,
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




            //$("#" + Crtl).jqxComboBox({
            //    dropDownWidth: args.dropDownWidth, dropDownHeight: args.dropDownHeight, selectedIndex: -1, displayMember: "Alias"
            //    , valueMember: "Id", checkboxes: args.checkboxes, source: sou, width: args.width, height: args.height
            //    , placeHolder: args.placeHolder, searchMode: args.searchMode, autoComplete: args.autoComplete, selectionMode: "dropDownList"

            //});
        });


    }, 'text');

};


