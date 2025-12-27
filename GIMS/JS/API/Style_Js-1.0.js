function BindApiStyle(Ctrl, Buyer, StatusCheck, Status, args) {
    args = args || {};
    args.dropDownWidth = args.dropDownWidth || 400;
    args.dropDownHeight = args.dropDownHeight || 150;
    args.checkboxes = args.checkboxes || false;
    args.width = args.width || 200;
    args.CreateStyle = args.CreateStyle || false;
    args.disabled = args.disabled || false;

    args.placeHolder = args.placeHolder || "Style";
    args.searchMode = args.searchMode || "containsignorecase";
    args.autoComplete = args.autoComplete || true;
    args.height = args.height || 22;
    args.SelectedValue = args.SelectedValue || 0;
    args.StyleType = args.StyleType || 0;

    var URL = "";
    var MainURL = "";

    $.get('/URL.txt', function (data) {

        //  $("#" + Ctrl + " input").unbind('keyup');
        URL = data;
        URL += "/api/style/";
        MainURL = URL;

        //var URL = "http://192.168.41.19:93/api/style/";
        // var URL = "http://localhost:50229/api/style/";
        if (args.StyleType == 0) {
            if (StatusCheck == 0 || Status == 2)
                URL += "?BuyerID=" + Buyer + "&StatusCheck=0&Status=" + Status + "&activeChk=N&StyleID=" + args.SelectedValue;

            if (StatusCheck == 1)
                URL += "?BuyerID=" + Buyer + "&StatusCheck=" + StatusCheck + "&Status=" + Status + "&activeChk=N&StyleID=" + args.SelectedValue;
        }

        if (args.StyleType == 1)
            URL += "?BuyerID=" + Buyer + "&StatusCheck=" + StatusCheck + "&activeChk=N&StyleID=" + args.SelectedValue;

        $.get(URL, function (data) {
            //var sou = data;

            if ($("#" + Ctrl + " input").length > 0 && args.CreateStyle == true) {
                var dvParent = $("#" + Ctrl).parent();
                $("#" + Ctrl).jqxComboBox('destroy');
                $(dvParent).append("<div id='" + Ctrl + "'></div>");
            }

            if (data.length == 0) {
                $("#" + Ctrl).jqxComboBox({
                    dropDownWidth: args.dropDownWidth, dropDownHeight: args.dropDownHeight, selectedIndex: -1, displayMember: "DataValue"
                     , valueMember: "DataID", checkboxes: args.checkboxes, width: args.width, height: args.height
                     , placeHolder: args.placeHolder, searchMode: args.searchMode, autoComplete: args.autoComplete
                     , disabled: args.disabled
                });
            }

            //$("#" + Ctrl).empty();

            //if ($("#" + Ctrl + " input").length > 0) {
            //    alert("sfsf");
            //    $("#" + Ctrl).jqxComboBox('clear');
            //}

            var sou = new $.jqx.dataAdapter(data);

            $("#" + Ctrl).jqxComboBox({
                dropDownWidth: args.dropDownWidth, dropDownHeight: args.dropDownHeight, selectedIndex: -1, displayMember: "DataValue"
                , valueMember: "DataID", checkboxes: args.checkboxes, source: sou, width: args.width, height: args.height
                , placeHolder: args.placeHolder, searchMode: args.searchMode, autoComplete: args.autoComplete
                , disabled: args.disabled
            });

            //$("#" + Ctrl).jqxComboBox('selectItem', args.SelectedValue);   

            setTimeout(function () {
                if (args.SelectedValue != 0)
                    $("#" + Ctrl).jqxComboBox('val', args.SelectedValue);
            }, 1000);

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

            $("#" + Ctrl + " input").keyup(function (event) {

                var dv_Style = $("#" + Ctrl + " input").val().trim();

                $(this).val(dv_Style);

                if (event.which == 13 && $("#" + Ctrl + " input").val() != "" && $("#" + Ctrl + " input").val() != "0") {

                    if (dv_Style.toString().length > 18) {
                        alert("Style length Exceeding 18 Char. !");
                        return false;
                    }

                    var items = $("#" + Ctrl).jqxComboBox('getItems');

                    var chkcnt = 1;

                    if ($("#" + Ctrl).jqxComboBox('getItems') != null) {
                        $.each(items, function () {
                            if (this.label.toString().toUpperCase() == dv_Style.toString().toUpperCase()) {
                                chkcnt = 0;
                            }
                        })
                    }

                    // MainURL += "?BuyerID=" + Buyer + "&StyleName=" + dv_Style + "&Active=0";
                    var URLStyle = MainURL + "?BuyerID=" + Buyer + "&StyleName=" + dv_Style + "&StyleID=0&Status=0";
                    $.get(URLStyle, function (data) {


                        if (data.length == 0)

                            if (args.CreateStyle == true) {

                                var $dialog = $('<div title="Confirmation Required" >Are you sure to add new style?</div>')
                                 .dialog({
                                     autoOpen: false,
                                     modal: true,
                                     draggable: false,
                                     resizable: false,
                                     position: ['center', 'center'],
                                     show: 'blind',
                                     hide: 'blind',
                                     title: "Confirmation Required",
                                     open: function (event, ui) {
                                         $(".ui-dialog-titlebar-close", ui.dialog | ui).hide();
                                     },
                                     buttons: {
                                         "Confirm": function () {
                                             var URLStyle = MainURL + "?BuyerID=" + Buyer + "&StyleName=" + dv_Style + "&StyleID=0&Status=1";
                                             $.get(URLStyle, function (data) {
                                                 $.each(data, function () {
                                                     $("#" + Ctrl).jqxComboBox('addItem', { value: this.DataID, label: this.DataValue });
                                                     $("#" + Ctrl).jqxComboBox('val', this.DataID);
                                                     $("#" + Ctrl).jqxComboBox('Close');
                                                 });
                                             })
                                             $(this).dialog("close");
                                         },
                                         "Close": function () {
                                             $(this).dialog("close");
                                         }
                                     }
                                 });
                                $dialog.prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
                                $dialog.dialog('open');

                            }
                            else
                                alert("Style Name Not Exist");

                        else {
                            $.each(data, function () {
                                $("#" + Ctrl).jqxComboBox('addItem', { value: this.DataID, label: this.DataValue });
                                $("#" + Ctrl).jqxComboBox('val', this.DataID);
                                $("#" + Ctrl).jqxComboBox('Close');
                            });
                        }

                    });



                }

            })


            //$("#" + Ctrl + " input").keyup(function (e) {
            //    if ($(this).val().trim() == '') {
            //        $("#" + Ctrl).jqxComboBox({ selectedIndex: -1 });
            //    }
            //});

        });


    }, 'text');

    //$("#" + Ctrl + " input").focus(function () {

    //    if ($(this).val() == ' ') {
    //        $(this).val('');
    //    }
    //});

    //$("#" + Ctrl + " input").blur(function () {
    //    if ($(this).val().trim() == '') {
    //        $("#" + Ctrl).jqxComboBox('val', "0");
    //    }
    //});

    //$.get(URL + "api/style/" + Buyer, function (data) {
    //    var sou = data;
    //    $("#" + Ctrl).jqxComboBox({
    //        dropDownWidth: 500, dropDownHeight: 150, selectedIndex: -1, displayMember: "STYLENO", valueMember: "id", checkboxes: true, source: sou, width: 200, height: 22
    //    });
    //});

};

function BindApiMultiStyle(Ctrl, CtrlDiv, Buyer, StatusCheck, Status, args) {
    args = args || {};
    args.dropDownWidth = args.dropDownWidth || 400;
    args.dropDownHeight = args.dropDownHeight || 150;
    args.checkboxes = args.checkboxes || false;
    args.width = args.width || 200;
    args.CreateStyle = args.CreateStyle || false;
    args.disabled = args.disabled || false;

    args.placeHolder = args.placeHolder || "Style";
    args.searchMode = args.searchMode || "containsignorecase";
    args.autoComplete = args.autoComplete || true;
    args.height = args.height || 22;
    args.SelectedValue = args.SelectedValue || 0;
    args.StyleType = args.StyleType || 0;

    args.selectAll = false;
    if (args.checkboxes == true) {
        if (args.selectAll == false)
            args.selectAll = false;
        else
            args.selectAll = true;
    }

    var URL = "";
    var MainURL = "";

    $.get('/URL.txt', function (data) {
        URL = data;
        URL += "/api/style/";

        MainURL = URL;

        //var URL = "http://192.168.41.19:93/api/style/";
        // var URL = "http://localhost:50229/api/style/";
        var igComboStyleID = args.SelectedValue;

        if (args.SelectedValue.toString().indexOf(',')) {
            igComboStyleID = "0";
        }

        if (args.StyleType == 0) {
            if (StatusCheck == 0 || Status == 2)
                URL += "?BuyerID=" + Buyer + "&StatusCheck=0&Status=" + Status + "&activeChk=N&StyleID=" + igComboStyleID;

            if (StatusCheck == 1)
                URL += "?BuyerID=" + Buyer + "&StatusCheck=" + StatusCheck + "&Status=" + Status + "&activeChk=N&StyleID=" + igComboStyleID;
        }

        if (args.StyleType == 1)
            URL += "?BuyerID=" + Buyer + "&StatusCheck=" + StatusCheck + "&activeChk=N&StyleID=" + igComboStyleID;

        console.log(URL, Ctrl)
        setTimeout(function () {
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
                   // placeHolder: "Please select a Item",
                    locale: {
                        placeHolder: args.placeHolder,
                    },
                    dropDownOrientation: "bottom",
                    headerTemplate: "<label style='font-weight: bold;display:" + (args.checkboxes == true ? 'block' : 'none') + " '> <label style='display:" + (args.selectAll == true ? 'block' : 'none') + " ' > <input type='checkbox' id='ChkDDlCheckAllStyle' onclick ='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All </label> </label>",
                    footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                    itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
                    autocomplete: args.autoComplete,
                    multiSelection: {
                        enabled: args.checkboxes,
                        showCheckboxes: args.checkboxes,
                        itemSeparator: ", "
                    },
                };


                $("#" + Ctrl).igCombo(options);

                setTimeout(function () {
                    if (args.SelectedValue != 0)
                        $("#" + Ctrl).igCombo('value', args.SelectedValue);

                    $('#ChkDDlCheckAllStyle').prop('checked', false);
                    $('#ChkDDlCheckAllStyle').change(function () {
                        //if ($(this).prop('checked')) {
                        //    $("#" + Ctrl).igCombo("selectAll");
                        //}
                        //else {
                        //    $("#" + Ctrl).igCombo("deselectAll");
                        //}

                        try {
                            SelectAllStyle();
                        }
                        catch (err) {

                        }
                    });


                }, 1000);

                $('.ui-igcombo-field').keyup(function (e) {
                    if (e.keyCode == 13) {
                        StyleChangeEvent(13, Ctrl, Buyer);
                        e.preventDefault();
                        e.stopPropagation();
                    }
                });

            });

        }, 600);

    }, 'text');
    $("#" + Ctrl).focus(function () {
        focusCampo(Ctrl);
    });
    function StyleChangeEvent(EventKeyCode, Ctrl, Buyer) {
        //  var Buyer = $("#" + CtrlBuyer).igCombo("value");
        //  Buyer = $("#DvBuyer").val();

        var dv_Style = '';
        var ArrStyle = $('#' + Ctrl).val().trim().split(',');

        if (ArrStyle.length == 1) {
            dv_Style = ArrStyle[0];
        }
        else if (ArrStyle.length > 1 && ArrStyle.length <= 2) {
            dv_Style = ArrStyle[0];
        }
        else {
            return;
        }


        if (EventKeyCode == 13 && dv_Style != "" && dv_Style != "0") {

            if (Buyer == 0) {
                alert('Please Select Buyer From the list !');
                return false;
            }

            if (dv_Style.toString().length > 18) {
                alert("Style length Exceeding 18 Char.! ");
                return false;
            }


            var chkcnt = 1;
            var items = $("#" + Ctrl).igCombo('items');
            if (items != null) {
                $.each(items, function (index) {
                    if (items[index].data.DataValue.trim().toUpperCase() == dv_Style.toString().toUpperCase()) {
                        chkcnt = 0;
                    }

                });

            }

            var GridJdata = new Array();
            var itemslen = items.length;

            $.each(items, function (index) {
                GridJdata[index] = {
                    "DataID": items[index].data.DataID
                      , "DataValue": items[index].data.DataValue

                }
            });


            var URLStyle = MainURL + "?BuyerID=" + Buyer + "&StyleName=" + dv_Style + "&StyleID=0&Status=0";
            $.get(URLStyle, function (data) {

                if (data.length == 0) {

                    if (args.CreateStyle == true) {

                        $("#DvStyleConf").remove();
                        $("body").append('<div title="Confirmation Required" id="DvStyleConf" >Are you sure to add new style <b><font size="3" color="red">( ' + dv_Style + ' )</font></b> ?</div>');

                        $('#DvStyleConf').dialog({
                            autoOpen: true,
                            modal: true,
                            width: 'auto',
                            draggable: false,
                            resizable: false,
                            position: ['center', 'center'],
                            show: 'blind',
                            hide: 'blind',
                            title: "Confirmation Required",
                            buttons: {
                                "Confirm": function () {
                                    $('#DvStyleConf').dialog("close");

                                    var URLStyle = MainURL + "?BuyerID=" + Buyer + "&StyleName=" + dv_Style + "&StyleID=0&Status=1";
                                    $.get(URLStyle, function (data) {
                                        $.each(data, function () {

                                            GridJdata[itemslen] = {
                                                "DataID": this.DataID
                                               , "DataValue": this.DataValue
                                            }

                                            $("#" + Ctrl).igCombo('destroy');

                                            $("#" + Ctrl).igCombo({
                                                dataSource: GridJdata,
                                                width: args.width,
                                                height: args.height,
                                                dropDownWidth: args.dropDownWidth,
                                                dropDownHeight: args.dropDownHeight,

                                                textKey: "DataValue",
                                                valueKey: "DataID",
                                                virtualization: true,
                                                autoComplete: true,
                                                headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                                                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                                                itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
                                                placeHolder: "Please select a Item",
                                                filterExprUrlKey: 'startsWith',
                                                highlightMatchesMode: "startsWith",
                                                filteringCondition: "startsWith",
                                                multiSelection: {
                                                    enabled: args.checkboxes,
                                                    showCheckboxes: args.checkboxes,
                                                },

                                            });

                                            if (this.DataID != 0)
                                                $("#" + Ctrl).igCombo('value', this.DataID);


                                        });
                                    });

                                },
                                "Close": function () {
                                    $('#DvStyleConf').dialog("close");

                                }
                            }
                        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

                    }
                    else
                        alert("Style Name Not Exist");
                }

            });
        }
        // event.preventDefault();
        //event.stopPropagation();
    }
}

function BindWebApiStyle(Ctrl, args) {
    args = args || {};
    args.styleids = args.styleids || "";
    $.get('/URL.txt', function (data) {

        $(`#${Ctrl}`).select2({
            placeholder: "--Style--",
            width: '100%',
            minimumResultsForSearch: 200,
            minimumInputLength: 0,
            ajax: {
                url: function (params) {
                    var searchTerm = params.term ? params.term : "";
                    var url = data + '/api/style/GetStyleSearch?search=' + encodeURIComponent(searchTerm) + '&styleids=' + args.styleids;
                    return url;
                },
                type: 'GET',
                dataType: 'json',
                processResults: function (data) {
                    if (!data || !data) {
                        return {
                            results: []
                        };
                    }
                    return {
                        results: $.map(data, function (v) {
                            return {
                                id: v.id,
                                text: v.STYLENO
                            };
                        })
                    };
                },
                cache: false,
                success: function (data) {
                },
                error: function (xhr, status, error) {
                    console.log("Error fetching data:", error);
                }
            },
            language: {
                noResults: function () {
                    return "No results found";
                }
            }
        });

    });
}


function CheckedAllItems(Ctrl, CtrlDDL) {
    if ($(Ctrl).prop('checked')) {
        $("#" + CtrlDDL).igCombo("selectAll");
    }
    else {
        $("#" + CtrlDDL).igCombo("deselectAll");
    }
}
function focusCampo(id) {
    var inputField = document.getElementById(id);
    if (inputField != null && inputField.value.length != 0) {
        if (inputField.createTextRange) {
            var FieldRange = inputField.createTextRange();
            FieldRange.moveStart('character', inputField.value.length);
            FieldRange.collapse();
            FieldRange.select();
        } else if (inputField.selectionStart || inputField.selectionStart == '0') {
            var elemLen = inputField.value.length;
            inputField.selectionStart = elemLen;
            inputField.selectionEnd = elemLen;
            inputField.focus();
        }
    } else {
        inputField.focus();
    }
}