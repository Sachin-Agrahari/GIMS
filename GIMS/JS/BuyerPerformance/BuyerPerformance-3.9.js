var URL = "buyerwise-performance.aspx";
var Keyenter = 0;

$(document).ready(function () {
    $("#TxtglobalSearch").show();
    //$("#Mastermainmenu").hide();
    //$("#2Div1024").hide();
    //$("#divFillter").hide();

    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;

    BindMenu();
    BindPONO();
    // BindGrdBudSummery();
    $("#DDL_Premisess").hide()
    $('#DivPremisess').hover(function () {
        $('#DDL_Premisess').slideDown({ direction: "Left" }, 5);
    },
    function () {
        $('#DDL_Premisess').slideUp({ direction: "Left" }, "fast");
    });

    // Buyer 
    //$("#DDL_Buyer").hide()
    //$('#DivBuyer').hover(function () {
    //    $('#DDL_Buyer').slideDown({ direction: "Left" }, 5);
    //},
    //function () {
    //    $('#DDL_Buyer').slideUp({ direction: "Left" }, "fast");
    //});

    $("#DDLBuyer").click(function () {
        $("#DDL_Buyer").slideToggle();

    });

    $("#DVBuyer").mouseout(function (event) {
        var list = traverseChildren(DVBuyer);
        var e = event.toElement || event.relatedTarget;

        if (!!~list.indexOf(e)) {
            return;
        }

        $("#DDL_Buyer").slideToggle();

        if ($("#txtBuyer").val() != $('#DDLBuyer').attr('title')) {
            //   $("#txtStyleNO").val('-Style-');
            BindKeyNO('DDLKeyNumber', 3, 0);
            $('#DDLBuyer').attr('title', $("#txtBuyer").val());
        }
    });

    $("#txtBuyer").click(function () {
        $("#DDL_Buyer").slideToggle();
    });

    function traverseChildren(elem) {
        var children = [];
        var q = [];
        q.push(elem);
        while (q.length > 0) {
            var elem = q.pop();
            children.push(elem);
            pushAll(elem.children);
        }
        function pushAll(elemArray) {
            for (var i = 0; i < elemArray.length; i++) {
                q.push(elemArray[i]);
            }
        }
        return children;
    }

    $(".txtBuyer").click(function () {
        $(".cBuyer").prop('checked', $(this).prop('checked'));
        var text = "";
        var BuyerID = "";
        var PrmisesID = "";
        $('.cBuyer:checked').each(function () {
            text += $(this)[0].nextSibling.nodeValue + ',';
            BuyerID += $(this).val() + ',';
        });
        $('input[name=Premisess]:checked').each(function () {
            PrmisesID += $(this).val() + ',';
        });

        Bind_Brand(BuyerID, PrmisesID);

        text = text.substring(0, text.length - 1);
        $("#txtStyle").val("");
        $("#txtkeynumber").val("");
        $('#Dll_Style').find('option').remove();
        $('#Dll_KeyNumber').find('option').remove();
        $('#TxtBuyer').val(text);
        $('#TxtBuyer').attr('title', text);

        GetKeyNumber();
    });

    // Buyer 
    $("#DDL_Brand").hide()
    $('#DivBrand').hover(function () {
        $('#DDL_Brand').slideDown({ direction: "Left" }, 5);
    },
    function () {
        $('#DDL_Brand').slideUp({ direction: "Left" }, "fast");
    });
    $("#DDL_KeyNumber").hide()
    $('#DivKeyNumber').hover(function () {
        $('#DDL_KeyNumber').slideDown({ direction: "Left" }, 5);
    },
    function () {
        $('#DDL_KeyNumber').slideUp({ direction: "Left" }, "fast");
    });
    //  $('#Dll_Style').editableSelect({ filter: false });
    //DropDown Change Event
    $('#Dll_Style').change(function () {
        $('#DDLFabric').find('option').remove();

        var Style = $(this).find("option:selected").text();
        $("#txtStyle").val(Style);
        var PrmisesID = "";
        var BuyerID = "";
        var BrandID = "";
        var Dll_StyleID = "";

        $('input[name=Premisess]:checked').each(function () {
            PrmisesID += $(this).val() + ',';
        });

        $('input[name=Buyer]:checked').each(function () {
            BuyerID += $(this).val() + ',';
        });

        BrandID = $('#DLL_Brand').find("option:selected").val();
        Dll_StyleID = $('#Dll_Style').find("option:selected").val();
        Bind_KeyNumber(PrmisesID, BuyerID, BrandID, Dll_StyleID);
        GetKeyNumber();
        $("#txtkeynumber").val("");
    });

    $('#DLL_Brand').change(function () {
        var PrmisesID = "";
        var BuyerID = "";
        var Dll_StyleID = "";
        var BrandID = "";

        $('input[name=Premisess]:checked').each(function () {
            PrmisesID += $(this).val() + ',';
        });
        $('input[name=Buyer]:checked').each(function () {
            BuyerID += $(this).val() + ',';
        });
        BrandID = $('#DLL_Brand').find("option:selected").val();
        $("#txtStyle").text("");

        Bind_Style(PrmisesID, BuyerID, BrandID);
        GetKeyNumber();
        $('#Dll_KeyNumber').find('option').remove();
        $("#txtStyle").val("");
        $("#txtkeynumber").val("");
    });

    $('#Dll_KeyNumber').change(function () {
        var KeyNumber = $(this).find("option:selected").text();
        $('#txtkeynumber').val(KeyNumber);
        GetKeyNumber();
    });

    $("#ChkPremisessAll").click(function () {
        $("#TxtBuyer").val("");
        $("#txtStyle").val("");
        $("#txtkeynumber").val("");
        $('#DLL_Brand').find('option').remove();
        $('#Dll_Style').find('option').remove();
        $('#Dll_KeyNumber').find('option').remove();
        $('#DDLFabric').find('option').remove();
        $("#BuyerSelAll").prop("checked", false);

        var text = "";
        var PrmisesID = "";
        $(".cPremisess").prop('checked', $(this).prop('checked'));

        $('.cPremisess:checked').each(function () {
            text += $(this)[0].nextSibling.nodeValue + ',';
            PrmisesID += $(this).val() + ',';
        });

        BindBuyer(PrmisesID);
        GetKeyNumber();

        text = text.substring(0, text.length - 1);
        PrmisesID = PrmisesID.substring(0, PrmisesID.length - 1);
        $('#TxtPremisess').val(text);
        $('#TxtPremisess').attr('title', text);
    });

    $('.cPremisess').click(function () {
        var CheckedPremiseNO = $(".cPremisess:checked").length;
        var AllPremisesno = $(".cPremisess").length;
        $("#BuyerSelAll").prop("checked", false);
        if (AllPremisesno == CheckedPremiseNO) {
            $("#ChkPremisessAll").prop("checked", true);
        }
        else {
            $("#ChkPremisessAll").prop("checked", false);
        }

        var HPrimisesID = $("#HPrimisesID").text();
        var PrmisesID = "";
        var text = "";
        $('.cPremisess:checked').each(function () {
            var Premisess = $(this).val();
            PrmisesID += $(this).val() + ',';
            text += $(this)[0].nextSibling.nodeValue + ',';

            text = text.substring(0, text.length - 1);
            $('#TxtPremisess').val(text);
            $('#TxtPremisess').attr('title', text);


        });
        BindBuyer(PrmisesID);
        GetKeyNumber();
        BindFabric();

    });
    $('#txtDateFrom').change(function () {
        $("#TxtBuyer").val("");
        $("#txtStyle").val("");
        $("#txtkeynumber").val("");
        $('#DLL_Brand').find('option').remove();
        $('#Dll_Style').find('option').remove();
        $('#Dll_KeyNumber').find('option').remove();
        $('#DDLFabric').find('option').remove();
        $("#BuyerSelAll").prop("checked", false);

        var PrmisesID = "";
        $('.cPremisess:checked').each(function () {
            PrmisesID += $(this).val() + ',';
        });

        BindBuyer(PrmisesID);
        GetKeyNumber();
        BindFabric();
    });
    $('#txtDateTo').change(function () {
        $("#TxtBuyer").val("");
        $("#txtStyle").val("");
        $("#txtkeynumber").val("");
        $('#DLL_Brand').find('option').remove();
        $('#Dll_Style').find('option').remove();
        $('#Dll_KeyNumber').find('option').remove();
        $('#DDLFabric').find('option').remove();
        $("#BuyerSelAll").prop("checked", false);
        var PrmisesID = "";
        $('.cPremisess:checked').each(function () {
            PrmisesID += $(this).val() + ',';
        });

        BindBuyer(PrmisesID);
        GetKeyNumber();
        BindFabric();

    });

    //Change Evnet  	Status Hide and Show
    $('#Dll_Status').change(function () {
        var currentYearTor = (new Date).getFullYear();
        var currentYearTo = (new Date).getFullYear() + 2;
        //  var currentMonth = (new Date).getMonth() + 4;

        var Dll_Status = $('#Dll_Status').find("option:selected").val();
        if (Dll_Status == "0") {
            $("#lblpcd").show();
            $("#lblDelDate").hide();
            $("#spDateFrom").hide();
            $("#txtDateFrom").hide();
            $('input[id=RadiosExfactory]').attr('checked', true);
            $('#txtDateTo').datepicker({
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "+3M");

        } else {
            $("#lblpcd").hide();
            $("#lblDelDate").show();
            $("#spDateFrom").show();
            $("#txtDateFrom").show();

            $('#txtDateTo').datepicker({
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "18-Jun-" + currentYearTo + "");
            $('input[id=RadiosExfactory]').attr('checked', false)
            $('input[id=RadiosDelDate]').attr('checked', true)

        }
        var PrmisesID = "";
        $('input[name=Premisess]:checked').each(function () {
            PrmisesID += $(this).val() + ',';
        });
        BindBuyer(PrmisesID);
        GetKeyNumber();

    });
    var Dll_Status = $('#Dll_Status').find("option:selected").val();
    if (Dll_Status == "1") {
        $("#lblpcd").hide();
    } else {
        $("#lblpcd").show();
    }
    // Change Event Buyer and Merchant Chec Box
    RadioButtonChangBuyerAndMerchant();
    // Change Event Del.Date and Exfactory  CheckBox
    RadioButtonChangeDate();
    //Key Style Wise Search
    //$('#txtStyle').keypress(function (event) {
    //    var Check = CheckSession();
    //    var number = Check.replace(/[^0-9]/g, '')
    //    if (number == 0)
    //        return;

    //    if (event.which == 13) {
    //        var txtStyle = $("#txtStyle").val()

    //        //alert(txtStyle)
    //        if (txtStyle != "") {
    //            var StyleID = $("#txtStyle").val();
    //            BindGridStyleWise(StyleID, '', '');
    //            return false;
    //        }
    //        return false;
    //    }
    //});

    $('#txtFabric').keypress(function (event) {
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;

        if (event.which == 13) {
            var txtFabric = $("#txtFabric").val();

            if (txtFabric != "") {
                BindGridStyleWise('', '', txtFabric);
            }

            return false;
        }
    });

    $('#txtkeynumber').keypress(function (event) {
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;

        if (event.which == 13) {
            Keyenter = 1;
            GetKeyNumber();
            return false;
        }
    });

    // Search CostumStyle 
    $('#txtsearchstyle').keypress(function (event) {

        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;

        if (event.which == 13) {
            var StyleID = $("#txtStyle").val();
            var CStyle = $("#txtsearchstyle").val();

            BindGridStyleWise(StyleID, CStyle, '');
            SearchPopupStyle();
            return false;
        }
    });

    //// Menu Bar
    $(function () {
        if ($.browser.msie && $.browser.version.substr(0, 1) < 7) {
            $('li').has('ul').mouseover(function () {
                $(this).children('ul').css('visibility', 'visible');
            }).mouseout(function () {
                $(this).children('ul').css('visibility', 'hidden');
            })
        }

        /* Mobile */
        $('#menu-wrap').prepend('<div id="menu-trigger">Menu</div>');
        $("#menu-trigger").on("click", function () {
            $("#menu").slideToggle("right");
        });

        // iPad
        var isiPad = navigator.userAgent.match(/iPad/i) != null;
        if (isiPad) $('#menu ul').addClass('no-transition');
    });

    $("#btnSearchStyle").click(function () {
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;
        // if()
        var selRowIds = jQuery('#JqGridStyleWise').jqGrid('getGridParam', 'selarrrow');
        if (selRowIds.length == "0") {
            $('#DivStyle').dialog("option", "hide", { effect: "explode", duration: 1000 }).dialog("close");
        } else {
            FindStylewiseKeyNumber();
            BindGrdBudSummery(0);
            //$('#DivStyle').dialog('close');
            $('#DivStyle').dialog("option", "hide", { effect: "explode", duration: 1000 }).dialog("close");
        }
    });
    // Menu Bar Find value find
    $('.art-vmenu li').click(function (e) {
        GetAllKeyBudSummaryGrid();
        var AllKeyNO = $("#HGetKeynoBudSum").text();
        var txtDateFrom = $("#txtDateFrom").val();
        var txtDateTo = $("#txtDateTo").val();
        var DDL_PONO = $('#DDL_PONO').find("option:selected").val();
        var txtli = $(this).find("a.t").text()
        if (txtli.trim() == "PO DETAIL") {
            if (DDL_PONO == "0") {
                alert("Please Select Po Number")
                return false;
            }

            url = "POStatusPopUp.aspx?Key_number=" + AllKeyNO + "&FDate=" + txtDateFrom + "&Todate=" + txtDateTo + "&PONO=" + DDL_PONO + "&Type=F";
            window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
            return;
        }


        var AllKeyNO = $("#HGetKeynoBudSum").text();
        if (AllKeyNO.trim() == "") {
            alert('Please select at least one record.')
            return false;
        }

        OrderLink(txtli);
        InvertoryLink(txtli);
        ProductionLink(txtli);
        IELink(txtli);

    });

    $('.artc-vmenu li').click(function (e) {
        GetAllKeyBudSummaryGrid();
        var AllKeyNO = $("#HGetKeynoBudSum").text();
        if (AllKeyNO.trim() == "") {
            alert('Please select at least one record.')
            return false;
        }

        var txtli = $(this).find("a.s").text();

        var GetParentFab = $(this).find("a.s").closest("#56").attr('id');
        var GetParentAcc = $(this).find("a.s").closest("#48").attr('id');
        //if (GetParentFab == 56) {
        //    InvertoryFabricLink(txtli);
        //}
        //else {
        //    InvertoryAccessoryLink(txtli);
        //}
        //InvertoryfabricStatusLink(txtli);

    });
    $('ul.artcs-vmenu li').click(function (e) {
        GetAllKeyBudSummaryGrid();

        var AllKeyNO = $("#HGetKeynoBudSum").text();
        if (AllKeyNO.trim() == "") {
            alert('Please select at least one record.')
            return false;
        }

        var txtli = $(this).find("a.g").text()

        var GetParenApttterCutt = $(this).find("a.g").closest("#26").attr('id');
        alert(GetParenApttterCutt);
        var GetParentaAfterShpped = $(this).find("a.g").closest("#41").attr('id');
        if (GetParenApttterCutt == 26) {
            InvertoryfabricStatusAfterCutting(txtli);
        }
        else {
            InvertoryfabricStatusAfterShipped(txtli);
        }


    });
    $('#lblFilter').click(function () {

        if ($('#pollSlider-button').css("margin-right") == "282px") {
            $('#DvMain').animate({ "margin-right": '-=282' });
            $('#pollSlider-button').animate({ "margin-right": '-=282' });
        }
        else {
            $('#DvMain').animate({ "margin-right": '+=282' });
            $('#pollSlider-button').animate({ "margin-right": '+=282' });
        }
    });


    $('#LnkMore').click(function () {

        //if ($('#Br1').css('display') == 'none') {
        //    $("#Br1").css("display", "");
        //    $("#Br2").css("display", "");
        //    //$("#Br3").css("display", "");
        //} else {
        //    $("#Br1").css("display", "none");
        //    $("#Br2").css("display", "none");
        //    //$("#Br3").css("display", "none");
        //}
        // $("#tblPO").removeAttr("display");
        $("#DvMain").slideToggle();

    });

    $("#lblGropBy").click(function () {

        var GroupBy = $('#textbxGrupBy').val();
        if (GroupBy == "") {
            alert("Please Select Group By Check Box")
            return false;

        } else {

            PopoGridBudSummary();
            PopBudSummary();
        }

    })
    GetValueGroupBy();

    $("#btnMorefilter").click(function () {
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;
        var txtKeynoAndStyle = $("#txtKeynoAndStyle").val();
        if (txtKeynoAndStyle == "") {
            alert("Please Enter Value")
            return false;
        }
        BindGetStyelWiseKeyNumber();


    })
    $("#MainExcel").click(function (e) {
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;
        fnExcelReportmainGrid();
        // exportGrid();

        // window.open('data:application/vnd.ms-excel,' + encodeURIComponent($('#BudSummary').html()));
        // e.preventDefault();
        //  createExcelFromGrid("JqGridBudSummery", "Budgeting Report");
    })
    $('#Mainprint').click(function () {
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;

        var pageTitle = 'Page Title',
            win = window.open('', 'Print', 'width=1000,height=300');
        win.document.write('<html><head><title>' + pageTitle + '</title>' +
            '<link rel="stylesheet" href="#">' +
            '</head><body>' + $('#BudSummary')[0].outerHTML + '</body></html>');
        win.document.close();
        win.print();
        win.close();
        return false;
    });
    $('#IMprint').click(function () {

        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;

        var pageTitle = 'Page Title',
            win = window.open('', 'Print', 'width=1000,height=300');
        win.document.write('<html><head><title>' + pageTitle + '</title>' +
            '<link rel="stylesheet" href="#">' +
            '</head><body>' + $('#print')[0].outerHTML + '</body></html>');
        win.document.close();
        win.print();
        win.close();
        return false;
    });
    $('#IExcel').click(function () {
        // var name = "ShipmentDetail";
        //var tableToExcel = (function () {
        //    var uri = 'data:application/vnd.ms-excel;base64,', template = '{table} '
        //           , base64 = function (s) { return window.btoa(unescape(encodeURIComponent(s))) }
        //           , format = function (s, c) { return s.replace(/{(\w+)}/g, function (m, p) { return c[p]; }) }
        //    return function (table, name, filename) {
        //        if (!table.nodeType) table = document.getElementById(table)
        //        var ctx = { worksheet: name || 'Worksheet', table: table.innerHTML }
        //    })

        //  write_to_excel();
        //  window.open('data=' + encodeURIComponent($('#print').html()) + '&name=' + name);
        //   window.open('data:application/vnd.ms-excel,filename=filename.xls,' + encodeURIComponent($('#print').html()));
        // window.open('data:application/vnd.ms-' + defaults.type + ';filename=exportData.xlsx;' + base64data);
        //  window.open('data:application/vnd.ms-excel,filename=' + name + ',' + encodeURIComponent($('#print').html()));
        //  e.preventDefault();
        fnExcelReportShippment();
        //     ShpimnetSummary("JqGridBudSummaryPopup", "ShipmentDetail");
    });
    var AllkeyStyle = "";
    $("#txtKeynoAndStyle").keypress(function (event) {
        if (event.which === 13) {

            var txtKeynoAndStyle = $("#txtKeynoAndStyle").val();
            AllkeyStyle += "," + txtKeynoAndStyle;

            $("#HMulKeyNos").val(AllkeyStyle);

            if (AllkeyStyle == "") {
                alert("Please Enter Value")
                return false;
            }
            BindGetStyelWiseKeyNumber();

            return false;
        }
    });

    $("#btnClear").click(function () {
        $("#txtKeynoAndStyle").val('');
        $("#HMulKeyNos").val('');
        AllkeyStyle = "";
        $("#HKeyNumber").text('');
        GetKeyNumber();
    });

});
function fillerSlider() {
    $("#tblFillter").slideToggle();

    if ($("#imgbt").attr("src").indexOf('Plus') > 0) {
        $("#imgbt").attr("src", "/images/minus.gif");
    }
    else {
        $("#imgbt").attr("src", "/images/Plus1.png");
    }


};
function OnLoadCallEditMethod(CompCode, LoginName, UserProfile, PrmisesID, UserID, Style_no, Key_Number) {
    $("#HCompanyID").text('');
    $("#HCompCode").text(CompCode);
    $("#HUserProfile").text(UserProfile);
    $("#HPrimisesID").text(PrmisesID);
    $("#HUserID").text(UserID);

    if (Key_Number != "") {
        $("#HKeyNumber").text(Key_Number);
        BindGrdBudSummery(0)
    }
    else {
        if (Style_no != "") {
            $("#Mastermainmenu").hide();
            $("#2Div1024").hide();
            $("#divFillter").hide();
            $("#txtStyle").val(Style_no);
            var txtStyle = $("#txtStyle").val();
            if (txtStyle != "") {
                var StyleID = $("#txtStyle").val();
                // BindGridStyleWise(StyleID, '', '');
                SearchPopupStyle();
                BindGridStyleWise_Master(StyleID, '', '');
            }
        }
        else {
            $("#Mastermainmenu").show();
            $("#2Div1024").show();
            $("#divFillter").show();
        }

        //DatePicker

        BindPremises();
        var currentYearFrom = (new Date).getFullYear();
        var currentYearTo = (new Date).getFullYear() + 2;

        $('#txtDateFrom').datepicker({
            dateFormat: 'dd-M-yy',
        }).datepicker("setDate", "-1M");

        $('#txtDateTo').datepicker({
            dateFormat: 'dd-M-yy',
        }).datepicker("setDate", "0");

        $("#HPrimisesID").text(PrmisesID);
        CheckedPremises();
        GetPreSetting();

        var PrmisesID = "";
        $('.cPremisess:checked').each(function () {
            PrmisesID += $(this).val() + ',';
        });
        BindBuyer(PrmisesID);
        GetKeyNumber();
    }

}
function GlobalMasterSearchByStyle(AllStyle, AllKeyNO) {
    //  $("input[name=ActivityType][value=3]").prop('checked', true);
    ///  BindTNAGrid(3);
}
function BindPremises() {

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindPremises",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {
            $('#BindPremisess').append($("<input type='checkbox' id='ChkPremisessAll' name='BindPremisess' class='txtpremiss'  />&nbsp;&nbsp;Select All <br/>"));
            $.each(response.d, function () {
                $('#BindPremisess').append($("<input type='checkbox' id='ChkPremisess' class='cPremisess' name='Premisess'   value=" + this.PREMISESID + " />&nbsp;&nbsp;" + this.PREMISES + "<br/>"));
                //  $('#BindBuyerName').append($("<input type='checkbox' id='ChkBuyer' class='cBuyer' name='Buyer'   value=" + this.PREMISESID + " />&nbsp;&nbsp;" + this.PREMISES + "<br/>"));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindBuyer(PrmisesID) {
    $('#DVBuyer').empty();

    //$('#BindBuyerName').find('label').remove();
    //$('#BindBuyerName').find('#RBr').remove();
    if (PrmisesID != '') {

        //$('#BindBuyerName').find('input[name=Premisess]').remove();
        var JShippedStatus = $('#Dll_Status').find("option:selected").val();
        var JRadioBtn_Buyer = $('input[name=RadioBtn_Buyer]:checked').val();
        var JCompcode = PrmisesID;
        var Jtxt_DateFrom = $("#txtDateFrom").val();
        var Jtxt_DateTo = $("#txtDateTo").val();
        var JRadioBtn_Dates = $('input[name=RadioBtn_Dates]:checked').val();

        JShippedStatus = "'" + JShippedStatus + "'";
        JRadioBtn_Buyer = "'" + JRadioBtn_Buyer + "'";
        JCompcode = "'" + JCompcode + "'";
        Jtxt_DateFrom = "'" + Jtxt_DateFrom + "'";
        Jtxt_DateTo = "'" + Jtxt_DateTo + "'";
        JRadioBtn_Dates = "'" + JRadioBtn_Dates + "'";

        $.ajax(
        {
            type: "GET",
            url: URL + "/BindBuyer",
            contentType: "application/json; charset=utf-8",
            data: {
                ShippedStatus: JShippedStatus, RadioBtn_Buyer: JRadioBtn_Buyer, Compcode: JCompcode, txt_DateFrom: Jtxt_DateFrom, txt_DateTo: Jtxt_DateTo,
                RadioBtn_Dates: JRadioBtn_Dates,
            },
            dataType: "json",
            async: false,
            success: function (response) {
                $.each(response.d, function () {
                    //                    $('#BindBuyerName').append($("<label><input type='checkbox' id='ChkBuyer' class='cBuyer' onclick='ChangeEventBuyer()' name='Buyer' value=" + this.id + " />&nbsp;&nbsp;" + this.Buyer + "</label><br id='RBr'</br>"));
                    $('#DVBuyer').append($("<label><input type='checkbox' id='ChkBuyer' class='cBuyer' onclick='ChangeEventBuyer()' name='Buyer' value=" + this.id + " />&nbsp;&nbsp;" + this.Buyer + "</label><br id='RBr'</br>"));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
    }
}
function Bind_Brand(BuyerID, PrmisesID) {

    $('#DLL_Brand').find('option').remove();
    var JShippedStatus = $('#Dll_Status').find("option:selected").val();
    var JRadioBtn_Buyer = $('input[name=RadioBtn_Buyer]:checked').val();
    var JCompcode = PrmisesID;
    var Jtxt_DateFrom = $("#txtDateFrom").val();
    var Jtxt_DateTo = $("#txtDateTo").val();
    var JRadioBtn_Dates = $('input[name=RadioBtn_Dates]:checked').val();

    $.ajax(
  {
      type: "GET",
      url: URL + "/BindBrind",
      contentType: "application/json; charset=utf-8",
      data: {
          ShippedStatus: JSON.stringify(JShippedStatus), RadioBtn_Buyer: JSON.stringify(JRadioBtn_Buyer), Compcode: JSON.stringify(JCompcode),
          txt_DateFrom: JSON.stringify(Jtxt_DateFrom), txt_DateTo: JSON.stringify(Jtxt_DateTo), RadioBtn_Dates: JSON.stringify(JRadioBtn_Dates), BuyerID: JSON.stringify(BuyerID)
      },
      dataType: "json",
      async: false,
      success: function (response) {
          $('#DLL_Brand').append($("<option></option>").attr("value", 0).text('-Select-'));
          $.each(response.d, function () {
              $('#DLL_Brand').append($("<option></option>").attr("value", this.brandID).text(this.brand));
          });
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  });

}
function Bind_Style(PrmisesID, BuyerID, BrandID) {
    $('#Dll_Style').find('option').remove();
    var JShippedStatus = $('#Dll_Status').find("option:selected").val();
    var JRadioBtn_Buyer = $('input[name=RadioBtn_Buyer]:checked').val();
    var JCompcode = PrmisesID;
    var Jtxt_DateFrom = $("#txtDateFrom").val();
    var Jtxt_DateTo = $("#txtDateTo").val();
    var JRadioBtn_Dates = $('input[name=RadioBtn_Dates]:checked').val();

    $.ajax(
  {
      type: "GET",
      url: URL + "/BindStyle",
      contentType: "application/json; charset=utf-8",
      data: {
          ShippedStatus: JSON.stringify(JShippedStatus), RadioBtn_Buyer: JSON.stringify(JRadioBtn_Buyer), Compcode: JSON.stringify(JCompcode),
          txt_DateFrom: JSON.stringify(Jtxt_DateFrom), txt_DateTo: JSON.stringify(Jtxt_DateTo), RadioBtn_Dates: JSON.stringify(JRadioBtn_Dates),
          BuyerID: JSON.stringify(BuyerID), BrandID: JSON.stringify(BrandID),
      },
      dataType: "json",
      async: false,
      success: function (response) {
          $('#Dll_Style').append($("<option></option>").attr("value", 0).text('-Select-'));
          $.each(response.d, function () {
              $('#Dll_Style').append($("<option></option>").attr("value", this.StyleID).text(this.Style));
          });
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  });

}
function Bind_KeyNumber(PrmisesID, BuyerID, BrandID, Dll_StyleID) {

    $('#Dll_KeyNumber').find('option').remove();
    var JShippedStatus = $('#Dll_Status').find("option:selected").val();
    var JRadioBtn_Buyer = $('input[name=RadioBtn_Buyer]:checked').val();
    var JCompcode = PrmisesID;
    var Jtxt_DateFrom = $("#txtDateFrom").val();
    var Jtxt_DateTo = $("#txtDateTo").val();
    var JRadioBtn_Dates = $('input[name=RadioBtn_Dates]:checked').val();
    var JBrandID = BrandID;
    var JStyleID = Dll_StyleID;
    var JBuyerId = BuyerID;


    $.ajax(
    {
        type: "GET",
        url: URL + "/BindKeynumber",
        contentType: "application/json; charset=utf-8",
        data: {
            ShippedStatus: JSON.stringify(JShippedStatus), RadioBtn_Buyer: JSON.stringify(JRadioBtn_Buyer), Compcode: JSON.stringify(JCompcode),
            txt_DateFrom: JSON.stringify(Jtxt_DateFrom), txt_DateTo: JSON.stringify(Jtxt_DateTo), RadioBtn_Dates: JSON.stringify(JRadioBtn_Dates),
            BrandID: JSON.stringify(JBrandID), StyleID: JSON.stringify(JStyleID), BuyerID: JSON.stringify(JBuyerId)

        },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                $('#Dll_KeyNumber').append($("<option></option>").attr("value", 0).text('-Select-'));
                $('#Dll_KeyNumber').append($("<option></option>").attr("value", this.KEY_NUMBER).text(this.KEYNo_OrderDate));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}
function BindFabric() {
    $('#DDLFabric').find('option').remove();
    var KeyNumber = $("#HKeyNumber").text();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindFabric",
        contentType: "application/json; charset=utf-8",
        data: { KeyNumber: JSON.stringify(KeyNumber), },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLFabric').append($("<option></option>").attr("value", 0).text('-Select-'));
            $.each(response.d, function () {
                $('#DDLFabric').append($("<option></option>").attr("value", this.FABRIC).text(this.FABRIC));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindPONO() {
    $('#DDL_PONO').find('option').remove();
    var KeyNumber = $("#HKeyNumber").text();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindPoNO",
        contentType: "application/json; charset=utf-8",
        data: { KeyNumber: JSON.stringify(KeyNumber), },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDL_PONO').append($("<option></option>").attr("value", 0).text('-Select-'));
            $.each(response.d, function () {
                $('#DDL_PONO').append($("<option></option>").attr("value", this.PONO).text(this.PONOID));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function CheckedPremises() {
    var HPrimisesID = $("#HPrimisesID").text();
    $("input[name='Premisess']").each(function () {
        var Premisess = $(this).val();
        if (HPrimisesID.trim() == Premisess.trim()) {
            $(":checkbox[value=" + HPrimisesID + "]").attr("checked", "true");
        }
        var text = "";
        $('.cPremisess:checked').each(function () {
            text += $(this)[0].nextSibling.nodeValue + ',';
        });
        text = text.substring(0, text.length - 1);
        $('#TxtPremisess').val(text);
        $('#TxtPremisess').attr('title', text);

    });
}
function ChangeEventPremises() {
    $('.cPremisess').on('click', function () {
        var text = "";
        var PrmisesID = "";
        $('.cPremisess:checked').each(function () {

            text += $(this)[0].nextSibling.nodeValue + ',';
            PrmisesID += $(this).val() + ',';
        });
        BindBuyer(PrmisesID);
        text = text.substring(0, text.length - 1);
        PrmisesID = PrmisesID.substring(0, PrmisesID.length - 1);
        $('#TxtPremisess').val(text);
        $('#TxtPremisess').attr('title', text);

    });
}
function ChangeEventBuyer() {

    var CheckedBuyer = $(".cBuyer:checked").length;
    var AllBuyer = $(".cBuyer").length;
    if (AllBuyer == CheckedBuyer) {
        $("#BuyerSelAll").prop("checked", true);
    }
    else {
        $("#BuyerSelAll").prop("checked", false);
    }

    var text = "";
    var BuyerID = "";
    var PrmisesID = "";
    $('.cBuyer:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue + ',';
        BuyerID += $(this).val() + ',';
    });
    $('input[name=Premisess]:checked').each(function () {
        PrmisesID += $(this).val() + ',';
    });

    Bind_Brand(BuyerID, PrmisesID);

    text = text.substring(0, text.length - 1);
    $("#txtStyle").val("");
    $("#txtkeynumber").val("");
    $('#Dll_Style').find('option').remove();
    $('#Dll_KeyNumber').find('option').remove();
    $('#TxtBuyer').val(text);
    $('#TxtBuyer').attr('title', text);

    GetKeyNumber();

}
function BindMenu() {
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindMenu",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (r) {
            $('#menu').append(r.d)
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function BindGrdBudSummery(callSearch) {
    var KeyNumber = "";
    KeyNumber = $("#HKeyNumber").text();

    var _HideSpecialRights = true;
    var UserID = $("#HUserID").text();

    $("#Mainprint").hide();
    $("#MainExcel").hide();

    var _Width1 = 150, _Width2 = 150, _Width3 = 70;

    if (UserID == 509 || UserID == 1019 || UserID == 1356) {
        _HideSpecialRights = false;
        _Width1 = 80;
        _Width2 = 100;
        _Width3 = 40;
        $('#DVLnkMore').show();

        $("#Mainprint").show();
        $("#MainExcel").show();

    }


    $('#JqGridBudSummery').jqGrid('GridUnload')
    $("#JqGridBudSummery").jqGrid({
        url: URL + "/GrdBudSummary",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        loadonce: true,
        ajaxGridOptions: { contentType: "application/json" },
        postData: { KeyNumber: KeyNumber },
        colNames: ['Premises'
            , 'Ship. Date', 'Buyer Name', 'Brand', 'Style','Key#', 'Desc.', 'Merchant',
            '<label  class="lblBudSumm">Order<br/> Qty</label>', '<label  class="lblBudSumm">Cut Qty</label>', '<label  class="lblBudSumm">Ship<br/> Qty</label>',
            '<label  class="lblBudSumm">Cut to<br/> Ship. %</label>', '<label  class="lblBudSumm">FOB</label>', '<label  class="lblBudSumm">Conv</label>',
            '<label  class="lblBudSumm">FOB<br/>(Inr)</label>', '<label  class="lblBudSumm">Cost<br/>(Inr)</label>', '<label  class="lblBudSumm">Net<br/>(Inr)</label>',
            '<label  class="lblBudSumm">Net <br/> (%)</label>', '<label  class="lblBudSumm">Sale<br/>(Lac)</label>', '<label  class="lblBudSumm">Cost<br/>(Lac)</label>',
            '<label  class="lblBudSumm">Net<br/>(Lac)</label>', '<label  class="lblBudSumm">LeftOver<br/>(Lac)</label>', '', '', '', '', '', '', '', ''],
        colModel: [
                        //{ name: 'Check_Box', index: 'Check_Box', editable: false, index: 'Check_Box', width: 60, align: 'center', resizable: false, edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }, formatter: checkboxBudSummary, sortable: false, search: false },
                        { name: 'N_CompCode', index: 'N_CompCode', align: 'left', width: 60, search: true },

                        { name: 'Final_Ship_Date', index: 'Final_Ship_Date', align: 'left', width: 65, search: false },
                        { name: 'BuyerName', index: 'BuyerName', align: 'left', width: _Width1, search: true },
                        { name: 'Brand', index: 'Brand', align: 'left', width: _Width1, search: true },
                        { name: 'StyleNoF', index: 'StyleNoF', jsonmap: "StyleNo",align: 'left'
                                    , sorttype: 'text', searchoptions: { sopt: ['cn'] }
                                    , width: _Width1, search: true, formatter: StyleLink },
                        { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 60  },
                        { name: 'DESCRIPTION', index: 'DESCRIPTION', align: 'left', width: _Width1, search: true },
                        { name: 'merchant', index: 'merchant', align: 'left', width: _Width2, search: true },
                        { name: 'Quantity', index: 'Quantity', align: 'right', width: _Width3, search: false, formatter: OrderQtyLink },
                        { name: 'CutQty', index: 'CutQty1', align: 'right', width: 45, search: false, formatter: CutQtyLink },
                        { name: 'Shipped_Quantity', index: 'Shipped_Quantity', align: 'right', width: _Width3, search: false, formatter: ShipQtyLink },
                        { name: 'CutPer', index: 'CutPer', align: 'right', width: _Width3, search: false },
                        { name: 'Avg_Rate_Nu', index: 'Avg_Rate_Nu', align: 'right', width: 45, search: false },
                        { name: 'ECurr_Conv', index: 'ECurr_Conv', align: 'right', width: 45, search: false, hidden: _HideSpecialRights },
                        { name: 'BudCost', index: 'BudCost', align: 'right', width: 45, search: false, hidden: _HideSpecialRights },
                        { name: 'TActual', index: 'TActual', align: 'right', width: 45, search: false, hidden: _HideSpecialRights },
                        { name: 'Net', index: 'Net', align: 'right', width: 45, sorttype: 'number', search: false, hidden: _HideSpecialRights },
                        { name: 'NetPer', index: 'NetPer', align: 'right', width: 40, sorttype: 'number', search: false, hidden: _HideSpecialRights },
                        { name: 'BudAmt', index: 'BudAmt', align: 'right', width: 40, sorttype: 'number', search: false, hidden: _HideSpecialRights },
                        { name: 'ActAmt', index: 'ActAmt', align: 'right', width: 40, sorttype: 'number', search: false, hidden: _HideSpecialRights },
                        { name: 'NetAmt', index: 'NetAmt', align: 'right', width: 40, sorttype: 'number', search: false, hidden: _HideSpecialRights },
                        { name: 'LeftOverAmt', index: 'LeftOverAmt', align: 'right', width: 50, search: false, hidden: _HideSpecialRights },
                        //HiddenField
                        { name: 'ID', index: 'ID', align: 'left', hidden: true },
                        { name: 'StyleImage', index: 'StyleImage', align: 'left', width: 1, hidden: true },
                        { name: 'Currency_type', index: 'Currency_type', align: 'left', width: 1, hidden: true },
                        { name: 'KeyValue', index: 'KeyValue', align: 'left', hidden: true, },
                      
                        { name: 'Premises', index: 'Premises', align: 'left', width: 60, search: true, hidden: true },
                        { name: 'StyleNo', index: 'StyleNo', align: 'left', width: _Width1, search: true, hidden: true },
                        { name: 'Quantity1', index: 'Quantity1', align: 'left', hidden: true },
                        { name: 'Shipped_Quantity1', index: 'Shipped_Quantity1', align: 'left', hidden: true },
        ],
        pager: '#JqGriPagging',
        height: 350,
        rowNum: 3000,
        width: null,
        shrinkToFit: false,
        multiselect: true,
        //rowNum: 20,
        //rowList: [50, 100, 200, 200, 500, 600, 800, 1000, 5000, 10000, ],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        footerrow: true,
        ignoreCase: true,
        multiSearch: false,
        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
        },
        loadComplete: function () {
            var $self = $(this),
            sumo = $self.jqGrid("getCol", "Quantity1", false, "sum");
            sumc = $self.jqGrid("getCol", "CutQty", false, "sum");
            sums = $self.jqGrid("getCol", "Shipped_Quantity1", false, "sum");
            sumba = $self.jqGrid("getCol", "BudAmt", false, "sum");
            sumaa = $self.jqGrid("getCol", "ActAmt", false, "sum");
            sumsna = $self.jqGrid("getCol", "NetAmt", false, "sum");
            suml = $self.jqGrid("getCol", "LeftOverAmt", false, "sum");
            
            $self.jqGrid("footerData", "set", {
                Quantity: "<label  class='lblFooterBug'>" + sumo + "</label>", CutQty: "<label  class='lblFooterBug'>" + sumc + "</label>", Shipped_Quantity: "<label  class='lblFooterBug'>" + sums + "</label>",
                BudAmt: "<label  class='lblFooterBug'>" + sumba.toFixed(1) + "</label>", ActAmt: "<label  class='lblFooterBug'>" + sumaa.toFixed(2) + "</label>",
                NetAmt: "<label  class='lblFooterBug'>" + sumsna.toFixed(1) + "</label>", LeftOverAmt: "<label  class='lblFooterBug'>" + suml.toFixed(1) + "</label>"
            });

            var idDetails = jQuery("#JqGridBudSummery").getDataIDs().length;

            if (idDetails == 1)
                jQuery("#JqGridBudSummery").jqGrid('setSelection', 1, true);


            if (callSearch == 1) {

                var idDetails = jQuery("#JqGridBudSummery").getDataIDs();
                if (idDetails.length > 0) {

                    $("#DvConfirm").dialog({
                        title: "",
                        width: 220,
                        height: 150,
                        resizable: false,
                        modal: true,
                        autoOpen: true,
                        buttons: {
                            "Yes": function () {

                                BindGrdBudSummery();
                                var Reccount = 0;
                                for (var i = 0; i < allRowsInGrid.length; i++) {
                                    Reccount += 1;
                                    jQuery("#JqGridBudSummery").jqGrid('addRowData', Reccount, allRowsInGrid[i]);
                                }

                                $(this).dialog("close");

                            },
                            "No": function () {

                                BindGrdBudSummery(0);

                                $(this).dialog("close");
                            }
                        }, position: ['center', 'center']

                    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

                }
                else {
                    BindGrdBudSummery(0);
                }

            }


        },
        gridComplete: function () {
            //  $("#JqGridBudSummery_cb").css("width", "40px");
            //  $("#JqGridBudSummery tbody tr").children().first("td").css("width", "40px");
        }


    });

    $("#JqGridBudSummery").jqGrid('filterToolbar', { autosearch: true,defaultSearch: "cn", reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, });
}

function OrderQtyLink(cellvalue, options, rowObject) {
    var UserID = $("#HUserID").text();
    if (UserID == 509 || UserID == 1019 || UserID == 1356) {
        var keyNO = rowObject.Key_Number;
        return '<a href="javascript:void(0)" onclick=OpenLink("' + keyNO + '",1);><u>' + cellvalue + '</u></a>'
    }
    else {
        return cellvalue;
    }
}

function StyleLink(cellvalue, options, rowObject) {
    var keyNO = rowObject.Key_Number;
    return '<a href="javascript:void(0)" onclick=OpenLink("' + keyNO + '",3);><u>' + rowObject.StyleNo + '</u></a>';
}

function CutQtyLink(cellvalue, options, rowObject) {
    var UserID = $("#HUserID").text();
    if (UserID == 509 || UserID == 1019 || UserID == 1356) {
        var keyNO = rowObject.Key_Number;
        return '<a href="javascript:void(0)" onclick=OpenLink("' + keyNO + '",4);><u>' + cellvalue + '</u></a>'
    }
    else {
        return cellvalue;
    }
}
function ShipQtyLink(cellvalue, options, rowObject) {
    var UserID = $("#HUserID").text();
    if (UserID == 509 || UserID == 1019 || UserID == 1356) {
        var keyNO = rowObject.Key_Number;
        return '<a href="javascript:void(0)" onclick=OpenLink("' + keyNO + '",2);><u>' + cellvalue + '</u></a>'
    }
    else {
        return cellvalue;
    }
}

function OpenLink(keyNo, type) {
    if (type == 1)
        window.open('/TandAapproval/Popup/CompleteDetailPopup.aspx?Key=' + keyNo + '&Mode=1', 'mywindow', 'width=1100,height=700,scrollbars=1')
    else if (type == 2)
        window.open('/TandAapproval/PopUp/OtherDetail.aspx?Key_Number=' + keyNo + '&Department=DISCOUNT', 'mywindow', 'width=900,height=400,scrollbars=1')
    else if (type == 3) {
        var url="/BuyerOrder/StyleDetail?Key_number="+ keyNo;
        //var url = "/Production/Report/LinePlan/LinePlan_SketchPopup.aspx?width=0&styleNo=&CurrentQty=0&CompCode=0&FDate=0&TDate=&Key_number=" + keyNo;
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
   else if (type == 4) {
        var url="/Reports/ProductionViewer.aspx?ReportType=22&PopupEnable=1&DirectkeyNo="+ keyNo;
        //var url = "/Production/Report/LinePlan/LinePlan_SketchPopup.aspx?width=0&styleNo=&CurrentQty=0&CompCode=0&FDate=0&TDate=&Key_number=" + keyNo;
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    // /TandAapproval/PopUp/OtherDetail.aspx?Key_Number=17-1528&Department=DISCOUNT
}

function GetKeyNumber() {

    var BuyerID = "";
    var JCompcode = "";
    $("#HKeyNumber").text('');
    var JShippedStatus = $('#Dll_Status').find("option:selected").val();
    var JRadioBtn_Buyer = $('input[name=RadioBtn_Buyer]:checked').val();
    var Jtxt_DateFrom = $("#txtDateFrom").val();
    var Jtxt_DateTo = $("#txtDateTo").val();
    var JRadioBtn_Dates = $('input[name=RadioBtn_Dates]:checked').val();
    var JBrandID = 0;
    if ($("#DLL_Brand :selected").length > 0)
        JBrandID = $('#DLL_Brand').find("option:selected").text();
    else
        JBrandID = "0";
    var JStyleID = 0;
    if ($("#Dll_Style :selected").length > 0)
        JStyleID = $('#Dll_Style').find("option:selected").text();
    else
        JStyleID = "0";

    var JKeyNumber = 0;
    if (Keyenter == 0) {
        if ($("#Dll_KeyNumber :selected").length > 0)
            JKeyNumber = $('#Dll_KeyNumber').find("option:selected").val();
        else
            JKeyNumber = "0";
    }
    else {
        JKeyNumber = $('#txtkeynumber').val();
    }


    var JFabricID = 0;
    if ($("#DDLFabric :selected").length > 0)
        JFabricID = $('#DDLFabric').find("option:selected").text();
    else
        JFabricID = "0";

    $('.cBuyer:checked').each(function () {
        BuyerID += $(this).val() + ',';
    });
    $('input[name=Premisess]:checked').each(function () {
        JCompcode += $(this).val() + ',';
    });

    $.ajax(
  {
      type: "GET",
      url: URL + "/GetKeyNumber",
      contentType: "application/json; charset=utf-8",
      data: {
          ShippedStatus: JSON.stringify(JShippedStatus), RadioBtn_Buyer: JSON.stringify(JRadioBtn_Buyer), Compcode: JSON.stringify(JCompcode),
          txt_DateFrom: JSON.stringify(Jtxt_DateFrom), txt_DateTo: JSON.stringify(Jtxt_DateTo), RadioBtn_Dates: JSON.stringify(JRadioBtn_Dates), BuyerID: JSON.stringify(BuyerID)
          , BrandID: JSON.stringify(JBrandID), StyleID: JSON.stringify(JStyleID), KeyNumber: JSON.stringify(JKeyNumber.trim()), FabricID: JSON.stringify(JFabricID)
      },
      dataType: "json",
      async: false,
      success: function (r) {
          $("#HKeyNumber").text(r.d);
          BindGrdBudSummery(0);
          BindFabric();

      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  });
}
//function SearchPopupStyle() {
//    $("#DivStyle").dialog({
//        // title: "Search Requisition Number",
//        width: 950,
//        height: 500,
//        resizable: false,
//        modal: true,
//        autoOpen: false,
//        position: ['center', 'center'],
//        //   show: 'blind',
//        //  hide: 'blind',
//    });
//    $('#DivStyle').dialog('open');
//    $('#DivStyle').parent().appendTo($("form:first"))
//    return false;

//};
//function BindGridStyleWise(StyleID, CStyle, Fabric) {

//    $('#JqGridStyleWise').jqGrid('GridUnload')
//    $("#JqGridStyleWise").jqGrid({
//        url: URL + "/GridStyle",
//        mtype: 'POST',
//        datatype: 'json',
//        serializeGridData: function (getData) {
//            return JSON.stringify(getData);
//        },
//        ajaxGridOptions: { contentType: "application/json" },
//        postData: { StyleID: StyleID.trim(), CustomStyle: CStyle.trim(), Fabric: Fabric.trim() },
//        colNames: ['Premises', 'Key N0', 'Style',
//            'Buyer/Marchent', 'Brand', 'Order Date', 'Order<br/> Qty', 'Shipped<br/> Qty', 'Shipped<br/> Date', 'Shipped <br/>Status', 'Fabric', ''],
//        colModel: [
//                       // { name: 'Check_Box', index: 'Check_Box', editable: false, index: 'Check_Box', width: 60, align: 'center', resizable: false, edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }, formatter: checkboxFormatterStyle, sortable: false, search: false },
//                        { name: 'Premises', index: 'Premises', align: 'left', width: 60, search: false },
//                        { name: 'Key_NUmber', index: 'Key_NUmber', align: 'left', width: 70, search: false },
//                        { name: 'StyleNO', index: 'StyleNO', align: 'left', width: 80, search: false },
//                        { name: 'BuyerName', index: 'BuyerName', align: 'left', width: 120, search: false },
//                        { name: 'BrandName', index: 'BrandName', align: 'left', width: 60, search: false },
//                        { name: 'ORDER_DATE', index: 'ORDER_DATE', align: 'left', width: 80, search: false },
//                        { name: 'OrderQty', index: 'OrderQty', align: 'right', width: 50, search: false },
//                        { name: 'ShippedQty', index: 'ShippedQty', align: 'right', width: 50, search: false },
//                        { name: 'Final_Ship_Date', index: 'Final_Ship_Date', align: 'right', width: 80, search: false },
//                        { name: 'ShippedStatus', index: 'ShippedStatus', align: 'left', width: 60, search: false },
//                        { name: 'Item', index: 'Item', align: 'left', width: 200, search: false, formatter: ChallFrr },
//                        { name: 'is_Checked', index: 'is_Checked', align: 'left', hidden: true },
//        ],
//        pager: '#JqGridStyleWisePagging',
//        height: 300,
//        width: 900,
//        rowNum: 20,
//        rowList: [30, 60, 90, 100, 130, 160, 190, 200],
//        sortorder: 'desc',
//        cellsubmit: 'clientArray',
//        editurl: 'clientArray',
//        edittext: 'Edit',
//        sortorder: 'desc',
//        emptyrecords: 'Record Not Found',
//        viewrecords: true,
//        gridview: true,
//        multiselect: true,
//        jsonReader: {
//            page: function (obj) { return 1; },
//            total: function (obj) { return 1; },
//            records: function (obj) { return obj.d.length; },
//            root: function (obj) { return obj.d; },
//            repeatitems: false,
//        },
//        loadComplete: function (data) {
//            if (CStyle == '') {
//                if (data != null) {
//                    if ($("#JqGridStyleWise").getDataIDs().length > 1)
//                        SearchPopupStyle();
//                    else {
//                        var KeyNo = $('#JqGridStyleWise').jqGrid("getCell", 1, 'Key_NUmber');
//                        $("#HKeyNumber").text(KeyNo);
//                        BindGrdBudSummery();
//                    }
//                }
//            }
//        },



//    });
//    $("#JqGridStyleWise").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, });
//}
function ChallFrr(cellvalue, options, rowObject) {

    return '<a href="javascript:void(0);" id="lnkChallan' + options.rowId + '" onClick="OpenFabric(\'' + rowObject.Key_NUmber + '\')"> <u> ' + rowObject.Item + ' </u> </a>';
}
//function OpenFabric(KeyNo) {
//    var page = "";


//    page = "/TandAapproval/FabricPop.aspx?Key=" + KeyNo + "&Key1=F";


//    $('<div></div>')
//                       .html('<iframe style="border: 0px; " src="' + page + '" width="750px" height="550px"></iframe>')
//                       .dialog({
//                           autoOpen: true,
//                           modal: true,
//                           show: 'blind',
//                           hide: 'blind',
//                           height:600,
//                           width: 800,
//                           title: ""
//                       });


//}
function RadioButtonChangeDate() {

    $("#RadiosExfactory").click(function () {
        var PrmisesID = "";
        $('input[name=Premisess]:checked').each(function () {
            PrmisesID += $(this).val() + ',';
        });
        BindBuyer(PrmisesID);
        GetKeyNumber();
        BindFabric();
    });
    $("#RadiosDelDate").click(function () {
        var PrmisesID = "";
        $('input[name=Premisess]:checked').each(function () {
            PrmisesID += $(this).val() + ',';
        });
        BindBuyer(PrmisesID);
        GetKeyNumber();
        BindFabric();
    });
    $("#RadiosPcd").click(function () {
        var PrmisesID = "";
        $('input[name=Premisess]:checked').each(function () {
            PrmisesID += $(this).val() + ',';
        });
        BindBuyer(PrmisesID);
        GetKeyNumber();
        BindFabric();
    });

}
function RadioButtonChangBuyerAndMerchant() {

    $("#RadiosBuyer").click(function () {
        var PrmisesID = "";
        $('input[name=Premisess]:checked').each(function () {
            PrmisesID += $(this).val() + ',';
        });
        BindBuyer(PrmisesID);
        //  Bind_Brand(0);
    });
    $("#RadiosMerchant").click(function () {
        var PrmisesID = "";
        $('input[name=Premisess]:checked').each(function () {
            PrmisesID += $(this).val() + ',';
        });
        BindBuyer(PrmisesID);
        // Bind_Brand(0)
    });
}
function FindStylewiseKeyNumber() {

    var AllKeyNO = "";
    var selRowIds = jQuery('#JqGridStyleWise').jqGrid('getGridParam', 'selarrrow');
    for (var i = 0; i < selRowIds.length; i++) {
        var Key_NUmber = $('#JqGridStyleWise').jqGrid("getCell", selRowIds[i], 'Key_NUmber');
        AllKeyNO += Key_NUmber + ',';
    }
    $("#HKeyNumber").text(AllKeyNO);

}
function GetPreSetting() {
    $.ajax(
    {
        type: "GET",
        url: URL + "/Get_PreSetting",
        contentType: "application/json; charset=utf-8",
        data: { UserID: $("#HUserID").text() },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {


            });


        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function GetAllKeyBudSummaryGrid() {
    var AllKeyNO = "";
    var selRowIds = jQuery('#JqGridBudSummery').jqGrid('getGridParam', 'selarrrow');

    for (var i = 0; i < selRowIds.length; i++) {
        var Key_NUmber = $('#JqGridBudSummery').jqGrid("getCell", selRowIds[i], 'Key_Number');
        AllKeyNO += Key_NUmber + ',';
    }
    AllKeyNO = AllKeyNO.substring(0, AllKeyNO.length - 1);
    //  alert(AllKeyNO);
    $("#HGetKeynoBudSum").text(AllKeyNO);


    $.ajax(
      {
          type: "GET",
          url: URL + "/SessionCreator",
          contentType: "application/json; charset=utf-8",
          data: { KeyNumber: JSON.stringify(AllKeyNO) },
          dataType: "json",
          async: false,
          success: function (response) {
          },
          failure: function (errMsg) {
              $('#errorMessage').text(errMsg);
          }
      });


}
//// Menu Bar Link
function OrderLink(txtli) {
    var url = "";
    var AllKeyNO = $("#HGetKeynoBudSum").text();
    if (txtli.trim() == "COSTING SUMMARY") {
        url = "StyleCostPrint.aspx?HeadData=1&Key=" + AllKeyNO + "&KeyVisibility=1";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "DOWNLOAD COSTING SUMMARY") {
        DOWNLOADCOSTINGSUMMARY(AllKeyNO)
    }

    if (txtli.trim() == "DETAIL (ACC.SUMMARY)") {
        url = "ShippedDetailsConsolidated.aspx?left=1&Key_Number=" + AllKeyNO + "";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "COMPLETE DETAIL") {
        url = "ShippedDetails.aspx?left=0&Key_number=" + AllKeyNO + "";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "COMPLETE DETAIL (VIEW)") {
        url = "Popup/ShippedDetailsNew.aspx?left=0&Key_number=" + AllKeyNO + "";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "VIEW SKETCH") {
        url = "Popup/buyerwise-performance-popup.aspx?KeyNumbers=" + AllKeyNO + "&Check=ViewSketch";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "STYLE DETAIL") {
        //url = "Popup/buyerwise-performance-popup.aspx?KeyNumbers=" + AllKeyNO + "&Check=StyleDetail";
         url="/BuyerOrder/StyleDetail?Key_number="+ AllKeyNO;
       // url = "/Production/Report/LinePlan/LinePlan_SketchPopup.aspx?width=0&styleNo=&CurrentQty=0&CompCode=0&FDate=0&TDate=&Key_number=" + AllKeyNO;
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "BUDGETING DETAIL") {
        url = "../ExportOrder/Report/Budgeting/DefaultPopup.aspx?Report=1&Key_Number=" + AllKeyNO + "";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "BUDGETING SUMMARY") {
        url = "../ExportOrder/Report/Export_Order_Report/SummaryPopup.aspx?ReportType=0&KeyNO=" + AllKeyNO + "";
        //url = "../ExportOrder/Report/Budgeting/DefaultPopup.aspx?Report=1&Key_Number=" + AllKeyNO + "&ReportType=1";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "OCR REPORT") {
        url = "../ShippedOrders/Report/KeyNo_Detail/Default.aspx?Key_number=" + AllKeyNO + "";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "STYLE SUMMARY") {
        url = "../ShippedOrders/Report/Style_Shipped/StyleShipped.aspx?Key_Number=" + AllKeyNO + "";
        window.open(url, 'STYLE_SUMMARY_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "BUDGETING COMPARISION") {
        url = "../ExportOrder/Report/Budgeting/BudgetComparison.aspx?KeyNumber=" + AllKeyNO + "";
        window.open(url, 'STYLE_SUMMARY_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }

}

function InvertoryLink(txtli) {
    var url = "";
    var AllKeyNO = $("#HGetKeynoBudSum").text();
    if (txtli.trim() == "LEFTOVER MARKING") {
        url = "FabricDetails.aspx?UserControlID=1&KeyNumber=" + AllKeyNO + "&PrintID=" + "" + "&ColorID=" + "" + "&MaterialID=" + "" + "&Type=3  ";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }

    if (txtli.trim() == "Accessory Details".toString().toUpperCase()) {
        url = "/TandAapproval/FabricPop.aspx?Key=" + AllKeyNO + "&Key1=A";
        window.open(url, 'popup_window', 'width=700,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }


    if (txtli.trim() == "OCR") {

        InventoryOcr(AllKeyNO);
    }
    if (txtli.trim() == "FABRIC DATA") {
        url = "../ShippedOrders/Report/Analysis_Material/Default.aspx?Key_number=" + AllKeyNO + "";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }



}

function StyleSummary() {

    GetAllKeyBudSummaryGrid();
    var AllKeyNO = $("#HGetKeynoBudSum").text();
    if (AllKeyNO.trim() == "") {
        alert('Please select at least one record.')
        return false;
    }

    var url = "";
    var AllKeyNO = $("#HGetKeynoBudSum").text();

    url = "ShippedOrders/Report/Style_Shipped/StyleShipped.aspx?Key_Number=" + AllKeyNO + "&Type=F";
    window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');

}

function InvertoryFabricLink(txtli) {

    GetAllKeyBudSummaryGrid();
    var AllKeyNO = $("#HGetKeynoBudSum").text();
    if (AllKeyNO.trim() == "") {
        alert('Please select at least one record.')
        return false;
    }

    var url = "";
    var AllKeyNO = $("#HGetKeynoBudSum").text();

    if (txtli.trim() == "PO") {
        url = "Popup/ShippedProductionSummary.aspx?KeyNumber=" + AllKeyNO + "&Type=F";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "GRN") {
        url = "../ShippedOrders/Report/Keynumber_wise_GRN_ISSUE/ProcessFabAccLaser.aspx?KeyNumber=" + AllKeyNO + "&MatType=F&Type=GRN";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "ISSUE") {
        url = "../ShippedOrders/Report/Keynumber_wise_GRN_ISSUE/ProcessFabAccLaser.aspx?KeyNumber=" + AllKeyNO + "&MatType=F&Type=ISSUE";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "GRN + Return") {
        url = "../ShippedOrders/Report/Keynumber_wise_GRN_ISSUE/ProcessFabAccLaser.aspx?KeyNumber=" + AllKeyNO + "&MatType=F&Type=";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
}


function InvertoryAccessoryLink(txtli) {

    var url = "";
    var AllKeyNO = $("#HGetKeynoBudSum").text();

    if (txtli.trim() == "PO") {
        url = "Popup/ShippedProductionSummary.aspx?KeyNumber=" + AllKeyNO + "&Type=A";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "GRN") {
        url = "../ShippedOrders/Report/Keynumber_wise_GRN_ISSUE/ProcessFabAccLaser.aspx?KeyNumber=" + AllKeyNO + "&MatType=A&Type=GRN";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "ISSUE") {
        url = "../ShippedOrders/Report/Keynumber_wise_GRN_ISSUE/ProcessFabAccLaser.aspx?KeyNumber=" + AllKeyNO + "&MatType=A&Type=ISSUE";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "GRN + Return") {
        url = "../ShippedOrders/Report/Keynumber_wise_GRN_ISSUE/ProcessFabAccLaser.aspx?KeyNumber=" + AllKeyNO + "&MatType=A&Type=";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }

}
function InventoryOcr(AllKeyNO) {
    var OCRKeys = "";
    $.ajax(
 {
     type: "GET",
     url: URL + "/GetOCRKeyNumber",
     contentType: "application/json; charset=utf-8",
     data: { KeyNumber: JSON.stringify(AllKeyNO), },
     dataType: "json",
     async: false,
     success: function (e) {
         OCRKeys = e.d
         if (OCRKeys == "0") {
             url = "OCR_ENTRY.aspx?key=" + AllKeyNO + "";
             window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
         } else {
             url = "OCRPOP_UP.aspx?left=0";
             window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
         }

     },
     failure: function (errMsg) {
         $('#errorMessage').text(errMsg);
     }
 });

}

function InvertoryfabricStatusLink(txtli) {

    GetAllKeyBudSummaryGrid();
    var AllKeyNO = $("#HGetKeynoBudSum").text();
    if (AllKeyNO.trim() == "") {
        alert('Please select at least one record.')
        return false;
    }

    var url = "";
    var AllKeyNO = $("#HGetKeynoBudSum").text();

    if (txtli.trim() == "AFTER FIT") {
        url = "../ShippedOrders/Report/Fab_Sum_Before_Fit/FabricDet.aspx?Key_Number=" + AllKeyNO.split(",")[0];
        //  url = "../ShippedOrders/Report/Fab_Sum_Before_Fit/FabricDet.aspx?Key_Number=" + AllKeyNO;
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "AFTER PP") {
        url = "../ShippedOrders/Report/Fab_Sum_After_PP/FabricDet.aspx?Key_Number=" + AllKeyNO;
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "FABRIC AVG DETAIL") {
        url = "../ShippedOrders/Report/Fab_Sum_Before_Cut/FabricComplete.aspx?Key_Number=" + AllKeyNO;
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
}

function InvertoryfabricStatusAfterCutting(txtli) {
    alert(txtli);
    var url = "";
    var AllKeyNO = $("#HGetKeynoBudSum").text();

    if (txtli.trim() == "EXCEL VIEW") {
        url = "../ShippedOrders/Report/Fab_Sum_Before_Cut/Final_Fabric/Default.aspx?Key_Number=" + AllKeyNO;
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "EXPORT EXCEL") {
        url = "../ShippedOrders/Report/Fab_FinalExcel/Default.aspx?Key_Number=" + AllKeyNO + "&DataType=2";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "TABLE VIEW") {
        url = "../ShippedOrders/Report/Fab_Sum_Before_Cut/FabricDet.aspx?Key_Number=" + AllKeyNO;
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
}
function InvertoryfabricStatusAfterShipped(txtli) {

    var url = "";
    var AllKeyNO = $("#HGetKeynoBudSum").text();
    if (txtli.trim() == "EXCEL VIEW") {
        url = "../ShippedOrders/Report/Fab_Sum_After_Shipped/Final_Fabric/Default.aspx?Key_number=" + AllKeyNO;
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "FINAL EXCEL") {
        url = "../ShippedOrders/Report/Fab_FinalExcel/Default.aspx?Key_Number=" + AllKeyNO;
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "TABLE VIEW") {
        url = "../ShippedOrders/Report/Fab_Sum_After_Shipped/Fab_SumAfterCutting.aspx?Key_number=" + AllKeyNO;
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
}
function ProductionLink(txtli) {
    var url = "";
    var AllKeyNO = $("#HGetKeynoBudSum").text();

    if (txtli.trim() == "MERCHANT STATUS") {
        url = "Popup/MerchantPopup.aspx?KeyNumber=" + AllKeyNO + "&ControlType=0";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "PRODUCTION DPR") {
        url = "../ShippedOrders/Report/Keynumber_wise_GRN_ISSUE/ProcessFabAccLaser.aspx?KeyNumber=" + AllKeyNO + "&MatType=F&Type=GRN";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }

    if (txtli.trim() == "TNA ACTIVITIES") {
        url = "TnAStatusPopup.aspx?key_Number=" + AllKeyNO + "";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
}
function IELink(txtli) {

    var url = "";

    var AllStyleNO = "";
    var selRowIds = jQuery('#JqGridBudSummery').jqGrid('getGridParam', 'selarrrow');
    for (var i = 0; i < selRowIds.length; i++) {
        var Style = $('#JqGridBudSummery').jqGrid("getCell", selRowIds[i], 'StyleNo');
        AllStyleNO += Style + ',';
    }

    var AllKeyNO = $("#HGetKeynoBudSum").text();

    if (txtli.trim() == "LINE PLAN") {
        url = "../Production/Report/LinePlan/DefaultPopup.aspx?StyleNo=" + AllStyleNO + "";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "OB REPORT") {
        url = "../Production/Report/OperationBreakDownReport/DefaultPopup.aspx?Key_Number=" + AllKeyNO + "";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
}
function ANALYSISGRAPHSUBlink(txtli) {
    var url = "";
    var AllKeyNO = $("#HGetKeynoBudSum").text();

    if (txtli.trim() == "PREMISESWISE") {
        url = "../ShippedOrders/Graph/SalesGraph/DefaultPopup.aspx?Mode=Premises";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "BUYERWISE") {
        url = "../ShippedOrders/Graph/SalesGraph/DefaultPopup.aspx?Mode=Buyer";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "PD MERCHANTWISE") {
        url = "../ShippedOrders/Graph/SalesGraph/DefaultPopup.aspx?Mode=PD";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }

}
function ANALYSISGRAPHSlink(txtli) {
    var url = "";
    var AllKeyNO = $("#HGetKeynoBudSum").text();

    if (txtli.trim() == "SHIPMENT COMPARISON") {
        url = "../ShippedOrders/Graph/SalesGraph/DefaultPopup.aspx?Mode=Premises";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "BUYERWISE") {
        url = "../ShippedOrders/Graph/SalesGraph/DefaultPopup.aspx?Mode=Buyer";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "PD MERCHANTWISE") {
        url = "../ShippedOrders/Graph/SalesGraph/DefaultPopup.aspx?Mode=PD";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }

}

function DOWNLOADCOSTINGSUMMARY(AllKeyNO) {

    $.ajax(
  {
      type: "GET",
      url: URL + "/DOWNLOADCOSTINGSUMMARY",
      contentType: "application/json; charset=utf-8",
      data: { KeyNumber: JSON.stringify(AllKeyNO), },
      dataType: "json",
      async: false,
      success: function (r) {
          //    alert(r.d)
          window.open('data:application/vnd.ms-excel,' + escape(r.d));
          //var All = JSON.stringify(data)
          //  ExportExcelTOHTMLString(r.d);

      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  });

}
function PopoGridBudSummary() {

    var KeyNumber = $("#HKeyNumber").text();
    var AllGroups = $('#textbxGrupBy').val();

    $('#JqGridBudSummaryPopup').jqGrid('GridUnload')
    $("#JqGridBudSummaryPopup").jqGrid({
        url: URL + "/GrdBudSummaryPopup",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        loadonce: true,
        ajaxGridOptions: { contentType: "application/json" },
        postData: { KeyNumber: KeyNumber, GroupBy: AllGroups },
        colNames: ['Premises', 'Buyer Name', 'Brand', 'Style', 'Merchant', '<label  class="lblHead">Order<br/> Qty</label>', '<label  class="lblHead">Cut Qty</label>', '<label  class="lblHead">Ship<br/> Qty</label>'
            , '<label  class="lblHead">Cut to<br/> Ship. %</label>', '<label  class="lblHead">Cut to<br/>Sale<br/>(Lac)</label>', '<label  class="lblHead">Cut to<br/>Cost<br/>(Lac)</label>', 'Net<br/>(Lac)',
            '<label  class="lblHead">Cut to<br/>LeftOver<br/>(Lac)</label>', ],
        colModel: [

                        { name: 'Premises', index: 'Premises', align: 'left', width: 60, search: false },
                        { name: 'BuyerName', index: 'BuyerName', align: 'left', width: 80, search: false },
                        { name: 'Brand', index: 'Brand', align: 'left', width: 120, search: false },
                        { name: 'StyleNo', index: 'StyleNo', align: 'left', width: 60, search: false },
                        { name: 'Merchant', index: 'Merchant', align: 'left', width: 120, search: false },
                        { name: 'Order Qty', index: 'Order Qty', align: 'right', width: 50, search: false },
                        { name: 'Cut Qty', index: 'Cut Qty', align: 'right', width: 50, search: false },
                        { name: 'Ship Qty', index: 'Ship Qty', align: 'right', width: 50, search: false },
                        { name: 'Cut to Ship. %', index: 'Cut to Ship. %', align: 'right', width: 50, search: false },
                        { name: 'SaleLac', index: 'SaleLac', align: 'right', width: 50, search: false },
                        { name: 'CostLac', index: 'CostLac', align: 'right', width: 50, search: false },
                        { name: 'NetLac', index: 'NetLac', align: 'right', width: 50, search: false },
                        { name: 'LeftOver   (Lac)', index: 'LeftOver   (Lac)', align: 'right', width: 50, search: false },
        ],
        pager: '#JqGridBudSummaryPagging',
        height: 350,
        width: 1000,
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
        footerrow: true,
        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
        },
        loadComplete: function () {
            var $self = $(this),
                sums = $self.jqGrid("getCol", "SaleLac", false, "sum");
            sumc = $self.jqGrid("getCol", "CostLac", false, "sum");
            sumn = $self.jqGrid("getCol", "NetLac", false, "sum");
            $self.jqGrid("footerData", "set", { "Cut to Ship. %": "Total:", SaleLac: Math.ceil(sums), CostLac: Math.ceil(sumc), NetLac: sumn.toFixed(1) });

        },

    });
}
function PopBudSummary() {
    $("#PopBudsummary").dialog({
        // title: "Search Requisition Number",
        width: 1050,
        height: 550,
        resizable: false,
        modal: true,
        autoOpen: false,
        position: ['center', 'center'],
        //buttons: {
        //    "Cancel": function () {
        //        $(this).dialog("option", "hide", { effect: "explode", duration: 1500 }).dialog("close");
        //        //$("#dialog").dialog("close");

        //    }
        //}
        //   show: 'blind',

        //  hide: 'blind',
    });
    $('#PopBudsummary').dialog('open');
    $('#PopBudsummary').parent().appendTo($("form:first"))
    return false;


};
function GetValueGroupBy() {

    $('.chkbx').click(function () {
        var AllGroups = "";
        $('.chkbx:checked').each(function () {
            AllGroups += $(this).val() + ',';
        });
        AllGroups = AllGroups.substring(0, AllGroups.length - 1);
        $('#textbxGrupBy').val(AllGroups);
    });

}
function BindGetStyelWiseKeyNumber() {

    var FilterKeyandStyle = $('input[name=FilterKeyandStyle]:checked').val();
    if (FilterKeyandStyle == "0") {
        $("#HKeyNumber").text($("#HMulKeyNos").val().trim());
        BindGrdBudSummery(0);
        return;
    }

    var Styleno = $("#HMulKeyNos").val().trim();
    $.ajax(
    {
        type: "GET",
        url: URL + "/GetKeysFromStyle",
        contentType: "application/json; charset=utf-8",
        data: { Style: JSON.stringify(Styleno), },
        dataType: "json",
        async: false,
        success: function (r) {

            $("#HKeyNumber").text(r.d);
            BindGrdBudSummery(0);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function CheckSession() {

    return $.ajax(
  {
      type: "GET",
      url: URL + "/CountSession",
      contentType: "application/json; charset=utf-8",
      data: {},
      dataType: "json",
      async: false,
      success: function (response) {

          if (response.d == 0) {
              alert("Session Expired.Please Re-Login ...");
          }
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  }).responseText;
}

//Expirt Jqgrid To Excel
function fnExcelReportmainGrid() {
    var str = "dfgdf";
    var tab_text = "<table border='2px'><tr bgcolor='#87AFC6'> <td>Premiss</td><td>Ship. Date</td><td>Buyer Name</td><td>Brand</td><td>Style</td><td>Key#</td><td>Desc.</td><td>Merchant</td><td>Order Qty</td><td>Cut Qty</td><td>Ship Qty</td><td>Cut to  Ship. %</td><td>FOB</td><td>Conv</td><td>FOB (Inr)</td><td>Cost (Inr)</td><td>Net (Inr)</td><td>Net (%)</td><td>Sale (Lac)</td><td>Cost (Lac)</td><td>Net (Lac)</td><td>LeftOver (Lac)</td></tr>";
    var textRange; var j = 0;
    tab = document.getElementById('JqGridBudSummery'); // id of table

    for (j = 1; j < tab.rows.length ; j++) {
        // tab_text = tab_text + "<tr>" + tab.rows[j].innerHTML + "</tr>";
        tab_text = tab_text + "<tr>";

        for (var k = 1; k < tab.rows[j].cells.length - 6; k++) {

            if (k <= 7)
                tab_text += '<td style="text-align:left;">' + tab.rows[j].cells[k].innerHTML + '</td>';
            else
                tab_text += '<td style="text-align:right;">' + tab.rows[j].cells[k].innerHTML + '</td>';

        }
        tab_text = tab_text + "</tr>";

    }

    tab_text = tab_text + "</table>";
    tab_text = tab_text.replace(/<A[^>]*>|<\/A>/g, "");//remove if u want links in your table
    tab_text = tab_text.replace(/<img[^>]*>/gi, ""); // remove if u want images in your table
    tab_text = tab_text.replace(/<input[^>]*>|<\/input>/gi, ""); // reomves input params

    var ua = window.navigator.userAgent;
    var msie = ua.indexOf("MSIE ");


    if (msie > 0 || !!navigator.userAgent.match(/Trident.*rv\:11\./))      // If Internet Explorer
    {
        txtArea1.document.open("txt/html", "replace");
        txtArea1.document.write(tab_text);
        txtArea1.document.close();
        txtArea1.focus();
        sa = txtArea1.document.execCommand("SaveAs", true, "Say Thanks to Sumit.xls");
    }
    else                 //other browser not tested on IE 11
        sa = window.open('data:application/vnd.ms-excel,' + encodeURIComponent(tab_text));

    return (sa);
}

function fnExcelReportShippment() {

    var tab_text = "<table border='2px'><tr bgcolor='#87AFC6'><td>Premiss</td><td>Buyer Name</td><td>Brand</td><td>Style</td><td>Merchant</td><td>Order Qty</td><td>Cut Qty</td><td>Ship Qty</td><td>Cut to  Ship. %</td><td>Cut toSale(Lac)</td><td>Cut to Cost(Lac)</td><td>Net (Lac)</td><td>Cut to LeftOver(Lac)</td></tr>";

    var textRange; var j = 0;
    tab = document.getElementById('JqGridBudSummaryPopup'); // id of table


    for (j = 0 ; j < tab.rows.length ; j++) {
        tab_text = tab_text + "<tr>" + tab.rows[j].innerHTML + "</tr>";
        //tab_text=tab_text+"</tr>";
    }
    tab_text = tab_text + "</table>";
    tab_text = tab_text.replace(/<A[^>]*>|<\/A>/g, "");//remove if u want links in your table
    tab_text = tab_text.replace(/<img[^>]*>/gi, ""); // remove if u want images in your table
    tab_text = tab_text.replace(/<input[^>]*>|<\/input>/gi, ""); // reomves input params

    var ua = window.navigator.userAgent;
    var msie = ua.indexOf("MSIE ");

    if (msie > 0 || !!navigator.userAgent.match(/Trident.*rv\:11\./))      // If Internet Explorer
    {
        txtArea1.document.open("txt/html", "replace");
        txtArea1.document.write(tab_text);
        txtArea1.document.close();
        txtArea1.focus();
        sa = txtArea1.document.execCommand("SaveAs", true, "Say Thanks to Sumit.xls");
    }
    else                 //other browser not tested on IE 11
        sa = window.open('data:application/vnd.ms-excel,' + encodeURIComponent(tab_text));
    return (sa);
}
var createExcelFromGrid = function (gridID, filename) {
    var StrExcel = "<html><head>"
        + "<style script=&quot;css/text&quot;>"
        + "table.tableList_1 th {border:1px solid black; text-align:center; "
        + "vertical-align: middle; padding:5px;}"
        + "table.tableList_1 td {border:1px solid black; text-align: left; vertical-align: top; padding:5px;}"
        + "</style>"
        + "</head>"
        + "<body style=&quot;page:land;&quot;>";


    StrExcel = "<table><tr>";

    var grid = $('#' + gridID);
    var rowIDList = grid.getDataIDs();
    var row = grid.getRowData(rowIDList[0]);
    var colNames = [];
    var i = 0;
    for (var cName in row) {
        if (i != 0) {
            colNames[i] = cName; // Capture Column Names
            StrExcel += "<th>  " + cName + "</th>";
        }

        i++;
    }
    StrExcel += "</tr>";

    var html = "";
    for (var j = 0; j < rowIDList.length; j++) {
        row = grid.getRowData(rowIDList[j]); // Get Each Row
        StrExcel += "<tr>";
        for (var i = 1 ; i < colNames.length ; i++) {
            html += row[colNames[i]] + ';'; // Create a CSV delimited with ;
            StrExcel += "<td>  " + row[colNames[i]] + "</td>";
        }
        StrExcel += "</tr>";
        html += '\n';
    }
    html += '\n';

    StrExcel = StrExcel + "</table></body></html>";
    var a = document.createElement('a');
    a.id = 'ExcelDL';
    a.href = 'data:application/vnd.ms-excel,' + StrExcel;
    a.download = filename ? filename + ".xls" : 'DataList.xls';
    document.body.appendChild(a);
    a.click(); // Downloads the excel document
    document.getElementById('ExcelDL').remove();
}
function ShpimnetSummary(gridID, filename) {

    var StrExcel = "<html><head>"
        + "<style script=&quot;css/text&quot;>"
        + "table.tableList_1 th {border:1px solid black; text-align:center; "
        + "vertical-align: middle; padding:5px;}"
        + "table.tableList_1 td {border:1px solid black; text-align: left; vertical-align: top; padding:5px;}"
        + "</style>"
        + "</head>"
        + "<body style=&quot;page:land;&quot;>";


    StrExcel = "<table><tr>";

    var grid = $('#' + gridID);
    var rowIDList = grid.getDataIDs();
    var row = grid.getRowData(rowIDList[0]);
    var colNames = [];
    var i = 0;
    for (var cName in row) {
        if (i != 0) {
            colNames[i] = cName; // Capture Column Names
            StrExcel += "<th>  " + cName + "</th>";
        }

        i++;
    }
    StrExcel += "</tr>";

    var html = "";
    for (var j = 0; j < rowIDList.length; j++) {
        row = grid.getRowData(rowIDList[j]); // Get Each Row
        StrExcel += "<tr>";
        for (var i = 1 ; i < colNames.length ; i++) {
            html += row[colNames[i]] + ';'; // Create a CSV delimited with ;
            StrExcel += "<td>  " + row[colNames[i]] + "</td>";
        }
        StrExcel += "</tr>";
        html += '\n';
    }
    html += '\n';

    StrExcel = StrExcel + "</table>";
    var a = document.createElement('a');
    a.id = 'ExcelDL';
    alert(StrExcel)
    var a = document.createElement('a');
    a.id = 'ExcelDL';
    a.href = 'data:application/vnd.ms-excel,' + StrExcel;
    a.download = filename ? filename + ".xls" : 'DataList.xls';
    document.body.appendChild(a);
    a.click(); // Downloads the excel document
    document.getElementById('ExcelDL').remove();

}
function ExportExcelTOHTMLString(HTMLString) {
    var filename = "Download summary"
    var a = document.createElement('a');
    a.id = 'ExcelDL';
    a.href = 'data:application/vnd.ms-excel,' + HTMLString;
    a.download = filename ? filename + ".xls" : 'DataList.xls';
    document.body.appendChild(a);
    a.click(); // Downloads the excel document
    document.getElementById('ExcelDL').remove();
}

function GlobalMasterSearchByStyle(StyleIds, Key_NUmbers) {
    Key_NUmbers = Key_NUmbers.slice(0, -1);
    $("#HKeyNumber").text(Key_NUmbers);

    var allRowsInGrid = $('#JqGridBudSummery').jqGrid('getGridParam', 'data');
    BindGrdBudSummery(0, allRowsInGrid);




}