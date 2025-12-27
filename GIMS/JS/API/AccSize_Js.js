
function BindAccSizeApi(Ctrl, Accessory, args) {
    //Type 1- SAMPLE MERCHANDISER
    //Type 2- PROD MERCHANDISER

    args = args || {};
    args.dropDownWidth = args.dropDownWidth || 400;
    args.dropDownHeight = args.dropDownHeight || 150;
    args.checkboxes = args.checkboxes || false;
    args.width = args.width || 200;
    args.height = args.height || 22;
    args.placeHolder = args.placeHolder || "Size";
    args.searchMode = args.searchMode || "startswith";//"containsignorecase";
    args.autoComplete = args.autoComplete || true;
    args.SelectedValue = args.SelectedValue || 0;
    args.SizeID = args.SizeID || 0;
    args.SizeText = args.SizeText || "";



    var URL = "";
    $.get('/URL.txt', function (data) {
        URL = data;

        URL += "/api/AccSize/?id=" + Accessory + "&SizeID=" + args.SizeID + "&SizeText=" + args.SizeText;

        //var URL = "http://192.168.41.19:97/api/AccSize/" + Accessory;
        //var URL = "http://192.168.41.19:93/api/AccSize/" + Accessory;
        // var URL = "http://localhost:50229/api/Brand/";

        // alert(URL);

        $.ajax({
            dataType: "json",
            url: URL,
            async: false,
        }).success(function (data) {

            var sou = data;
            $("#" + Ctrl).jqxComboBox({
                source: sou, displayMember: "DataValue", valueMember: "DataID", placeHolder: args.placeHolder
                , searchMode: args.searchMode, autoComplete: args.autoComplete
                , checkboxes: args.checkboxes, source: sou, width: args.width, height: args.height,
                dropDownWidth: args.dropDownWidth, dropDownHeight: args.dropDownHeight
            });


            if (args.SelectedValue != "0") {
                $("#" + Ctrl).jqxComboBox('val', args.SelectedValue);
            }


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

            $("#" + Ctrl + " input").keyup(function (event) {

                if (event.which == 13) {

                    var AccSize = $("#" + Ctrl + " input").val().trim();

                    var items = $("#" + Ctrl).jqxComboBox('getItems');

                    var chkcnt = 1;

                    if ($("#" + Ctrl).jqxComboBox('getItems') != null) {
                        $.each(items, function () {
                            if (this.label.toString().toUpperCase() == AccSize.toString().toUpperCase()) {
                                chkcnt = 0;
                            }
                        })
                    }

                    if (chkcnt == 1) {
                        $.get('/URL.txt', function (data) {
                            URL = data;
                            URL += "/api/AccSize/?id=" + Accessory + "&SizeID=" + args.SizeID + "&SizeText=" + AccSize;
                            alert('323');
                            $.get(URL, function (data) {
                                $.each(data, function () {

                                    $("#" + Ctrl).jqxComboBox('addItem', { value: this.DataID, label: this.DataValue });
                                    $("#" + Ctrl).jqxComboBox('val', this.DataID);
                                    $("#" + Ctrl).jqxComboBox('Close');
                                });
                            });
                        });
                    }

                }

            });

        });


        //$.get(URL, function (data) {

        //    var sou = data;
        //    $("#" + Ctrl).jqxComboBox({
        //        source: sou, displayMember: "DataValue", valueMember: "DataID", placeHolder: args.placeHolder
        //        , searchMode: args.searchMode, autoComplete: args.autoComplete
        //        , checkboxes: args.checkboxes, source: sou, width: args.width, height: args.height,
        //        dropDownWidth: args.dropDownWidth, dropDownHeight: args.dropDownHeight
        //    });

        //    if (args.SelectedValue != "0") {
        //        $("#" + Ctrl).jqxComboBox('val', args.SelectedValue);
        //    }

        //    $("#" + Ctrl + " input").focus(function () {
        //        if ($(this).val().trim() == '') {
        //            $("#" + Ctrl).jqxComboBox('clearSelection');
        //        }
        //    });

        //    $("#" + Ctrl + " input").blur(function () {
        //        if ($(this).val().trim() == '') {
        //            $("#" + Ctrl).jqxComboBox('clearSelection');
        //        }
        //    });

        //    $("#" + Ctrl + " input").keyup(function (event) {

        //        if (event.which == 13) {

        //            var AccSize = $("#" + Ctrl + " input").val().trim();

        //            var items = $("#" + Ctrl).jqxComboBox('getItems');

        //            var chkcnt = 1;

        //            if ($("#" + Ctrl).jqxComboBox('getItems') != null) {
        //                $.each(items, function () {
        //                    if (this.label.toString().toUpperCase() == AccSize.toString().toUpperCase()) {
        //                        chkcnt = 0;
        //                    }
        //                })
        //            }

        //            if (chkcnt == 1) {
        //                $.get('/URL.txt', function (data) {
        //                    URL = data;
        //                    URL += "/api/AccSize/?id=" + Accessory + "&SizeID=" + args.SizeID + "&SizeText=" + AccSize;
        //                    alert('323');
        //                    $.get(URL, function (data) {
        //                        $.each(data, function () {

        //                            $("#" + Ctrl).jqxComboBox('addItem', { value: this.DataID, label: this.DataValue });
        //                            $("#" + Ctrl).jqxComboBox('val', this.DataID);
        //                            $("#" + Ctrl).jqxComboBox('Close');
        //                        });
        //                    });
        //                });
        //            }

        //        }

        //    });


        //});



        //$("#" + Ctrl + " input").keyup(function (e) {
        //    if ($(this).val().trim() == '') {
        //        $("#" + Ctrl).jqxComboBox({ selectedIndex: -1 });
        //    }
        //});
    }, 'text');
};

