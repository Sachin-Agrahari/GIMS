var URL = "CheckListDefault.aspx";
var InCId = 0;

$(document).ready(function () {
    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
    });
    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");
    });

    $("#TxtglobalSearch").show();

    Bindunit();
    BindBuyer(0);
    $("#DvStyle").jqxComboBox({ width: 150, height: 25 });
    $("#DvKeyNo").jqxComboBox({ width: 150, height: 25 });
    // BindParty();
    $('#txtFromDt').datepicker({
        changeMonth: true,
        changeYear: true,
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#txtToDt').datepicker({
        changeMonth: true,
        changeYear: true,
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");


    // BindJob();
    $("#DvBuyer").on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {

                BindStyle(0, 0);
                $("#BtnExecute").removeClass('btnNew');
                $("#BtnExecute").addClass('btnNewHighlighted');

                var ReportType = $("#HReportType").val();
                if (ReportType == 1)
                    BindJob();
            }
        }
    });

    $("#DvStyle").on('select', function (event) {
        var HStyle = $("#HStyleID").val();
        var DStyle = $("#DvStyle").val();
        var KeyNo = $("#HKeyNo").val();

        if (event.args) {
            var item = event.args.item;
            if (item) {
                if (HStyle == "0" || HStyle == "") {
                    Style = DStyle;
                }

                BindKeyNumber(Style, KeyNo);
                var ReportType = $("#HReportType").val();
                if (ReportType == 1)
                    BindJob();

                $("#BtnExecute").removeClass('btnNew');
                $("#BtnExecute").addClass('btnNewHighlighted');
            }
        }
    });
    $("#DvKeyNo").on('select', function (event) {
        var KeyNo = $("#HKeyNo").val();

        if (event.args) {
            var item = event.args.item;
            if (item) {
                var SelKeyNo = GetText('DvKeyNo');
                $("#BtnExecute").removeClass('btnNew');
                $("#BtnExecute").addClass('btnNewHighlighted');
                AllHiddenDropDownList(SelKeyNo);
                BindJob();
            }
        }
    });
    $(document).delegate("#pcom", "igcomboselectionchanged", function (evt, ui) {
        var AllItems = GetSelectedItemfromDropDown(evt.currentTarget.id);
        $("#HPrimisesID").val(AllItems);

        if (AllItems != '') {
            $('#BtnExecute').removeClass('btnNew');
            $('#BtnExecute').addClass('btnNewHighlighted');
        }
        else {
            $('#ChkDDlCheckAll').prop('checked', false);
            $('#BtnExecute').removeClass('btnNewHighlighted');
            $('#BtnExecute').addClass('btnNew');
        }
        var ReportType = $("#HReportType").val();
        if (ReportType == 1 || ReportType == 2)
            BindJob();

    });
    $(".Expand").click(function () {
        $("#DivAdFilter").slideToggle();

        // var SelKeyNo = $("#txtKey_Number").val();
        // if (SelKeyNo == '')
        //     return;

        //   AllHiddenDropDownList(SelKeyNo);

        $("#BtnExecute").removeClass('btnNew');
        $("#BtnExecute").addClass('btnNewHighlighted');
    });
    $("#btnNext").click(function () {

        var rowCount = $('#lstfirst').children("div").length;
        InCId++;
        var IDFind = $("#transferdatafrom").val();
        if (IDFind == "") {
            alert("Please Select Jobber")
            return;
        }
        for (var j = 1; j <= rowCount; j++) {
            var CurrRow = j + 0;
            if (CurrRow == IDFind) {
                var Tdata = $("#lblJob-" + IDFind + "").text();
                var title = $("#lblJob-" + IDFind + "").attr("title");
            }
        }
        if (Tdata !== undefined) {
            $("#lstTo").append("<div id='divto" + InCId + "'><label class='MainListTo' style='margin-left: 4px;' onclick='Translblto(" + InCId + ")' id='lblJobt-" + InCId + "' title='" + title + "' >" + Tdata + "</label></div>");
            $("#lblJob-" + IDFind + "").remove(); //$("#lblJob-" + IDFind + "").remove();
            $("#transferdatafrom").val("");
        }


        $("#ViewReport").removeClass('btnNew');
        $("#ViewReport").addClass('btnNewHighlighted');
    })
    $("#btnPrev").click(function () {
        var rowCount = $('#lstTo').children("div").length;
        var IDFind = $("#transferdatato").val();



        if (IDFind == "") {
            alert("Please select Selected Job")
            return;
        }


        for (var j = 1; j <= rowCount; j++) {
            var CurrRow = j + 0;
            if (CurrRow == IDFind) {
                var Tdata = $("#lblJobt-" + CurrRow + "").text();
                var title = $("#lblJobt-" + CurrRow + "").attr("title");
            }
        }

        var rowCountCheck = $('#lstTo').children("div").find("label").length;
        if (rowCountCheck == "1") {
            InCId = 0;
            $('#lstTo').children("div").remove();

        }

        var rowCount = $('#lstfirst').children("div").length;
        var NextID = rowCount + 1;

        $("#lstfirst").append("<div id='divfrom" + NextID + "'><label class='MainList' style='margin-left: 4px;' onclick='Translbl("
            + NextID + ")' id='lblJob-" + NextID + "' title='" + title + "' >" + Tdata + "</label><div>");

        $("#lblJobt-" + IDFind + "").remove();
        $("#transferdatato").val("");


        var mylist = $('#lstfirst');
        var listitems = mylist.children('div').get();
        listitems.sort(function (a, b) {
            return $(a).text().toUpperCase().localeCompare($(b).text().toUpperCase());
        });
        $.each(listitems, function (index, item) {
            mylist.append(item);
        });

    })
    $("#btnNextMulti").click(function () {
        var rowCountCheck = $('#lstTo').children("div").find("label").length;
        var LblFirstHide = $('#lstfirstHidden').children("div").find("label").length;

        InCId = LblFirstHide;

        if (rowCountCheck >= 1 && LblFirstHide > 0) {
            $("#lstTo").empty();
            $("#lstfirstHidden").children().clone().appendTo("#lstTo");
            $("#lstfirst").empty();
            $("#lstfirstHidden").empty();
            $("#lstTo").sort();

            $('#lstTo div').each(function () {
                $(this).html($(this).html().replace('Translbl', 'Translblto').replace('lblJob', 'lblJobt'));
            });

        } else {
            $("#lstfirst").children().clone().appendTo("#lstTo");
            $("#lstfirst").empty();
            $("#lstTo").sort();
            $('#lstTo div').each(function () {
                $(this).html($(this).html().replace('Translbl', 'Translblto').replace('lblJob', 'lblJobt'));
            });
        }

        $("#BtnExecute").removeClass('btnNewHighlighted ');
        $("#BtnExecute").addClass('btnNew');

        $("#ViewReport").removeClass('btnNew');
        $("#ViewReport").addClass('btnNewHighlighted');

    })
    $("#btnPrevMulti").click(function () {
        //if (InCId > 0) {
        BindJob()
        InCId = 0;
        // }
    })

    $("#BtnExportToexcel").change(function () {

        var selectedval = $("#BtnExportToexcel").find("option:selected").val();
        var ReportType = $("#HReportType").val();

        if (selectedval == 2)
            ExportReport(1);
        else if (selectedval == 1)
            ExportReport(ReportType);
        else if (selectedval == 3)
            ExportReport(3);
        $("#BtnExportToexcel").val(0).find("option:selected");

    });

    //$("#BtnExportToexcel").click(function () {

    //    //  }
    //})

    $("#ViewReport").click(function () {
        BindReport(0, 0);
    })

    $("#ViewReportSummary").click(function () {
        BindReport(1, 0);
    })

    $("#MonthReportSummary").click(function () {
        BindReport(1, 1);
    })

    $("#DvKeyNo input").keypress(function (event) {

        if (event.which == 13) {

            var SelKeyNo = $("#DvKeyNo input").val();
            AllHiddenDropDownList(SelKeyNo);
            BindJob();
            return false;
        }

        $("#BtnExecute").removeClass('btnNew');
        $("#BtnExecute").addClass('btnNewHighlighted');
    })
    $("#btnSearchStyle").click(function () {

        var selRowIds = jQuery('#JqGridStyleWise').jqGrid('getGridParam', 'selarrrow');
        if (selRowIds.length == "0") {
            $('#DivStyle').dialog("close");
        } else {
            var KeyNo = $('#JqGridStyleWise').jqGrid("getCell", selRowIds, 'Key_NUmber');
            var StyleID = $('#JqGridStyleWise').jqGrid("getCell", selRowIds, 'StyleID');
            var BuyerID = $('#JqGridStyleWise').jqGrid("getCell", selRowIds, 'BuyerID');
            var BrandName = $('#JqGridStyleWise').jqGrid("getCell", selRowIds, 'BrandName');
            var Premises = $('#JqGridStyleWise').jqGrid("getCell", selRowIds, 'Premises');
            $("#txtKey_Number").val(KeyNo)
            $('#DivStyle').dialog("close");

            // AllHiddenDropDownList(KeyNo)
            //alert(Premises)
            $('input[name=chkcompany]').each(function () {
                var title = $(this).attr("title");
                var id = $(this).val()
                if (title.trim() == Premises.trim()) {
                    $('.chkcompany').prop('checked', false);
                    $("#chkcompany-" + id).attr('checked', 'checked');
                    //BindBuyer(id);
                    //$("#DDLBuyer").val(BuyerID).attr('selected', 'Selected');
                    ////   $("#txtUnit").val(Premises);
                    ////  $("#HPrimisesID").val(id)
                    //BindStyle(0);
                    //$("#ddl_Style").val(StyleID).attr('selected', 'Selected');
                    //BindKeyNumber(StyleID)
                    //$("#ddl_KeyNo").val(KeyNo).attr('selected', 'Selected');
                    //  AllHiddenDropDownList(KeyNo)

                    $("#DvBuyer").jqxComboBox('val', BuyerID);
                    BindStyle(StyleID, BuyerID);

                    BindKeyNumber(StyleID, KeyNo)
                }

            });

            BindJob();
        }

    });
    $("#txtSearch").keyup(function () {
        $(".MainList").each(function () {
            var SearchValue = $("#txtSearch").val().toUpperCase();
            if ($(this).text().toUpperCase().indexOf(SearchValue) > -1) {
                // $(this).css('background-color', 'rgb(188, 222, 250)');
                $(this).show();
            }
            else {
                $(this).hide();
                // $(this).css('background-color', '');
            }
        });

    });
    $("#CHKCompl").change(function () {
        if (this.checked == true) {
            $("#txtFromDt").attr("disabled", false);
            $("#txtToDt").attr("disabled", false);
        } else {
            $("#txtFromDt").attr("disabled", true);
            $("#txtToDt").attr("disabled", true);
        }
        $("#BtnExecute").removeClass('btnNew');
        $("#BtnExecute").addClass('btnNewHighlighted');
    });
    $("#txtsearchstyle").keyup(function () {
        var thisvalue = $(this).val();
        BindGridStyleWise(thisvalue, "");
        $("#BtnExecute").removeClass('btnNew');
        $("#BtnExecute").addClass('btnNewHighlighted');

    })
    $("#txtFromDt").change(function () {
        $("#BtnExecute").removeClass('btnNew');
        $("#BtnExecute").addClass('btnNewHighlighted');
    })
    $("#txtToDt").change(function () {
        $("#BtnExecute").removeClass('btnNew');
        $("#BtnExecute").addClass('btnNewHighlighted');

    })
    $("#ddl_EdpNo").change(function () {
        $("#BtnExecute").removeClass('btnNew');
        $("#BtnExecute").addClass('btnNewHighlighted');
    });
    $("#ddl_Print").change(function () {
        $("#BtnExecute").removeClass('btnNew');
        $("#BtnExecute").addClass('btnNewHighlighted');
    });
    $("#ddl_Colour").change(function () {
        $("#BtnExecute").removeClass('btnNew');
        $("#BtnExecute").addClass('btnNewHighlighted');
    });
    $("#ddl_Party").change(function () {
        $("#BtnExecute").removeClass('btnNew');
        $("#BtnExecute").addClass('btnNewHighlighted');
    });
    $("#ChkMIS").change(function () {
        $("#BtnExecute").removeClass('btnNew');
        $("#BtnExecute").addClass('btnNewHighlighted');
    });
    $("#BtnExecute").click(function () {
        var ReportType = $("#HReportType").val();
        $("#BtnExecute").removeClass('btnNewHighlighted ');
        $("#BtnExecute").addClass('btnNew');
        var PrmisesID = $("#HPrimisesID").val();
        var SelKeyNo = $("#DvKeyNo input").val();

        if ($("#CHKCompl").prop('checked')) {
            if (PrmisesID == '' && SelKeyNo == "") {
                alert('Please Select Unit !');
                return;
            }
        }
        else {

            if (ReportType == 1) {
                alert('Please select Dates !');
                return;
            }

            // SelKeyNo = GetValue('DvKeyNo');    // $("#txtKey_Number").val();
            if (SelKeyNo == '') {
                alert('Please Select Key Number !');
                return;
            }
            //  AllHiddenDropDownList(SelKeyNo);
        }

        var rowCount = $('#lstTo').children("div").length;
        if (rowCount > 0) {
            $("#ViewReport").removeClass('btnNew');
            $("#ViewReport").addClass('btnNewHighlighted');
        }

        BindJob();
        BindParty('');
        BindDesc('');
        InCId = 0;
    });
    (function () {
        $('#btnRight').click(function (e) {
            var selectedOpts = $('#lstBox1 option:selected');
            if (selectedOpts.length == 0) {
                alert("Nothing to move.");
                e.preventDefault();
            }

            $('#lstBox2').append($(selectedOpts).clone());
            $(selectedOpts).remove();
            e.preventDefault();
        });

        $('#btnAllRight').click(function (e) {
            var selectedOpts = $('#lstBox1 option');
            if (selectedOpts.length == 0) {
                alert("Nothing to move.");
                e.preventDefault();
            }

            $('#lstBox2').append($(selectedOpts).clone());
            $(selectedOpts).remove();
            e.preventDefault();
        });

        $('#btnLeft').click(function (e) {
            var selectedOpts = $('#lstBox2 option:selected');
            if (selectedOpts.length == 0) {
                alert("Nothing to move.");
                e.preventDefault();
            }

            $('#lstBox1').append($(selectedOpts).clone());
            $(selectedOpts).remove();
            e.preventDefault();
        });

        $('#btnAllLeft').click(function (e) {
            var selectedOpts = $('#lstBox2 option');
            if (selectedOpts.length == 0) {
                alert("Nothing to move.");
                e.preventDefault();
            }

            $('#lstBox1').append($(selectedOpts).clone());
            $(selectedOpts).remove();
            e.preventDefault();
        });
    }(jQuery));


});

function BindReport(Summary, DirectReportType) {
    //   InCId = 0;
    var PrmisesID = $("#HPrimisesID").val()
    var ReportType = $("#HReportType").val();
    if (DirectReportType == 1)
        ReportType = 1;

    var rowCountCheck = $('#lstBox2 option').length;

    if (rowCountCheck == "0") {
        alert("Pleas Select Job");
        return;
    }

    //var rowCount = $('#lstTo').children("div").length;
    //var rowCountCheck = $('#lstTo').children("div").find("label").length;


    //if (rowCountCheck == "0") {
    //    alert("Pleas Select Job")
    //    InCId = 0;
    //    $('#lstTo').children("div").remove();
    //    return;
    //}

    var txtFromDt = "";
    var txtToDt = "";

    //  $("#CHKCompl").each(function () {
    if ($("#CHKCompl").prop('checked') == true) {
        txtFromDt = $("#txtFromDt").val();
        txtToDt = $("#txtToDt").val();
        if (PrmisesID == '') {
            alert('Please select unit !');
            return;

        }

    } else {
        if (ReportType == 1) {
            alert('Please select Dates !');
            return;
        }

        txtFromDt = "";
        txtToDt = "";
        if ($("#txtKey_Number").val() == '') {
            alert('Please enter Key Number !');
            return;
        }
    }
    //  });



    var ChkMIS = "";
    $("#ChkMIS").each(function () {
        if (this.checked == true) {
            ChkMIS = 1;

        } else {
            ChkMIS = 0;
        }
    });

    var JobCode = "";
    var compcode = $("#HPrimisesID").val()
    if (compcode == "") {
        compcode = '';//$("#HCompCode").val()
    } else {
        compcode = $("#HPrimisesID").val()
    }
    var styleName, style, BuyerName, Buyer, Fabric, Print, Colour, Quality, key_Number, Edp_Number, Party, Unit = "", descript = "";

    // if (txtFromDt != "" && txtToDt !== "") {




    $('#lstBox2').find('option').each(function () {
        JobCode = JobCode + "," + $(this).val();
    });



    //for (var j = 1; j <= rowCount; j++) {
    //    var CurrRow = j + 0;
    //    var title = $("#lblJobt-" + CurrRow + "").attr("title");
    //    if (typeof title !== "undefined") {
    //        JobCode = JobCode + "," + title;
    //    }
    //}


    //style = ((typeof $('#ddl_Style').find("Option:selected").val() === "undefined" || $('#ddl_Style').find("Option:selected").val() == "0") ? "0" : $('#ddl_Style').find("Option:selected").val());
    //styleName = (($('#ddl_Style').find("Option:selected").text() == "") ? "" : $('#ddl_Style').find("Option:selected").text());
    //Buyer = ((typeof $('#DDLBuyer').find("Option:selected").val() === "undefined" || $('#DDLBuyer').find("Option:selected").val() == "0") ? "0" : $('#DDLBuyer').find("Option:selected").val());
    //BuyerName = (($('#DDLBuyer').find("Option:selected").text() == "0") ? "" : $('#DDLBuyer').find("Option:selected").text());

    Buyer = GetValue("DvBuyer");
    BuyerName = GetText("DvBuyer");
    style = GetValue("DvStyle");
    styleName = GetText("DvStyle");

    Fabric = ((typeof $('#ddl_Fabric').find("Option:selected").val() === "undefined" || $('#ddl_Fabric').find("Option:selected").val() == "0") ? "0" : $('#ddl_Fabric').find("Option:selected").val());
    Print = ((typeof $('#ddl_Print').find("Option:selected").val() === "undefined" || $('#ddl_Print').find("Option:selected").val() == "0") ? "0" : $('#ddl_Print').find("Option:selected").val());
    Colour = ((typeof $('#ddl_Colour').find("Option:selected").val() === "undefined" || $('#ddl_Colour').find("Option:selected").val() == "0") ? "0" : $('#ddl_Colour').find("Option:selected").val());
    Quality = ((typeof $('#ddl_Quality').find("Option:selected").val() === "undefined" || $('#ddl_Quality').find("Option:selected").val() == "0") ? "0" : $('#ddl_Quality').find("Option:selected").val());
    descript = ((typeof $('#ddl_Desc').find("Option:selected").val() === "undefined" || $('#ddl_Desc').find("Option:selected").val() == "0") ? "0" : $('#ddl_Desc').find("Option:selected").val());

    var key_Number = "";
    key_Number = GetValue("DvKeyNo");// $('#txtKey_Number').val();
    if (key_Number == "" || key_Number == "0")
        key_Number = $("#DvKeyNo input").val();

    //key_Number = ((typeof $('#ddl_KeyNo').find("Option:selected").val() === "undefined" || $('#ddl_KeyNo').find("Option:selected").val() == "0") ? "0" : $('#ddl_KeyNo').find("Option:selected").val());

    Edp_Number = ((typeof $('#ddl_EdpNo').find("Option:selected").val() === "undefined" || $('#ddl_EdpNo').find("Option:selected").val() == "0") ? "0" : $('#ddl_EdpNo').find("Option:selected").val());
    Party = ((typeof $('#ddl_Party').find("Option:selected").val() == "undefined" || $('#ddl_Party').find("Option:selected").val() == "0") ? "0" : $('#ddl_Party').find("Option:selected").val());
    Unit = ((typeof $('#ddl_Unit').find("Option:selected").val() === "undefined" || $('#ddl_Unit').find("Option:selected").val() == "0") ? "0" : $('#ddl_Unit').find("Option:selected").val());
    Unit = Unit.trim();
    var mode = "";
    if (style == "0" && Unit == "0" && Party == "0")
        mode = "4";
    else if (style == "0" && Unit != "0")
        mode = "2";
    else if (Party != "0" && style == "0" && Unit == "0")
        mode = "5";
    else if (style != "0" && Edp_Number != "0")
        mode = "6";
    else if (style != "0" && Fabric != "0" && Edp_Number != "0" && key_Number != "0" && Quality != "0")
        mode = "1";
    else if (style != "0")
        mode = "3";


    var ChallanType = $('input[name=ChallanType]:checked').val();
    var SortBy = $('input[name=SortBy]:checked').val();

    var GroupColour = $("#chkGroupColour").is(":checked") ? "Colour" : "";
    var GroupPrint = $("#chkGroupPrint").is(":checked") ? "Print" : "";
    var GroupCountry = $("#chkGroupCountry").is(":checked") ? "Country" : "";

    var Group = GroupColour + "," + GroupPrint + "," + GroupCountry;

    var Url = "/Reports/Production/CheckListViewReport.aspx?Style=" + style + "&StyleNo=" + styleName + "&Buyer=" + Buyer + "&Buyer_name=" + BuyerName + "";
    Url += "&DtFrom=" + txtFromDt + "&DtTo=" + txtToDt + "&JobCode=" + JobCode + "&compcode=" + compcode + "&Fabric=" + Fabric + "&Print=" + Print + "";
    Url += "&Colour=" + Colour + "&Quality=" + Quality + "&Key_Number=" + key_Number + "&Edp_Number=" + Edp_Number + "&Party=" + Party + "&Unit="
        + Unit + "&mode=" + mode + "&mis=" + ChkMIS + "&ChallanType=" + ChallanType + "&Excel=0&Descript=" + descript + "&ReportType=" + ReportType
        + "&SortBy=" + SortBy + "&Group=" + Group + "&Summary=" + Summary + "";
    window.open(Url, "popUpWindow", "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");
    JobCode = "";

    $("#ViewReport").removeClass('btnNewHighlighted');
    $("#ViewReport").addClass('btnNew');
}

function ExportReport(DirectReportType) {

    InCId = 0;
    //    var ReportType = $("#HReportType").val();
    var ReportType = DirectReportType;
    var PrmisesID = $("#HPrimisesID").val()

    var rowCountCheck = $('#lstBox2 option').length;

    if (rowCountCheck == "0") {
        alert("Pleas Select Job");
        return;
    }

    //var rowCount = $('#lstTo').children("div").length;
    //var rowCountCheck = $('#lstTo').children("div").find("label").length;

    //if (rowCountCheck == "0") {
    //    alert("Pleas Select Job")
    //    InCId = 0;
    //    $('#lstTo').children("div").remove();
    //    return;
    //}

    var txtFromDt = "";
    var txtToDt = "";

    //  $("#CHKCompl").each(function () {
    if ($("#CHKCompl").prop('checked') == true) {
        txtFromDt = $("#txtFromDt").val();
        txtToDt = $("#txtToDt").val();
        if (PrmisesID == '') {
            alert('Please select unit !');
            return;

        }

    } else {
        txtFromDt = "";
        txtToDt = "";
        if ($("#txtKey_Number").val() == '') {
            alert('Please enter Key Number !');
            return;
        }
    }
    //  });



    var ChkMIS = "";
    $("#ChkMIS").each(function () {
        if (this.checked == true) {
            ChkMIS = 1;

        } else {
            ChkMIS = 0;
        }
    });

    var JobCode = "";
    var compcode = $("#HPrimisesID").val()
    if (compcode == "") {
        compcode = '';//$("#HCompCode").val()
    } else {
        compcode = $("#HPrimisesID").val()
    }
    var styleName, style, BuyerName, Buyer, Fabric, Print, Colour, Quality, key_Number, Edp_Number, Party, Unit = "", descript = "";

    // if (txtFromDt != "" && txtToDt !== "") {


    $('#lstBox2').find('option').each(function () {
        JobCode = JobCode + "," + $(this).val();
    });


    //for (var j = 1; j <= rowCount; j++) {
    //    var CurrRow = j + 0;
    //    var title = $("#lblJobt-" + CurrRow + "").attr("title");
    //    if (typeof title !== "undefined") {
    //        JobCode = JobCode + "," + title;
    //    }
    //}


    style = ((typeof $('#ddl_Style').find("Option:selected").val() === "undefined" || $('#ddl_Style').find("Option:selected").val() == "0") ? "0" : $('#ddl_Style').find("Option:selected").val());
    styleName = (($('#ddl_Style').find("Option:selected").text() == "") ? "" : $('#ddl_Style').find("Option:selected").text());
    Buyer = ((typeof $('#DDLBuyer').find("Option:selected").val() === "undefined" || $('#DDLBuyer').find("Option:selected").val() == "0") ? "0" : $('#DDLBuyer').find("Option:selected").val());
    BuyerName = (($('#DDLBuyer').find("Option:selected").text() == "0") ? "" : $('#DDLBuyer').find("Option:selected").text());
    Fabric = ((typeof $('#ddl_Fabric').find("Option:selected").val() === "undefined" || $('#ddl_Fabric').find("Option:selected").val() == "0") ? "0" : $('#ddl_Fabric').find("Option:selected").val());
    Print = ((typeof $('#ddl_Print').find("Option:selected").val() === "undefined" || $('#ddl_Print').find("Option:selected").val() == "0") ? "0" : $('#ddl_Print').find("Option:selected").val());
    Colour = ((typeof $('#ddl_Colour').find("Option:selected").val() === "undefined" || $('#ddl_Colour').find("Option:selected").val() == "0") ? "0" : $('#ddl_Colour').find("Option:selected").val());
    Quality = ((typeof $('#ddl_Quality').find("Option:selected").val() === "undefined" || $('#ddl_Quality').find("Option:selected").val() == "0") ? "0" : $('#ddl_Quality').find("Option:selected").val());
    descript = ((typeof $('#ddl_Desc').find("Option:selected").val() === "undefined" || $('#ddl_Desc').find("Option:selected").val() == "0") ? "0" : $('#ddl_Desc').find("Option:selected").val());

    var key_Number = "";
    key_Number = GetValue("DvKeyNo");// $('#txtKey_Number').val();
    if (key_Number == "" || key_Number == "0")
        key_Number = $("#DvKeyNo input").val();


    //key_Number = ((typeof $('#ddl_KeyNo').find("Option:selected").val() === "undefined" || $('#ddl_KeyNo').find("Option:selected").val() == "0") ? "0" : $('#ddl_KeyNo').find("Option:selected").val());

    Edp_Number = ((typeof $('#ddl_EdpNo').find("Option:selected").val() === "undefined" || $('#ddl_EdpNo').find("Option:selected").val() == "0") ? "0" : $('#ddl_EdpNo').find("Option:selected").val());
    Party = ((typeof $('#ddl_Party').find("Option:selected").val() == "undefined" || $('#ddl_Party').find("Option:selected").val() == "0") ? "0" : $('#ddl_Party').find("Option:selected").val());
    Unit = ((typeof $('#ddl_Unit').find("Option:selected").val() === "undefined" || $('#ddl_Unit').find("Option:selected").val() == "0") ? "0" : $('#ddl_Unit').find("Option:selected").val());
    Unit = Unit.trim();
    var mode = "";
    if (style == "0" && Unit == "0" && Party == "0")
        mode = "4";
    else if (style == "0" && Unit != "0")
        mode = "2";
    else if (Party != "0" && style == "0" && Unit == "0")
        mode = "5";
    else if (style != "0" && Edp_Number != "0")
        mode = "6";
    else if (style != "0" && Fabric != "0" && Edp_Number != "0" && key_Number != "0" && Quality != "0")
        mode = "1";
    else if (style != "0")
        mode = "3";


    var ChallanType = $('input[name=ChallanType]:checked').val();
    var SortBy = $('input[name=SortBy]:checked').val();


    var GroupColour = $("#chkGroupColour").is(":checked") ? "Colour" : "";
    var GroupPrint = $("#chkGroupPrint").is(":checked") ? "Print" : "";
    var GroupCountry = $("#chkGroupCountry").is(":checked") ? "Country" : "";

    var Group = GroupColour + "," + GroupPrint + "," + GroupCountry;

    var Url = "/Reports/Production/CheckListViewReport.aspx?Style=" + style + "&StyleNo=" + styleName + "&Buyer=" + Buyer + "&Buyer_name=" + BuyerName + "";
    Url += "&DtFrom=" + txtFromDt + "&DtTo=" + txtToDt + "&JobCode=" + JobCode + "&compcode=" + compcode + "&Fabric=" + Fabric + "&Print=" + Print + "";
    Url += "&Colour=" + Colour + "&Quality=" + Quality + "&Key_Number=" + key_Number + "&Edp_Number=" + Edp_Number + "&Party=" + Party + "&Unit=" + Unit
        + "&mode=" + mode + "&mis=" + ChkMIS + "&ChallanType=" + ChallanType + "&Excel=1&Descript=" + descript + "&ReportType=" + ReportType
        + "&SortBy=" + SortBy + "&Group=" + Group + "";

    window.open(Url, "popUpWindow", "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");
    JobCode = "";

    $("#ViewReport").removeClass('btnNewHighlighted');
    $("#ViewReport").addClass('btnNew');

    return false;

}

function OnLoadDataJS(compcode, ReportType) {
    $("#HCompCode").val(compcode)
    $("#HReportType").val(ReportType);
    if (ReportType == 1) {
        $('#CHKCompl').prop('checked', true);
        $("#txtFromDt").attr("disabled", false);
        $("#txtToDt").attr("disabled", false);
        $("#BtnExecute").removeClass('btnNew');
        $("#BtnExecute").addClass('btnNewHighlighted');
        $('#LblmainHead').text('Monthly CheckList Report');
        $('#dv_ShortBy').hide();
    }
    else if (ReportType == 0) {
        $('#LblmainHead').text('Daily CheckList Report');
        $('#dv_ShortBy').hide();
    }
    else if (ReportType == 2) {
        $('#LblmainHead').text('Line Wise CheckList Report');
        $('#TrAdvance').hide();
        $('#dv_ShortBy').show();
    }

}
function Changeitem(thisid) {
    var ThisID = $(thisid).val();
    if (ThisID == "All") {
        $('#DDL_pcom').slideUp('fast');
        var Checked = $(thisid).attr("checked") ? "Checked" : "Unchecked";
        if (Checked == "Checked") {
            $('.chkcompany').attr("checked", 'checked')
            CheckPremisess(thisid)
        } else {
            $('.chkcompany').prop('checked', false);
            CheckPremisess(thisid)
        }
    } else {
        $('#chkcompany-All').prop('checked', false);
        CheckPremisess(thisid)

    }

    $("#BtnExecute").removeClass('btnNew');
    $("#BtnExecute").addClass('btnNewHighlighted');

}
function CheckPremisess(thisid) {
    var PrmisesID = "";
    var PrmisesText = "";
    $('input[name=chkcompany]:checked').each(function () {
        if ($(this).val() != "All") {
            PrmisesID = PrmisesID + "," + $(this).val();
            PrmisesText = PrmisesText + "," + $(this).attr('title');
        }
    });
    $("#HPrimisesID").val(PrmisesID)
    $("#txtUnit").val(PrmisesText)
    //    BindBuyer(PrmisesID);
    //  BindJob();
    $('#ddl_Style').find('option').remove();
    $('#ddl_KeyNo').find('option').remove();
    $("#txtStyle").val('');
    $("#txtKey_Number").val('');
}
function BindBuyer(PrmisesID) {
    BindPartyApi("DvBuyer", 1, { dropDownWidth: 200, dropDownHeight: 200, width: 150, height: 25, placeHolder: 'Buyer ...', searchMode: 'containsignorecase', autoComplete: true });
}
function BindStyle(StyleID, BuyerId) {

    if (BuyerId == 0)
        BuyerId = GetValue("DvBuyer");

    if ($("#HStyleID").val() != "0") {
        StyleID = $("#HStyleID").val();
        $("#HStyleID").val('0');
    }

    BindApiStyle("DvStyle", BuyerId, 0, 0, {
        SelectedValue: StyleID, dropDownWidth: 200, autoComplete: false, width: 150, height: 25,
        placeHolder: 'Style ...', searchMode: 'containsignorecase'
    });

}
function BindJob() {

    var JFDate = "";
    var JTDate = "";

    $("#CHKCompl").each(function () {

        if (this.checked == true) {
            JFDate = $("#txtFromDt").val();
            JTDate = $("#txtToDt").val();
        } else {
            JFDate = "";
            JTDate = "";
        }
    });

    var PrmisesID = $("#HPrimisesID").val();

    var JBuyer = GetValue("DvBuyer");
    var JStyle = GetValue("DvStyle");
    var Keynumber = '';
    Keynumber = GetValue("DvKeyNo");
    if (Keynumber == "" || Keynumber == "0")
        Keynumber = $("#DvKeyNo input").val();
    var ReportType = $("#HReportType").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindJob",
        contentType: "application/json; charset=utf-8",
        data: {
            FDate: JSON.stringify(JFDate), TDate: JSON.stringify(JTDate), Compcode: JSON.stringify(PrmisesID)
            , buyerID: JSON.stringify(JBuyer), Style: JSON.stringify(JStyle), Keynumber: JSON.stringify(Keynumber), ReportType: JSON.stringify(ReportType)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            var id = 0;
            $("#lstBox1").empty();
            $("#lstBox2").empty();

            $.each(response.d, function () {
                $('#lstBox1').append($("<option></option>").attr("value", this.Id).text(this.Value));
                //$('#DDLSearch').append($("<option></option>").attr("value", this.Id).text(this.Value));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindJobNext() {
    $("#lstfirst").empty();
    $("#lstTo").empty();
    var JFDate = "";
    var JTDate = "";

    $("#CHKCompl").each(function () {

        if (this.checked == true) {
            JFDate = $("#txtFromDt").val();
            JTDate = $("#txtToDt").val();
        } else {
            JFDate = "";
            JTDate = "";
        }
    });
    var PrmisesID = $("#HPrimisesID").val();
    //var JStyle = ((typeof $('#ddl_Style').find("Option:selected").val() === "undefined" || $('#ddl_Style').find("Option:selected").val() == "0") ? "0" : $('#ddl_Style').find("Option:selected").val());
    //var JBuyer = ((typeof $('#DDLBuyer').find("Option:selected").val() === "undefined" || $('#DDLBuyer').find("Option:selected").val() == "0") ? "0" : $('#DDLBuyer').find("Option:selected").val());
    //var Keynumber = ((typeof $('#ddl_KeyNo').find("Option:selected").val() === "undefined" || $('#ddl_KeyNo').find("Option:selected").val() == "") ? "" : $('#ddl_KeyNo').find("Option:selected").val());

    var JBuyer = GetValue("DvBuyer");
    var JStyle = GetValue("DvStyle");
    var Keynumber = GetValue("DvKeyNo");

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindJob",
        contentType: "application/json; charset=utf-8",
        data: { FDate: JSON.stringify(JFDate), TDate: JSON.stringify(JTDate), Compcode: JSON.stringify(PrmisesID), buyerID: JSON.stringify(JBuyer), Style: JSON.stringify(JStyle), Keynumber: JSON.stringify(Keynumber) },
        dataType: "json",
        async: false,
        success: function (response) {
            var id = 0;
            $.each(response.d, function () {
                id++;
                $('#lstTo').append("<div id='divfrom" + id + "'><label class='MainList' style='font-size: 11px;margin-left: 4px;' onclick='Translbl(" + id + "," + this.Id + ")' id='lblJob-" + id + "' title='" + this.Id + "' >" + this.Value + "</label></div>");
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function AllHiddenDropDownList(KeyNo) {
    BindDesc(KeyNo);
    BindEdpnuber(KeyNo);
    BindPrint(KeyNo);
    BindColour(KeyNo);
    BindParty(KeyNo);
}
function BindFabric(KeyNo) {
    $('#ddl_Fabric').find('option').remove();
    //var JDDLBuyer = $('#DDLBuyer').find("Option:selected").val();
    //var Jddl_Style = $('#ddl_Style').find("Option:selected").val();

    var JDDLBuyer = GetValue("DvBuyer");
    var Jddl_Style = GetValue("DvStyle");

    var Jddl_Fabric = "0"; //$('#ddl_Fabric').find("Option:selected").val();
    var Jddl_Print = "0";;//$('#ddl_Print').find("Option:selected").val();
    var Jddl_Colour = "0"; //$('#ddl_Colour').find("Option:selected").val();
    var Jddl_Quality = "0"; //$('#ddl_Quality').find("Option:selected").val();
    //var Jcompcode = $("#HCompCode").val()
    var Jcompcode = $("#HPrimisesID").val();
    var JKeyNumber = KeyNo;//$('#ddl_KeyNo').find("Option:selected").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindFabric",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(Jcompcode), Buyer: JSON.stringify(JDDLBuyer), Style: JSON.stringify(Jddl_Style), Fabric: JSON.stringify(Jddl_Fabric)
            , Print: JSON.stringify(Jddl_Print), Colour: JSON.stringify(Jddl_Colour), Quality: JSON.stringify(Jddl_Quality), KeyNumber: JSON.stringify(JKeyNumber)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#ddl_Fabric').append($("<option ></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#ddl_Fabric').append($("<option></option>").attr("value", this.Id).text(this.Value));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindPrint(KeyNo) {
    $('#ddl_Print').find('option').remove();

    //var JDDLBuyer = $('#DDLBuyer').find("Option:selected").val();
    //if (typeof JDDLBuyer === "undefined") {
    //    JDDLBuyer = 0;
    //}
    //var Jddl_Style = $('#ddl_Style').find("Option:selected").val();
    //if (typeof Jddl_Style === "undefined") {
    //    Jddl_Style = 0;
    //}

    var JDDLBuyer = GetValue("DvBuyer");
    var Jddl_Style = GetValue("DvStyle");

    var Jddl_Fabric = "0";// $('#ddl_Fabric').find("Option:selected").val();
    var Jddl_Print = "0";;//$('#ddl_Print').find("Option:selected").val();
    var Jddl_Colour = "0"; //$('#ddl_Colour').find("Option:selected").val();
    var Jddl_Quality = "0"; //$('#ddl_Quality').find("Option:selected").val();
    //var Jcompcode = $("#HCompCode").val()
    var Jcompcode = $("#HPrimisesID").val();
    var JKeyNumber = KeyNo;// $('#ddl_KeyNo').find("Option:selected").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindPrint",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(Jcompcode), Buyer: JSON.stringify(JDDLBuyer), Style: JSON.stringify(Jddl_Style), Fabric: JSON.stringify(Jddl_Fabric)
            , Print: JSON.stringify(Jddl_Print), Colour: JSON.stringify(Jddl_Colour), Quality: JSON.stringify(Jddl_Quality), KeyNumber: JSON.stringify(JKeyNumber)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#ddl_Print').append($("<option ></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#ddl_Print').append($("<option></option>").attr("value", this.Id).text(this.Value));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindColour(KeyNo) {
    $('#ddl_Colour').find('option').remove();
    //var JDDLBuyer = $('#DDLBuyer').find("Option:selected").val();
    //if (typeof JDDLBuyer === "undefined") {
    //    JDDLBuyer = 0;
    //}
    //var Jddl_Style = $('#ddl_Style').find("Option:selected").val();
    //if (typeof Jddl_Style === "undefined") {
    //    Jddl_Style = 0;
    //}

    var JDDLBuyer = GetValue("DvBuyer");
    var Jddl_Style = GetValue("DvStyle");

    var Jddl_Fabric = "0";// $('#ddl_Fabric').find("Option:selected").val();
    var Jddl_Print = $('#ddl_Print').find("Option:selected").val();
    var Jddl_Colour = "0"; //$('#ddl_Colour').find("Option:selected").val();
    var Jddl_Quality = "0"; //$('#ddl_Quality').find("Option:selected").val();
    //var Jcompcode = $("#HCompCode").val()
    var Jcompcode = $("#HPrimisesID").val();
    var JKeyNumber = KeyNo;// $('#ddl_KeyNo').find("Option:selected").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindColour",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(Jcompcode), Buyer: JSON.stringify(JDDLBuyer), Style: JSON.stringify(Jddl_Style), Fabric: JSON.stringify(Jddl_Fabric)
            , Print: JSON.stringify(Jddl_Print), Colour: JSON.stringify(Jddl_Colour), Quality: JSON.stringify(Jddl_Quality), KeyNumber: JSON.stringify(JKeyNumber)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#ddl_Colour').append($("<option ></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#ddl_Colour').append($("<option></option>").attr("value", this.Id).text(this.Value));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindQuality(KeyNo) {
    $('#ddl_Quality').find('option').remove();
    //var JDDLBuyer = $('#DDLBuyer').find("Option:selected").val();
    //if (typeof JDDLBuyer === "undefined") {
    //    JDDLBuyer = 0;
    //}
    //var Jddl_Style = $('#ddl_Style').find("Option:selected").val();
    //if (typeof Jddl_Style === "undefined") {
    //    Jddl_Style = 0;
    //}

    var JDDLBuyer = GetValue("DvBuyer");
    var Jddl_Style = GetValue("DvStyle");

    var Jddl_Fabric = 0 //$('#ddl_Fabric').find("Option:selected").val();
    var Jddl_Print = $('#ddl_Print').find("Option:selected").val();
    var Jddl_Colour = $('#ddl_Colour').find("Option:selected").val();
    var Jddl_Quality = "0"; //$('#ddl_Quality').find("Option:selected").val();
    //var Jcompcode = $("#HCompCode").val()
    var Jcompcode = $("#HPrimisesID").val();
    var JKeyNumber = KeyNo;//$('#ddl_KeyNo').find("Option:selected").val();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindQuality",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(Jcompcode), Buyer: JSON.stringify(JDDLBuyer), Style: JSON.stringify(Jddl_Style), Fabric: JSON.stringify(Jddl_Fabric)
            , Print: JSON.stringify(Jddl_Print), Colour: JSON.stringify(Jddl_Colour), Quality: JSON.stringify(Jddl_Quality), KeyNumber: JSON.stringify(JKeyNumber)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#ddl_Quality').append($("<option ></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#ddl_Quality').append($("<option></option>").attr("value", this.Id).text(this.Value));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindParty(KeyNo) {
    $('#ddl_Party').find('option').remove();

    var Jddl_Fabric = "";
    var Jddl_Print = "";
    var Jddl_Colour = "";
    var Jddl_Quality = "";

    if ($("#CHKCompl").prop('checked')) {
        JFDate = $("#txtFromDt").val();
        JTDate = $("#txtToDt").val();
    } else {
        JFDate = "";
        JTDate = "";
    }

    //var JDDLBuyer = $('#DDLBuyer').find("Option:selected").val();

    //if (typeof JDDLBuyer === "undefined") {
    //    JDDLBuyer = 0;
    //}
    //var Jddl_Style = $('#ddl_Style').find("Option:selected").val();

    var JDDLBuyer = GetValue("DvBuyer");
    var Jddl_Style = GetValue("DvStyle");

    if (typeof Jddl_Style === "undefined" || Jddl_Style == "0") {
        Jddl_Fabric = "0";
        Jddl_Print = "0";
        Jddl_Colour = "0";
        Jddl_Quality = "0";
        Jddl_Style = 0;
    } else {
        Jddl_Fabric = "0";//$('#ddl_Fabric').find("Option:selected").val();
        Jddl_Print = $('#ddl_Print').find("Option:selected").val();
        Jddl_Colour = $('#ddl_Colour').find("Option:selected").val();
        Jddl_Quality = "0"; //$('#ddl_Quality').find("Option:selected").val();
    }
    //var Jcompcode = $("#HCompCode").val();
    var Jcompcode = $("#HPrimisesID").val();
    // var JKeyNumber = KeyNo;//$('#ddl_KeyNo').find("Option:selected").val();
    var JKeyNumber = KeyNo;
    if (KeyNo == "") {
        JKeyNumber = GetValue("DvKeyNo");
        if (JKeyNumber == "" || JKeyNumber == "0")
            JKeyNumber = $("#DvKeyNo input").val();
    }

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindParty",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(Jcompcode), Buyer: JSON.stringify(JDDLBuyer), Style: JSON.stringify(Jddl_Style), Fabric: JSON.stringify(Jddl_Fabric)
            , Print: JSON.stringify(Jddl_Print), Colour: JSON.stringify(Jddl_Colour), Quality: JSON.stringify(Jddl_Quality)
            , KeyNumber: JSON.stringify(JKeyNumber), FDate: JSON.stringify(JFDate), TDate: JSON.stringify(JTDate)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#ddl_Party').append($("<option ></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#ddl_Party').append($("<option></option>").attr("value", this.Id).text(this.Value));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function Bindunit() {


    // $('#pcom').find('label').remove();
    //  $('#pcom').find('#RBchkcompany').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/Bindunit",
        contentType: "application/json; charset=utf-8",
        data: {

        },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            var Ctrl = 'pcom';


            $("#" + Ctrl).igCombo({
                dataSource: sou,
                width: 142,
                height: 28,
                textKey: "DataValue",
                valueKey: "DataId",
                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "contains",
                placeHolder: "Please select a Item",
                dropDownOrientation: "bottom",
                headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",

                //width: 142,
                //height: 28,
                //dropDownWidth: 200,
                //dropDownMaxHeight: 15,
                //dropDownMinHeight: 15,
                //textKey: "DataValue",
                //valueKey: "DataId",
                //virtualization: true,
                //autoComplete: true,
                //headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                //footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                //itemTemplate: "<div>${DataValue}</div>",
                //placeHolder: "Please select a Item",
                //filterExprUrlKey: 'startsWith',
                //highlightMatchesMode: "startsWith",//startsWith
                //filteringCondition: "startsWith",

                multiSelection: {
                    enabled: true,
                    showCheckboxes: true,
                },

            });

            //$.each(response.d, function () {
            //    $('#pcom').append($("<label><input type='checkbox' id='chkcompany-" + this.Id + "' class='chkcompany' name='chkcompany' title='" + this.Value + "' value=" + this.Id + " onchange='Changeitem(this)' />&nbsp;&nbsp;" + this.Value + "</label><br id='RBchkcompany'</br>"));
            //});
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindKeyNumber(Style, KeyNo) {

    if (Style == 0)
        Style = GetValue("DvStyle");

    if ($("#HKeyNo").val() != "0") {
        KeyNo = $("#HKeyNo").val();
        $("#HKeyNo").val('0');
    }
    BindKeyNoApi("DvKeyNo", Style, 0, 0, { SelectedValue: KeyNo, OrderType: 1, dropDownWidth: 200, width: 150, height: 25, placeHolder: 'Key Number ...', searchMode: 'containsignorecase', autoComplete: false });


    //$('#ddl_KeyNo').find('option').remove();

    //var JDDLBuyer = $('#DDLBuyer').find("Option:selected").val();
    //var Jddl_Style = "";
    //if (StyleID == "") {
    //    Jddl_Style = $('#ddl_Style').find("Option:selected").val();
    //} else {
    //    Jddl_Style = StyleID;
    //}
    //var Jddl_Fabric = 0
    //var Jddl_Print = 0
    //var Jddl_Colour = 0
    //var Jddl_Quality = "0"; //$('#ddl_Quality').find("Option:selected").val();
    //var Jcompcode = $("#HCompCode").val()

    //$.ajax(
    //{
    //    type: "GET",
    //    url: URL + "/BindKeyNumber",
    //    contentType: "application/json; charset=utf-8",
    //    data: {
    //        Compcode: JSON.stringify(Jcompcode), Buyer: JSON.stringify(JDDLBuyer), Style: JSON.stringify(Jddl_Style), Fabric: JSON.stringify(Jddl_Fabric)
    //        , Print: JSON.stringify(Jddl_Print), Colour: JSON.stringify(Jddl_Colour), Quality: JSON.stringify(Jddl_Quality)
    //    },
    //    dataType: "json",
    //    async: false,
    //    success: function (response) {
    //        $('#ddl_KeyNo').append($("<option ></option>").attr("value", "0").text("-Select-"));
    //        $.each(response.d, function () {
    //            $('#ddl_KeyNo').append($("<option></option>").attr("value", this.Id).text(this.Value));

    //        });
    //    },
    //    failure: function (errMsg) {
    //        $('#errorMessage').text(errMsg);
    //    }
    //});
}
function BindDesc(KeyNo) {
    $('#ddl_Desc').find('option').remove();

    var JDDLBuyer = GetValue("DvBuyer");
    var Jddl_Style = GetValue("DvStyle");
    if ($("#CHKCompl").prop('checked')) {
        JFDate = $("#txtFromDt").val();
        JTDate = $("#txtToDt").val();
    } else {
        JFDate = "";
        JTDate = "";
    }


    var Jddl_Fabric = "0";
    var Jddl_Print = "0"//$('#ddl_Print').find("Option:selected").val();
    var Jddl_Colour = "0"//$('#ddl_Colour').find("Option:selected").val();
    var Jddl_Quality = "0"; //$('#ddl_Quality').find("Option:selected").val();
    //var Jcompcode = $("#HCompCode").val()
    var Jcompcode = $("#HPrimisesID").val();

    var JKeyNumber = KeyNo;
    if (KeyNo == "") {
        JKeyNumber = GetValue("DvKeyNo");
        if (JKeyNumber == "" || JKeyNumber == "0")
            JKeyNumber = $("#DvKeyNo input").val();
    }

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindDescription",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(Jcompcode), Buyer: JSON.stringify(JDDLBuyer), Style: JSON.stringify(Jddl_Style), Fabric: JSON.stringify(Jddl_Fabric)
            , Print: JSON.stringify(Jddl_Print), Colour: JSON.stringify(Jddl_Colour), Quality: JSON.stringify(Jddl_Quality)
            , KeyNo: JSON.stringify(JKeyNumber), FDate: JSON.stringify(JFDate), TDate: JSON.stringify(JTDate)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#ddl_Desc').append($("<option ></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#ddl_Desc').append($("<option></option>").attr("value", this.Id).text(this.Value));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindEdpnuber(KeyNo) {
    $('#ddl_EdpNo').find('option').remove();
    //var JDDLBuyer = $('#DDLBuyer').find("Option:selected").val();
    //if (typeof JDDLBuyer === "undefined") {
    //    JDDLBuyer = 0;
    //}

    //var Jddl_Style = $('#ddl_Style').find("Option:selected").val();
    //if (typeof Jddl_Style === "undefined") {
    //    Jddl_Style = 0;
    //}

    var JDDLBuyer = GetValue("DvBuyer");
    var Jddl_Style = GetValue("DvStyle");

    var Jddl_Fabric = "0";
    var Jddl_Print = "0"//$('#ddl_Print').find("Option:selected").val();
    var Jddl_Colour = "0"//$('#ddl_Colour').find("Option:selected").val();
    var Jddl_Quality = "0"; //$('#ddl_Quality').find("Option:selected").val();
    //var Jcompcode = $("#HCompCode").val()
    var Jcompcode = $("#HPrimisesID").val();
    var JKeyNumber = KeyNo
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindEdpnuber",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(Jcompcode), Buyer: JSON.stringify(JDDLBuyer), Style: JSON.stringify(Jddl_Style), Fabric: JSON.stringify(Jddl_Fabric)
            , Print: JSON.stringify(Jddl_Print), Colour: JSON.stringify(Jddl_Colour), Quality: JSON.stringify(Jddl_Quality), KeyNo: JSON.stringify(JKeyNumber)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#ddl_EdpNo').append($("<option ></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#ddl_EdpNo').append($("<option></option>").attr("value", this.Id).text(this.Value));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function Translbl(id, data) {

    $("#transferdatafrom").val(id)
    $("#transferdatafromData").val(data)
    $(".MainList").removeClass('Active');
    $("#lblJob-" + id).addClass('Active');
    var one = $("#transferdatafrom").val()
    var two = $("#transferdatafromData").val()

}
function Translblto(id) {
    $("#transferdatato").val(id)
    $(".MainListTo").removeClass('Active');
    $("#lblJobt-" + id).addClass('Active');
}
function BindGridStyleWise(StyleID, CStyle) {

    $('#JqGridStyleWise').jqGrid('GridUnload');

    $("#JqGridStyleWise").jqGrid({
        url: URL + "/GridStyle",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { StyleID: StyleID.trim(), CustomStyle: CStyle.trim() },
        colNames: ['Premises', 'Key Number', 'Style',
            'Buyer/Marchent', 'Brand', 'Order Date', 'Order<br/> Qty', 'Shipped<br/> Qty', 'Shipped<br/> Date', 'Shipped Status', '', '', '', ''],
        colModel: [
                       // { name: 'Check_Box', index: 'Check_Box', editable: false, index: 'Check_Box', width: 60, align: 'center', resizable: false, edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }, formatter: checkboxFormatterStyle, sortable: false, search: false },
                        { name: 'Premises', index: 'Premises', align: 'left', width: 60, search: false },
                        { name: 'Key_NUmber', index: 'Key_NUmber', align: 'left', width: 70, search: false },
                        { name: 'StyleNO', index: 'StyleNO', align: 'left', width: 80, search: false },
                        { name: 'BuyerName', index: 'BuyerName', align: 'left', width: 120, search: false },
                        { name: 'BrandName', index: 'BrandName', align: 'left', width: 60, search: false },
                        { name: 'ORDER_DATE', index: 'ORDER_DATE', align: 'left', width: 80, search: false },
                        { name: 'OrderQty', index: 'OrderQty', align: 'right', width: 60, search: false },
                        { name: 'ShippedQty', index: 'ShippedQty', align: 'right', width: 60, search: false },
                        { name: 'Final_Ship_Date', index: 'Final_Ship_Date', align: 'right', width: 60, search: false },
                        { name: 'ShippedStatus', index: 'ShippedStatus', align: 'right', width: 60, search: false },

                        //HiddenField
                        { name: 'is_Checked', index: 'is_Checked', align: 'left', hidden: true },
                        { name: 'StyleID', index: 'StyleID', align: 'left', hidden: true },
                        { name: 'Premisesid', index: 'Premisesid', align: 'left', hidden: true },
                        { name: 'BuyerID', index: 'BuyerID', align: 'left', hidden: true },
        ],
        pager: '#JqGridStyleWisePagging',
        height: 300,
        width: 900,
        rowNum: 20,
        rowList: [30, 60, 90, 100, 130, 160, 190, 200],
        sortorder: 'desc',
        cellsubmit: 'clientArray',
        editurl: 'clientArray',
        edittext: 'Edit',
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        multiselect: true,
        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
        },
        loadComplete: function (data) {
            if (CStyle == '') {
                if (data != null) {
                    if ($("#JqGridStyleWise").getDataIDs().length > 1)
                        SearchPopupStyleChild();
                    else {
                        var KeyNo = $('#JqGridStyleWise').jqGrid("getCell", 1, 'Key_NUmber');

                    }
                }
            }

            $("#cb_JqGridStyleWise").hide();
        },
        beforeSelectRow: function (rowid, e) {
            jQuery("#JqGridStyleWise").jqGrid('resetSelection');
            return (true);
        }


    });
    $("#JqGridStyleWise").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, });
}
function SearchPopupStyleChild() {
    $("#DivStyle").dialog({
        // title: "Search Requisition Number",
        width: 950,
        height: 500,
        resizable: false,
        modal: true,
        autoOpen: false,
        position: ['center', 'center'],
        //   show: 'blind',
        //  hide: 'blind',
    });
    $('#DivStyle').dialog('open');
    $('#DivStyle').parent().appendTo($("form:first"))
    return false;


}
$(document).click(function (e) {
    $("#Clone1").remove();
});
function ExpandDropdown(DDlCtrl, TxtCtrl, FunType) {
    setTimeout(function () {
        $("#Clone1").remove();

        var $target = $(DDlCtrl);
        var CurrText = $(TxtCtrl).val();
        var Check = 0;

        $target.find('option').each(function (index, item) {
            var Optext = $(this).text().toUpperCase();
            if (Optext.indexOf(CurrText.toUpperCase()) > -1) {
                $(this).show();
                Check += 1;
            }
            else {
                $(this).hide();
            }
        });

        if (Check == 0)
            return;


        var $clone = $target.clone().removeAttr('id');
        $clone.prop({ id: "Clone1", name: "Clone1" });
        $target.prop({ id: $(DDlCtrl).attr('id'), name: $(DDlCtrl).attr('id') });

        $clone.val($target.val()).css({
            overflow: "auto",
            position: 'absolute',
            'z-index': 9999,
            left: $target.offset().left,
            top: $target.offset().top + $target.outerHeight(),
            width: $target.outerWidth() + 50,
            height: "300px"
        }).attr('size', $clone.find('option').length > 10 ? 10 : $clone.find('option').length).change(function () {
            $target.val($clone.val());
            $(TxtCtrl).val($clone.find('option:selected').text());
            BindAtChange(FunType);
            return false;

        }).on('click blur', function () {
            $(this).remove();
        }).on('click keypress', function () {
            $target.val($clone.val());
            $(TxtCtrl).val($clone.find('option:selected').text());
            BindAtChange(FunType);
            $(this).remove();
            return false;
        });
        $('body').append($clone);

        $(TxtCtrl).keypress(function (e) {
            if (e.which == 0) {
                $clone.focus();
            }
        });

        $clone.keypress(function (e) {
            if (e.which == 8) {
                $(TxtCtrl).focus();
            }
        });


    }, 100);

}
function BindAtChange(Type) {

    if (Type == 'Style') {
        BindKeyNumber(0, 0);
    }



}
function GlobalMasterSearchByStyle(StyleIds, Key_NUmbers) {

    var idDetails = jQuery("#JqGridStyleWise_Master").getDataIDs();

    var Arrindex = 0;

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        var ch = $('#checkboxFormatterStyleMaster-' + CurrRow).prop('checked');
        if (ch == true) {

            var style = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'StyleID');
            var Key_NUmber = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'Key_NUmber');

            var KeyNo = $('#JqGridStyleWise_Master').jqGrid("getCell", CurrRow, 'Key_NUmber');
            var StyleID = $('#JqGridStyleWise_Master').jqGrid("getCell", CurrRow, 'StyleID');
            var BuyerID = $('#JqGridStyleWise_Master').jqGrid("getCell", CurrRow, 'BuyerID');
            var BrandName = $('#JqGridStyleWise_Master').jqGrid("getCell", CurrRow, 'BrandName');
            var Premises = $('#JqGridStyleWise_Master').jqGrid("getCell", CurrRow, 'Premises');
            $("#HKeyNo").val(KeyNo);

            BindDetailOnStyleSearch(KeyNo);

            //$("#txtKey_Number").val(KeyNo);

            //   $("#pcom").igCombo("option", "textKey", 'UNIT-239');

            // $("#pcom").igCombo("select", Premises);



            //$('input[name=chkcompany]').each(function () {
            //    var title = $(this).attr("title");
            //    var id = $(this).val()
            //    if (title.trim() == Premises.trim()) {
            //        $('.chkcompany').prop('checked', false);
            //        $("#chkcompany-" + id).attr('checked', 'checked');
            //    }
            //});

            // BindBuyer(id);

            //$("#DDLBuyer").val(BuyerID).attr('selected', 'Selected');
            //$("#txtUnit").val(Premises);
            //$("#HPrimisesID").val(id)

            // $("#ddl_Style").val(StyleID).attr('selected', 'Selected');

            //$("#ddl_KeyNo").val(KeyNo).attr('selected', 'Selected');




            //BindStyle(StyleID, BuyerID);
            //BindKeyNumber(StyleID, KeyNo);    


            break;


            // $('#DivStyle').dialog("close");
        }


    }
}
function GetSelectedItemfromDropDown(Dropdown) {

    var items = $("#" + Dropdown).igCombo('selectedItems');

    var checkedItems = "";
    var checkedText = "";
    if (items != null) {
        $.each(items, function (index) {
            checkedItems += items[index].data.DataId + ",";
            checkedText += items[index].data.DataValue.trim() + ",";
        });
        $("#" + Dropdown).attr('title', checkedText);
    }


    return checkedItems;

}
function CheckedAllItems(Ctrl, CtrlDDL) {
    var ReportType = $("#HReportType").val();

    if ($(Ctrl).prop('checked')) {
        $("#" + CtrlDDL).igCombo("selectAll");
        $('#BtnExecute').removeClass('btnNew');
        $('#BtnExecute').addClass('btnNewHighlighted');
    }
    else {
        $("#" + CtrlDDL).igCombo("deselectAll");
        $('#BtnExecute').removeClass('btnNewHighlighted');
        $('#BtnExecute').addClass('btnNew');
    }
    var AllItems = GetSelectedItemfromDropDown(CtrlDDL);

    if (ReportType == 1 || ReportType == 2)
        BindJob();

    $("#HPrimisesID").val(AllItems);
}
function BindDetailOnStyleSearch(KeyNo) {
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindStyleDetail",
        contentType: "application/json; charset=utf-8",
        data: {
            KeyNo: JSON.stringify(KeyNo)
        },
        dataType: "json",
        async: false,
        success: function (response) {

            $.each(response.d, function () {
                //$("#HPrimisesID").val(this.Compcode);

                // $("#pcom").igCombo('value', this.Compcode);

                $("#pcom").igCombo("selectAll");

                var Premises = GetSelectedItemfromDropDown('pcom');
                $("#HPrimisesID").val(Premises);

                $("#HStyleID").val(this.Style);
                $("#DvBuyer").jqxComboBox('val', this.Buyer_Name);

                var MinChallanNo = this.minCh_Ord_dt.replace(' ', '-').replace(' ', '-');
                var MaxChallanNo = this.MaxCh_Ord_dt.replace(' ', '-').replace(' ', '-');
                var ReportType = $("#HReportType").val();
                if (ReportType == 1) {
                    $("#txtFromDt").val(MinChallanNo)
                    $("#txtToDt").val(MaxChallanNo);
                    $('#CHKCompl').prop('checked', true);
                }



                //  BindJob();
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}