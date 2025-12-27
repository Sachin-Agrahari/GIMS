const fetchPrintdata = async(url) => {
            let result = await fetch(url); 
           return await result.json();
 
}

function setPrintCombo(Ctrl, args, data) {
}

  function BindPrintApi(Ctrl, args) {
    args = args || {};
    args.dropDownWidth = args.dropDownWidth || 400;
    args.dropDownHeight = args.dropDownHeight || 150;
    args.checkboxes = args.checkboxes || false;
    args.width = args.width || 200;
    args.height = args.height || 22;
    args.placeHolder = args.placeHolder || "Print";
    args.searchMode = args.searchMode || "containsignorecase";
    args.autoComplete = args.autoComplete || true;
    args.SelectedValue = args.SelectedValue || 0;
    args.selectionMode = args.selectionMode || "dropDownList";

    var URL = "";
    var MainURL = "";
    $.get('/URL.txt', function (data) {
        URL = data;
        MainURL = URL;

        URL += "/api/Print/";

        //var URL = "http://192.168.41.19:93/api/Print/";
        // var URL = "http://localhost:50229/api/Brand/";

        var chkcnt = 1;

        if ($("#" + Ctrl).jqxComboBox('getItems') != null) {
            var items = $("#" + Ctrl).jqxComboBox('getItems');
            $.each(items, function () {
                if (this.value == args.SelectedValue) {
                    chkcnt = 0;
                }
            })
        }

        if (args.SelectedValue != "0") {
            URL += "?active=0&PrintName=&id=" + args.SelectedValue;

        }

        if (chkcnt == 1) {
         //   $.get(URL, function (data) {

            var PrintObject = localStorage.getItem("PrintObject")

            if (PrintObject == null) {
                $.ajax({
                    dataType: "json",
                    url: URL,
                    async: false,
                    context: document.body
                }).success(function (data) {
                    var sou = data;

                    if (args.SelectedValue == "0") {
                        $("#" + Ctrl).jqxComboBox({
                            dropDownWidth: args.dropDownWidth, dropDownHeight: args.dropDownHeight, selectedIndex: -1, displayMember: "Print1"
                            , valueMember: "id", checkboxes: args.checkboxes, source: sou, width: args.width, height: args.height
                            , placeHolder: args.placeHolder, searchMode: args.searchMode, autoComplete: args.autoComplete
                            , selectionMode: args.selectionMode
                        });
                    }
                    else {

                        $("#" + Ctrl).jqxComboBox('addItem', { value: sou[0]['id'], label: sou[0]['Print1'] });
                    }

                    localStorage.setItem("PrintObject", JSON.stringify(data));
                });

            }
            else {
                data = JSON.parse(PrintObject);
                var sou = data;

                if (args.SelectedValue == "0") {
                    $("#" + Ctrl).jqxComboBox({
                        dropDownWidth: args.dropDownWidth, dropDownHeight: args.dropDownHeight, selectedIndex: -1, displayMember: "Print1"
                        , valueMember: "id", checkboxes: args.checkboxes, source: sou, width: args.width, height: args.height
                        , placeHolder: args.placeHolder, searchMode: args.searchMode, autoComplete: args.autoComplete
                        , selectionMode: args.selectionMode
                    });
                }
                else {

                    $("#" + Ctrl).jqxComboBox('addItem', { value: sou[0]['id'], label: sou[0]['Print1'] });
                }
            }


        
                if (args.SelectedValue != "0")
                    $("#" + Ctrl).jqxComboBox('val', args.SelectedValue);
           // });
        }
        else
            $("#" + Ctrl).jqxComboBox('val', args.SelectedValue);

        $("#" + Ctrl + " input").keyup(function (event) {

            var dv_Print = $("#" + Ctrl + " input").val();

            if (event.which == 13 && dv_Print != "" && dv_Print != "0") {

                var items = $("#" + Ctrl).jqxComboBox('getItems');

                var chkcnt = 1;

                if ($("#" + Ctrl).jqxComboBox('getItems') != null) {
                    $.each(items, function () {
                        if (this.label.toString().toUpperCase().trim() == dv_Print.toString().toUpperCase().trim()) {
                            chkcnt = 0;
                        }
                    })
                }

                if (chkcnt == 1) {

                    var URLPrint = MainURL + "/api/Print/?active=0&PrintName=" + dv_Print + "&id=0";

                    $.get(URLPrint, function (data) {
                        var sou = data;
                        $("#" + Ctrl).jqxComboBox('addItem', { value: sou[0]['id'], label: sou[0]['Print1'] });
                        $("#" + Ctrl).jqxComboBox('val', sou[0]['id']);
                        $("#" + Ctrl).jqxComboBox('Close');
                    });

                }

            }
        })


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

