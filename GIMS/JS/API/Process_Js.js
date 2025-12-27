
function BindProcessApi(Ctrl, args) {
    //Type 1- SAMPLE MERCHANDISER
    //Type 2- PROD MERCHANDISER

    args = args || {};
    args.dropDownWidth = args.dropDownWidth || 400;
    args.dropDownHeight = args.dropDownHeight || 150;
    args.checkboxes = args.checkboxes || false;
    args.width = args.width || 200;
    args.height = args.height || 22;
    args.placeHolder = args.placeHolder || "Process";
    args.searchMode = args.searchMode || "containsignorecase";
    args.autoComplete = args.autoComplete || true;

    var URL = "";
    $.get('/URL.txt', function (data) {
        URL = data;


        URL += "/api/Process/";

        // var URL = "http://localhost:50229/api/Brand/";

        $.get(URL, function (data) {
            var sou = data;
            $("#" + Ctrl).jqxComboBox({
                dropDownWidth: args.dropDownWidth, dropDownHeight: args.dropDownHeight, selectedIndex: -1, displayMember: "Process_Type"
                , valueMember: "Process_Type", checkboxes: args.checkboxes, source: sou, width: args.width, height: args.height
                , placeHolder: args.placeHolder, searchMode: args.searchMode, autoComplete: args.autoComplete

            });
        });

        $("#" + Ctrl + " input").focus(function () {
            if ($(this).val().trim() == '') {
                $("#" + Ctrl).jqxComboBox('clearSelection');
            }
        });

        $("#" + Ctrl + " input").blur(function () {
            if ($(this).val().trim() == '') {
                //$("#" + Ctrl).jqxComboBox('val', "0");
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
