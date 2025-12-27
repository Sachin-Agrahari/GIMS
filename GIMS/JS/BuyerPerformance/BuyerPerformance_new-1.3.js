var URL = "StylewiseData.aspx";
var Keyenter = 0;

$(document).ready(function () {

    $("#TxtglobalSearch").show();


    BindOrderMenu();
    //BindPONO();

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



    // GetKeyNumber();



    // Menu Bar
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

    $("#btnExecute").click(function () {
        GetKeyNumber('', '');
    })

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


        var txtKeynoAndStyle = $("#txtKeynoAndStyle").val();
        if (txtKeynoAndStyle == "") {
            alert("Please Enter Value")
            return false;
        }
        BindGetStyelWiseKeyNumber();


    })
    $("#MainExcel").click(function (e) {


        fnExcelReportmainGrid();
        // exportGrid();

        // window.open('data:application/vnd.ms-excel,' + encodeURIComponent($('#BudSummary').html()));
        // e.preventDefault();
        //  createExcelFromGrid("JqGridBudSummery", "Budgeting Report");
    })
    $('#Mainprint').click(function () {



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

function OnLoadCallOrderMethod(Buyer, GraphType, compcode, PDMerchant) {

    $("#ddlGraphType").val(GraphType).find("option:selected");

    if (Buyer != "") {
        var SelBuyer = [];
        SelBuyer.push(Buyer);
        //$("#ddlMasterBuyer", window.parent.document).val(SelBuyer);    
        window.parent.SelectOption("ddlMasterBuyer", SelBuyer);
    }

    if (PDMerchant != "") {
        var SelPDMerchant = [];
        SelPDMerchant.push(PDMerchant);
        window.parent.SelectOption("ddlMasterPDMerchant", SelPDMerchant);
    }

    if (compcode != "") {
        var SelCompCode = [];
        SelCompCode.push(compcode);
        window.parent.SelectOption("ddlMasterPremises", SelCompCode);
    }

    GetKeyNumber("", "");
}

$("#btnExecute", window.parent.document).click(function () {
    GetKeyNumber('', '');
});



function GlobalMasterSearchByStyle(AllStyle, AllKeyNO) {
    //  $("input[name=ActivityType][value=3]").prop('checked', true);
    ///  BindTNAGrid(3);
}

function BindOrderMenu() {
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindOrderMenu",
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

function BindGrdBudSummery(callSearch, FBuyer, FCompcode) {
    var KeyNumber = "";
    KeyNumber = $("#HKeyNumber").text();

    var _HideSpecialRights = true;
    //var UserID = $("#HUserID").text();

    //$("#Mainprint").hide();
    //$("#MainExcel").hide();

    var _Width1 = 150, _Width2 = 150, _Width3 = 70;

    _HideSpecialRights = false;
    //if (UserID == 509 || UserID == 1019 || UserID == 1356) {
    //    _HideSpecialRights = false;
    _Width1 = 80;
    _Width2 = 100;
    _Width3 = 40;
    $('#DVLnkMore').show();

    $("#Mainprint").show();
    $("#MainExcel").show();

    // }

    var GraphType = $("#ddlGraphType").find("option:selected").val();
    var Jtxt_DateFrom = $("#txtFrom", window.parent.document).val();
    var Jtxt_DateTo = $("#txtTo", window.parent.document).val();
    var CompCode = $("#ddlMasterPremises", window.parent.document).val() == null ? "" : $("#ddlMasterPremises", window.parent.document).val().toString();
    if (FCompcode != "")
        CompCode = FCompcode;

    var ReportType = "All";

    var Buyer = $("#ddlMasterBuyer", window.parent.document).val() == null ? "" : $("#ddlMasterBuyer", window.parent.document).val().toString();
    if (FBuyer != "")
        Buyer = FBuyer;

    var Merchandiser = $("#ddlMasterPDMerchant", window.parent.document).val() == null ? "" : $("#ddlMasterPDMerchant", window.parent.document).val().toString();
    var ProdMerchant = $("#ddlMasterProdMerchant", window.parent.document).val() == null ? "" : $("#ddlMasterProdMerchant", window.parent.document).val().toString();
    var JBrandID = $("#ddlMasterBrand", window.parent.document).val() == null ? "" : $("#ddlMasterBrand", window.parent.document).val().toString();

    var Division = $("#ddlMasterDivision", window.parent.document).val() == null ? "" : $("#ddlMasterDivision", window.parent.document).val().toString();
    var Season = $("#ddlMasterSeason", window.parent.document).val() == null ? "" : $("#ddlMasterSeason", window.parent.document).val().toString();
    var DESCRIPTION = $("#ddlMasterDesc", window.parent.document).val() == null ? "" : $("#ddlMasterDesc", window.parent.document).val().toString();


    //var BuyerID = "";
    //var JCompcode = "";
    //var JStyleID = 0;
    //var JRadioBtn_Buyer = 0;
    //var JRadioBtn_Dates = 3;
    $("#HKeyNumber").text('');
    var JShippedStatus = "1";

    //  KeyNumber: KeyNumber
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
        postData: {
            ShippedStatus: (JShippedStatus), Compcode: (CompCode)
          , txt_DateFrom: (Jtxt_DateFrom), txt_DateTo: (Jtxt_DateTo), BuyerID: (Buyer)
          , BrandID: (JBrandID), Merchandiser: (Merchandiser), ProdMerchant: (ProdMerchant)
          , Division: (Division), Season: (Season), DESCRIPTION: (DESCRIPTION), GraphType: (GraphType)
        },
        colNames: ['Premises'
            , 'Ship. Date', 'Buyer Name', 'Brand', 'Style', 'Desc.', 'Merchant',
            '<label  class="lblBudSumm">Order<br/> Qty</label>', '<label  class="lblBudSumm">Cut<br/>  Qty</label>', '<label  class="lblBudSumm">Ship<br/> Qty</label>',
            '<label  class="lblBudSumm">Cut to<br/> Ship. %</label>', '<label  class="lblBudSumm">FOB</label>', '<label  class="lblBudSumm">Conv</label>',
            '<label  class="lblBudSumm">FOB<br/>(Inr)</label>', '<label  class="lblBudSumm">Cost<br/>(Inr)</label>', '<label  class="lblBudSumm">Net<br/>(Inr)</label>',
            '<label  class="lblBudSumm">Net <br/> (%)</label>', '<label  class="lblBudSumm">Sale<br/>(Lac)</label>', '<label  class="lblBudSumm">Cost<br/>(Lac)</label>',
            '<label  class="lblBudSumm">Net<br/>(Lac)</label>', '<label  class="lblBudSumm">LeftOver<br/>(Lac)</label>', '', '', '', '', '', '', '', ''],
        colModel: [
                        //{ name: 'Check_Box', index: 'Check_Box', editable: false, index: 'Check_Box', width: 60, align: 'center', resizable: false, edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }, formatter: checkboxBudSummary, sortable: false, search: false },
                        { name: 'N_CompCode', index: 'N_CompCode', align: 'left', width: 55, search: true },

                        { name: 'Final_Ship_Date', index: 'Final_Ship_Date', align: 'left', width: 65, search: false },
                        { name: 'BuyerName', index: 'BuyerName', align: 'left', width: _Width1, search: true },
                        { name: 'Brand', index: 'Brand', align: 'left', width: _Width1, search: true },
                        { name: 'StyleNoF', index: 'StyleNoF', align: 'left', width: _Width1, search: true, formatter: StyleLink },
                        { name: 'DESCRIPTION', index: 'DESCRIPTION', align: 'left', width: _Width1, search: true },
                        { name: 'merchant', index: 'merchant', align: 'left', width: _Width2, search: true },
                        { name: 'Quantity', index: 'Quantity', align: 'right', width: _Width3, search: false, formatter: OrderQtyLink },
                        { name: 'CutQty', index: 'CutQty', align: 'right', width: 45, search: false },
                        { name: 'Shipped_Quantity', index: 'Shipped_Quantity', align: 'right', width: _Width3, search: false, formatter: ShipQtyLink },
                        { name: 'CutPer', index: 'CutPer', align: 'right', width: _Width3, search: false },
                        { name: 'Avg_Rate_Nu', index: 'Avg_Rate_Nu', align: 'right', width: 45, search: false },
                        { name: 'ECurr_Conv', index: 'ECurr_Conv', align: 'right', width: 45, search: false, hidden: _HideSpecialRights },
                        { name: 'BudCost', index: 'BudCost', align: 'right', width: 45, search: false, hidden: _HideSpecialRights },
                        { name: 'TActual', index: 'TActual', align: 'right', width: 45, search: false, hidden: _HideSpecialRights },
                        { name: 'Net', index: 'Net', align: 'right', width: 45, search: false, hidden: _HideSpecialRights },
                        { name: 'NetPer', index: 'NetPer', align: 'right', width: 40, search: false, hidden: _HideSpecialRights },
                        { name: 'BudAmt', index: 'BudAmt', align: 'right', width: 40, search: false, hidden: _HideSpecialRights },
                        { name: 'ActAmt', index: 'ActAmt', align: 'right', width: 40, search: false, hidden: _HideSpecialRights },
                        { name: 'NetAmt', index: 'NetAmt', align: 'right', width: 40, search: false, hidden: _HideSpecialRights },
                        { name: 'LeftOverAmt', index: 'LeftOverAmt', align: 'right', width: 50, search: false, hidden: _HideSpecialRights },
                        //HiddenField
                        { name: 'ID', index: 'ID', align: 'left', hidden: true },
                        { name: 'StyleImage', index: 'StyleImage', align: 'left', width: 1, hidden: true },
                        { name: 'Currency_type', index: 'Currency_type', align: 'left', width: 1, hidden: true },
                        { name: 'KeyValue', index: 'KeyValue', align: 'left', hidden: true, },
                        { name: 'Key_Number', index: 'Key_Number', align: 'left', hidden: true, },
                        { name: 'Premises', index: 'Premises', align: 'left', width: 60, search: true, hidden: true },
                        { name: 'StyleNo', index: 'StyleNo', align: 'left', width: _Width1, search: true, hidden: true },
                        { name: 'Style', index: 'Style', align: 'left', width: _Width1, search: true, hidden: true }
        ],
        pager: '#JqGriPagging',
        height: 400,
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
            sumo = $self.jqGrid("getCol", "Quantity", false, "sum");
            sumc = $self.jqGrid("getCol", "CutQty", false, "sum");
            sums = $self.jqGrid("getCol", "Shipped_Quantity", false, "sum");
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

    $("#JqGridBudSummery").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, });
}

function StyleLink(cellvalue, options, rowObject) {
    var keyNO = rowObject.Key_Number;
    return '<a href="javascript:void(0)"  onmouseover="MouseOver(' + rowObject.Style + ',event)" onclick=OpenLink("' + keyNO + '",3);><u>' + rowObject.StyleNo + '</u></a>';
}


function MouseOver(StyleID, e) {
    var src = "/ExportOrder/Search/ImageHander.ashx?StyleID=" + StyleID;
    $("#ImageHandle").html('');
    $("#ImageHandle").append("<div align='center' style='background-color: white; position:absolute' id='DivShow' class='image-cropper1'>"
        + "<a onclick='OpenImage(" + StyleID + ")' href='javascript:void(0)'><img id='Scontent-" + StyleID + "' align='center'  src='" + src + "' class='rounded1' /></a></div>")
    var o = {
        left: e.pageX,//e.pageX + 50,
        top: e.pageY - 10
    };
    $("#ImageHandle").fadeIn("slow").offset(o);
}
function MouseOut() {
    $("#ImageHandle").fadeOut("slow")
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
    if (type == 2)
        window.open('/TandAapproval/PopUp/OtherDetail.aspx?Key_Number=' + keyNo + '&Department=DISCOUNT', 'mywindow', 'width=900,height=400,scrollbars=1')
    if (type == 3) {
        var url = "/Production/Report/LinePlan/LinePlan_SketchPopup.aspx?width=0&styleNo=&CurrentQty=0&CompCode=0&FDate=0&TDate=&Key_number=" + keyNo;
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    // /TandAapproval/PopUp/OtherDetail.aspx?Key_Number=17-1528&Department=DISCOUNT

}
function GetKeyNumber(FBuyer, FCompcode) {

    BindGrdBudSummery(0, FBuyer, FCompcode);

    //  var GraphType = $("#ddlGraphType").find("option:selected").val();
    //  var Jtxt_DateFrom = $("#txtFrom", window.parent.document).val();
    //  var Jtxt_DateTo = $("#txtTo", window.parent.document).val();
    //  var CompCode = $("#ddlMasterPremises", window.parent.document).val() == null ? "" : $("#ddlMasterPremises", window.parent.document).val().toString();
    //  if (FCompcode != "")
    //      CompCode = FCompcode;

    //  var ReportType = "All";

    //  var Buyer = $("#ddlMasterBuyer", window.parent.document).val() == null ? "" : $("#ddlMasterBuyer", window.parent.document).val().toString();
    //  if (FBuyer != "")
    //      Buyer = FBuyer;

    //  var Merchandiser = $("#ddlMasterPDMerchant", window.parent.document).val() == null ? "" : $("#ddlMasterPDMerchant", window.parent.document).val().toString();
    //  var ProdMerchant = $("#ddlMasterProdMerchant", window.parent.document).val() == null ? "" : $("#ddlMasterProdMerchant", window.parent.document).val().toString();
    //  var JBrandID = $("#ddlMasterBrand", window.parent.document).val() == null ? "" : $("#ddlMasterBrand", window.parent.document).val().toString();

    //  var Division = $("#ddlMasterDivision", window.parent.document).val() == null ? "" : $("#ddlMasterDivision", window.parent.document).val().toString();
    //  var Season = $("#ddlMasterSeason", window.parent.document).val() == null ? "" : $("#ddlMasterSeason", window.parent.document).val().toString();
    //  var DESCRIPTION = $("#ddlMasterDesc", window.parent.document).val() == null ? "" : $("#ddlMasterDesc", window.parent.document).val().toString();


    //  $("#HKeyNumber").text('');
    //  var JShippedStatus = "1";


    //  $.ajax(
    //{
    //    type: "GET",
    //    url: URL + "/GetKeyNumber",
    //    contentType: "application/json; charset=utf-8",
    //    data: {
    //        ShippedStatus: JSON.stringify(JShippedStatus), Compcode: JSON.stringify(CompCode)
    //        , txt_DateFrom: JSON.stringify(Jtxt_DateFrom), txt_DateTo: JSON.stringify(Jtxt_DateTo), BuyerID: JSON.stringify(Buyer)
    //        , BrandID: JSON.stringify(JBrandID), Merchandiser: JSON.stringify(Merchandiser), ProdMerchant: JSON.stringify(ProdMerchant)
    //        , Division: JSON.stringify(Division), Season: JSON.stringify(Season), DESCRIPTION: JSON.stringify(DESCRIPTION), GraphType: JSON.stringify(GraphType)
    //    },
    //    dataType: "json",
    //    async: false,
    //    success: function (r) {
    //        $("#HKeyNumber").text(r.d);
    //        BindGrdBudSummery(0);
    //        //BindFabric();

    //    },
    //    failure: function (errMsg) {
    //        $('#errorMessage').text(errMsg);
    //    }
    //});
}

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

function FindStylewiseKeyNumber() {

    var AllKeyNO = "";
    var selRowIds = jQuery('#JqGridStyleWise').jqGrid('getGridParam', 'selarrrow');
    for (var i = 0; i < selRowIds.length; i++) {
        var Key_NUmber = $('#JqGridStyleWise').jqGrid("getCell", selRowIds[i], 'Key_NUmber');
        AllKeyNO += Key_NUmber + ',';
    }
    $("#HKeyNumber").text(AllKeyNO);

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
        url = "/TandAapproval/StyleCostPrint.aspx?HeadData=1&Key=" + AllKeyNO + "&KeyVisibility=1";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "DOWNLOAD COSTING SUMMARY") {
        DOWNLOADCOSTINGSUMMARY(AllKeyNO)
    }

    if (txtli.trim() == "DETAIL (ACC.SUMMARY)") {
        url = "/TandAapproval/ShippedDetailsConsolidated.aspx?left=1&Key_Number=" + AllKeyNO + "";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "COMPLETE DETAIL") {
        url = "/TandAapproval/ShippedDetails.aspx?left=0&Key_number=" + AllKeyNO + "";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "COMPLETE DETAIL (VIEW)") {
        url = "/TandAapproval/Popup/ShippedDetailsNew.aspx?left=0&Key_number=" + AllKeyNO + "";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "VIEW SKETCH") {
        url = "/TandAapproval/Popup/buyerwise-performance-popup.aspx?KeyNumbers=" + AllKeyNO + "&Check=ViewSketch";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "STYLE DETAIL") {
        //url = "Popup/buyerwise-performance-popup.aspx?KeyNumbers=" + AllKeyNO + "&Check=StyleDetail";
        url = "/TandAapproval/Production/Report/LinePlan/LinePlan_SketchPopup.aspx?width=0&styleNo=&CurrentQty=0&CompCode=0&FDate=0&TDate=&Key_number=" + AllKeyNO;
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "BUDGETING DETAIL") {
        url = "/ExportOrder/Report/Budgeting/DefaultPopup.aspx?Report=1&Key_Number=" + AllKeyNO + "";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "BUDGETING SUMMARY") {
        url = "/ExportOrder/Report/Export_Order_Report/SummaryPopup.aspx?ReportType=0&KeyNO=" + AllKeyNO + "";
        //url = "../ExportOrder/Report/Budgeting/DefaultPopup.aspx?Report=1&Key_Number=" + AllKeyNO + "&ReportType=1";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "OCR REPORT") {
        url = "/ShippedOrders/Report/KeyNo_Detail/Default.aspx?Key_number=" + AllKeyNO + "";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "STYLE SUMMARY") {
        url = "/ShippedOrders/Report/Style_Shipped/StyleShipped.aspx?Key_Number=" + AllKeyNO + "";
        window.open(url, 'STYLE_SUMMARY_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "BUDGETING COMPARISION") {
        url = "/ExportOrder/Report/Budgeting/BudgetComparison.aspx?KeyNumber=" + AllKeyNO + "";
        window.open(url, 'STYLE_SUMMARY_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }

}

function InvertoryLink(txtli) {
    var url = "";
    var AllKeyNO = $("#HGetKeynoBudSum").text();
    if (txtli.trim() == "LEFTOVER MARKING") {
        url = "/TandAapproval/FabricDetails.aspx?UserControlID=1&KeyNumber=" + AllKeyNO + "&PrintID=" + "" + "&ColorID=" + "" + "&MaterialID=" + "" + "&Type=3  ";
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
        url = "/ShippedOrders/Report/Analysis_Material/Default.aspx?Key_number=" + AllKeyNO + "";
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

    url = "/ShippedOrders/Report/Style_Shipped/StyleShipped.aspx?Key_Number=" + AllKeyNO + "&Type=F";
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
        url = "/TandAapproval/Popup/ShippedProductionSummary.aspx?KeyNumber=" + AllKeyNO + "&Type=F";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "GRN") {
        url = "/ShippedOrders/Report/Keynumber_wise_GRN_ISSUE/ProcessFabAccLaser.aspx?KeyNumber=" + AllKeyNO + "&MatType=F&Type=GRN";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "ISSUE") {
        url = "/ShippedOrders/Report/Keynumber_wise_GRN_ISSUE/ProcessFabAccLaser.aspx?KeyNumber=" + AllKeyNO + "&MatType=F&Type=ISSUE";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "GRN + Return") {
        url = "/ShippedOrders/Report/Keynumber_wise_GRN_ISSUE/ProcessFabAccLaser.aspx?KeyNumber=" + AllKeyNO + "&MatType=F&Type=";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
}


function InvertoryAccessoryLink(txtli) {

    var url = "";
    var AllKeyNO = $("#HGetKeynoBudSum").text();

    if (txtli.trim() == "PO") {
        url = "/TandAapproval/Popup/ShippedProductionSummary.aspx?KeyNumber=" + AllKeyNO + "&Type=A";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "GRN") {
        url = "/ShippedOrders/Report/Keynumber_wise_GRN_ISSUE/ProcessFabAccLaser.aspx?KeyNumber=" + AllKeyNO + "&MatType=A&Type=GRN";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "ISSUE") {
        url = "/ShippedOrders/Report/Keynumber_wise_GRN_ISSUE/ProcessFabAccLaser.aspx?KeyNumber=" + AllKeyNO + "&MatType=A&Type=ISSUE";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "GRN + Return") {
        url = "/ShippedOrders/Report/Keynumber_wise_GRN_ISSUE/ProcessFabAccLaser.aspx?KeyNumber=" + AllKeyNO + "&MatType=A&Type=";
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
        url = "/ShippedOrders/Report/Fab_Sum_Before_Fit/FabricDet.aspx?Key_Number=" + AllKeyNO.split(",")[0];
        //  url = "../ShippedOrders/Report/Fab_Sum_Before_Fit/FabricDet.aspx?Key_Number=" + AllKeyNO;
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "AFTER PP") {
        url = "/ShippedOrders/Report/Fab_Sum_After_PP/FabricDet.aspx?Key_Number=" + AllKeyNO;
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "FABRIC AVG DETAIL") {
        url = "/ShippedOrders/Report/Fab_Sum_Before_Cut/FabricComplete.aspx?Key_Number=" + AllKeyNO;
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
}

function InvertoryfabricStatusAfterCutting(txtli) {
    alert(txtli);
    var url = "";
    var AllKeyNO = $("#HGetKeynoBudSum").text();

    if (txtli.trim() == "EXCEL VIEW") {
        url = "/ShippedOrders/Report/Fab_Sum_Before_Cut/Final_Fabric/Default.aspx?Key_Number=" + AllKeyNO;
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "EXPORT EXCEL") {
        url = "/ShippedOrders/Report/Fab_FinalExcel/Default.aspx?Key_Number=" + AllKeyNO + "&DataType=2";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "TABLE VIEW") {
        url = "/ShippedOrders/Report/Fab_Sum_Before_Cut/FabricDet.aspx?Key_Number=" + AllKeyNO;
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
}
function InvertoryfabricStatusAfterShipped(txtli) {

    var url = "";
    var AllKeyNO = $("#HGetKeynoBudSum").text();
    if (txtli.trim() == "EXCEL VIEW") {
        url = "/ShippedOrders/Report/Fab_Sum_After_Shipped/Final_Fabric/Default.aspx?Key_number=" + AllKeyNO;
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "FINAL EXCEL") {
        url = "/ShippedOrders/Report/Fab_FinalExcel/Default.aspx?Key_Number=" + AllKeyNO;
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "TABLE VIEW") {
        url = "/ShippedOrders/Report/Fab_Sum_After_Shipped/Fab_SumAfterCutting.aspx?Key_number=" + AllKeyNO;
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
}
function ProductionLink(txtli) {
    var url = "";
    var AllKeyNO = $("#HGetKeynoBudSum").text();

    if (txtli.trim() == "MERCHANT STATUS") {
        url = "/TandAapproval/Popup/MerchantPopup.aspx?KeyNumber=" + AllKeyNO + "&ControlType=0";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "PRODUCTION DPR") {
        url = "./ShippedOrders/Report/Keynumber_wise_GRN_ISSUE/ProcessFabAccLaser.aspx?KeyNumber=" + AllKeyNO + "&MatType=F&Type=GRN";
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
        url = "/Production/Report/LinePlan/DefaultPopup.aspx?StyleNo=" + AllStyleNO + "";
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    }
    if (txtli.trim() == "OB REPORT") {
        url = "/Production/Report/OperationBreakDownReport/DefaultPopup.aspx?Key_Number=" + AllKeyNO + "";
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


//Expirt Jqgrid To Excel
function fnExcelReportmainGrid() {
    var str = "dfgdf";
    var tab_text = "<table border='2px'><tr bgcolor='#87AFC6'> <td>Premiss</td><td>Ship. Date</td><td>Buyer Name</td><td>Brand</td><td>Style</td><td>Desc.</td><td>Merchant</td><td>Order Qty</td><td>Cut Qty</td><td>Ship Qty</td><td>Cut to  Ship. %</td><td>FOB</td><td>Conv</td><td>FOB (Inr)</td><td>Cost (Inr)</td><td>Net (Inr)</td><td>Net (%)</td><td>Sale (Lac)</td><td>Cost (Lac)</td><td>Net (Lac)</td><td>LeftOver (Lac)</td></tr>";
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