
function BindColourApi(Ctrl, args) {

    args = args || {};
    args.dropDownWidth = args.dropDownWidth || 400;
    args.dropDownHeight = args.dropDownHeight || 150;
    args.checkboxes = args.checkboxes || false;
    args.width = args.width || 200;
    args.height = args.height || 22;
    args.placeHolder = args.placeHolder || "Colour";
    args.searchMode = args.searchMode || "startswithignorecase";// "containsignorecase";
    if (args.autoComplete != false)
        args.autoComplete = args.autoComplete || true;
    args.SelectedValue = args.SelectedValue || 0;
    args.selectionMode = args.selectionMode || "dropDownList";


    var URL = "";
    var MainURL = "";
    $.get('/URL.txt', function (data) {
        URL = data;
        MainURL = URL;
     //   URL += "/api/Colour/";

        URL += "/api/Colour/GetColoursAutoComplete";

        const source = {
            datatype: "json",
            datafields: [
                { name: "DataID" },
                { name: "DataValue" }
            ],
            url: URL,
            data: { search: "" }, // Initial empty search
            processdata: function (data) {
                // Modify the data sent to the server on each request
                data.search = $("#" + Ctrl).jqxComboBox("val");
                data.colourids = args.SelectedValue; 
            }
        };

        const dataAdapter = new $.jqx.dataAdapter(source, {
            autoBind: false,
            formatData: function (data) {
                // Append the search term to the server request
                data.search = $("#" + Ctrl).jqxComboBox("val");
                data.colourids = args.SelectedValue; 
                return data;
            }
        });

        // Initialize the jqxComboBox
        $("#" + Ctrl).jqxComboBox({
            source: dataAdapter,
            width: 250,
            height: 25,
            displayMember: "DataValue",
            valueMember: "DataID",
            searchMode: "contains", // Enable autocomplete behavior
            remoteAutoComplete: true, // Automatically fetch data
            renderer: function (index, label, value) {
                return `<div style="padding: 5px;">${label}</div>`;
            }
        });

        // Refresh data on typing
        $("#" + Ctrl).on("keyup", function () {
            dataAdapter.dataBind(); // Trigger a new request to the server
        });
         
        // Set the value after data binding is complete
        //$("#" + Ctrl).on("bindingComplete", function () {
        //    console.log("Data Binding Complete. Setting SelectedValue:", args.selectedValue);
        //    if (args.selectedValue) {
        //        $("#" + Ctrl).jqxComboBox("val", args.selectedValue); // Set selected value
        //    }
        //});

        // Trigger initial data load
       // dataAdapter.dataBind();
        setTimeout(function () {
            $("#" + Ctrl).jqxComboBox('val', args.SelectedValue);
        }, 500)
     
        //var items = $("#" + Ctrl).jqxComboBox('getItems');

        //var chkcnt = 1;

        //if ($("#" + Ctrl).jqxComboBox('getItems') != null) {
        //    $.each(items, function () {
        //        if (this.value == args.SelectedValue) {
        //            chkcnt = 0;
        //        }
        //    })
        //}

        //if (args.SelectedValue != "0") {
        //    URL += "?active=0&ColourName= &id=" + args.SelectedValue;
        //}

        ////var URL = "http://192.168.41.19:97/api/Colour/"
        ////var URL = "http://192.168.41.19:93/api/Colour/"
        //// var URL = "http://localhost:50229/api/Brand/";
        //if (chkcnt == 1) {


        //    $.ajax({
        //        dataType: "json",
        //        url: URL,
        //        async: false,
        //        context: document.body
        //    }).success(function (data) {
        //        var sou = data;
        //        if (args.SelectedValue == "0") {
        //            $("#" + Ctrl).jqxComboBox({
        //                dropDownWidth: args.dropDownWidth, dropDownHeight: args.dropDownHeight, selectedIndex: -1, displayMember: "DataValue"
        //                , valueMember: "DataID", checkboxes: args.checkboxes, source: sou, width: args.width, height: args.height
        //                , placeHolder: args.placeHolder, searchMode: args.searchMode, autoComplete: args.autoComplete
        //                , selectionMode: args.selectionMode
        //            });
        //        }
        //        else {
        //            $("#" + Ctrl).jqxComboBox('addItem', { value: sou[0]['DataID'], label: sou[0]['DataValue'] });
        //        }
        //        if (args.SelectedValue != "0")
        //            $("#" + Ctrl).jqxComboBox('val', args.SelectedValue);

        //        $("#" + Ctrl + " input").keyup(function (event) {

        //            var dv_Color = $("#" + Ctrl + " input").val();

        //            if (event.which == 13 && dv_Color != "" && dv_Color != "0") {

        //                var items = $("#" + Ctrl).jqxComboBox('getItems');

        //                var chkcnt = 1;

        //                if ($("#" + Ctrl).jqxComboBox('getItems') != null) {
        //                    $.each(items, function () {
        //                        if (this.label.toString().toUpperCase().trim() == dv_Color.toString().toUpperCase().trim()) {
        //                            chkcnt = 0;
        //                        }
        //                    })
        //                }

        //                if (chkcnt == 1) {

        //                    var URLPrint = MainURL + "/api/Colour/?active=0&ColourName=" + dv_Color + "&id=0";

        //                    $.get(URLPrint, function (data) {
        //                        var sou = data;
        //                        $("#" + Ctrl).jqxComboBox('addItem', { value: sou[0]['DataID'], label: sou[0]['DataValue'] });
        //                        $("#" + Ctrl).jqxComboBox('val', sou[0]['DataID']);
        //                        $("#" + Ctrl).jqxComboBox('Close');
        //                    });

        //                }

        //            }
        //        })

        //        $("#" + Ctrl + " input").focus(function () {
        //            if ($(this).val().trim() == ' ') {
        //                $("#" + Ctrl).jqxComboBox('clearSelection');
        //            }
        //        });

        //        $("#" + Ctrl + " input").blur(function () {
        //            if ($(this).val().trim() == '') {
        //                $("#" + Ctrl).jqxComboBox('clearSelection');
        //            }
        //        });
        //    });



            //$.get(URL, function (data) {

            //    var sou = data;
            //    if (args.SelectedValue == "0") {
            //        $("#" + Ctrl).jqxComboBox({
            //            dropDownWidth: args.dropDownWidth, dropDownHeight: args.dropDownHeight, selectedIndex: -1, displayMember: "DataValue"
            //            , valueMember: "DataID", checkboxes: args.checkboxes, source: sou, width: args.width, height: args.height
            //            , placeHolder: args.placeHolder, searchMode: args.searchMode, autoComplete: args.autoComplete
            //            , selectionMode: args.selectionMode
            //        });
            //    }
            //    else {
            //        $("#" + Ctrl).jqxComboBox('addItem', { value: sou[0]['DataID'], label: sou[0]['DataValue'] });
            //    }
            //    if (args.SelectedValue != "0")
            //        $("#" + Ctrl).jqxComboBox('val', args.SelectedValue);

            //    $("#" + Ctrl + " input").keyup(function (event) {

            //        var dv_Color = $("#" + Ctrl + " input").val();

            //        if (event.which == 13 && dv_Color != "" && dv_Color != "0") {

            //            var items = $("#" + Ctrl).jqxComboBox('getItems');

            //            var chkcnt = 1;

            //            if ($("#" + Ctrl).jqxComboBox('getItems') != null) {
            //                $.each(items, function () {
            //                    if (this.label.toString().toUpperCase().trim() == dv_Color.toString().toUpperCase().trim()) {
            //                        chkcnt = 0;
            //                    }
            //                })
            //            }

            //            if (chkcnt == 1) {

            //                var URLPrint = MainURL + "/api/Colour/?active=0&ColourName=" + dv_Color + "&id=0";

            //                $.get(URLPrint, function (data) {
            //                    var sou = data;
            //                    $("#" + Ctrl).jqxComboBox('addItem', { value: sou[0]['DataID'], label: sou[0]['DataValue'] });
            //                    $("#" + Ctrl).jqxComboBox('val', sou[0]['DataID']);
            //                    $("#" + Ctrl).jqxComboBox('Close');
            //                });

            //            }

            //        }
            //    })

            //    $("#" + Ctrl + " input").focus(function () {
            //        if ($(this).val().trim() == ' ') {
            //            $("#" + Ctrl).jqxComboBox('clearSelection');
            //        }
            //    });

            //    $("#" + Ctrl + " input").blur(function () {
            //        if ($(this).val().trim() == '') {
            //            $("#" + Ctrl).jqxComboBox('clearSelection');
            //        }
            //    });

            //}).fail(function () {
            //    alert("Data error. Re-login");
            //});
        //}
        //else
        //    $("#" + Ctrl).jqxComboBox('val', args.SelectedValue);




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

function BindColourApi_Class(Ctrl, args) {

    args = args || {};
    args.dropDownWidth = args.dropDownWidth || 400;
    args.dropDownHeight = args.dropDownHeight || 150;
    args.checkboxes = args.checkboxes || false;
    args.width = args.width || 200;
    args.height = args.height || 22;
    args.placeHolder = args.placeHolder || "Colour";
    args.searchMode = args.searchMode || "startswithignorecase";// "containsignorecase";
    if (args.autoComplete != false)
        args.autoComplete = args.autoComplete || true;
    args.SelectedValue = args.SelectedValue || 0;
    args.selectionMode = args.selectionMode || "dropDownList";
    args.CallBack = args.CallBack || null;

    var URL = "";
    var MainURL = "";
    $.get('/URL.txt', function (data) {
        URL = data;
        MainURL = URL;
        URL += "/api/Colour/";

        var items = $("." + Ctrl).jqxComboBox('getItems');

        var chkcnt = 1;

        if ($("." + Ctrl).jqxComboBox('getItems') != null) {

            $.each(items, function () {
                if (this.value == args.SelectedValue) {
                    chkcnt = 0;
                }
            })
        }

        if (args.SelectedValue != "0") {
            URL += "?active=0&ColourName= &id=" + args.SelectedValue;

        }

        //var URL = "http://192.168.41.19:97/api/Colour/"
        //var URL = "http://192.168.41.19:93/api/Colour/"
        // var URL = "http://localhost:50229/api/Brand/";


        if (chkcnt == 1) {

            $.get(URL, function (data) {
                var sou = data;
                if (args.SelectedValue == "0") {
                    $("." + Ctrl).jqxComboBox({
                        dropDownWidth: args.dropDownWidth, dropDownHeight: args.dropDownHeight, selectedIndex: -1, displayMember: "DataValue"
                        , valueMember: "DataID", checkboxes: args.checkboxes, source: sou, width: args.width, height: args.height
                        , placeHolder: args.placeHolder, searchMode: args.searchMode, autoComplete: args.autoComplete
                        , selectionMode: args.selectionMode

                    });

                    if (args.CallBack != null)
                        args.CallBack();
                }
                else {
                    $("." + Ctrl).jqxComboBox('addItem', { value: sou[0]['DataID'], label: sou[0]['DataValue'] });
                }

            });


        }
        else
            $("." + Ctrl).jqxComboBox('val', args.SelectedValue);


    }, 'text');

};

