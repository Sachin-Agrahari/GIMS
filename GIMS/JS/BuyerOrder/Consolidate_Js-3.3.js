$(document).ready(function () {

    $("#BtnExport").click(function () {
        //$("#DvShowList").slideDown();
        var Linkurl = ""; //http://localhost:52762/ShippedOrders/Graph/SalesGraph/DefaultDashboard.aspx
        Linkurl = "/ShippedOrders/Graph/SalesGraph/DefaultDashboard.aspx";
        window.open(Linkurl, '_blank', 'width=1000,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    });

    $("#DvShowList").mouseleave(function () {
        $("#DvShowList").slideUp();
    });

    BindFinacialDetail();

    var id = '#dialog';
    //Get the screen height and width
    var maskHeight = $(document).height();
    var maskWidth = $(window).width();
    //Set heigth and width to mask to fill up the whole screen
    $('#mask').css({ 'width': maskWidth, 'height': maskHeight });
    //transition effect
    $('#mask').fadeIn(200);
    $('#mask').fadeTo("slow", 1.5);
    //Get the window height and width
    var winH = $(window).height();
    var winW = $(window).width();
    //Set the popup window to center
    $(id).css('top', winH / 2 - $(id).height() / 2);
    $(id).css('left', winW / 2 - $(id).width() / 2);
    //transition effect
    $(id).fadeIn(2000);
    $("#BtnRedirect").focus();
    //if close button is clicked
    $('.window .close').click(function (e) {
        //Cancel the link behavior
        e.preventDefault();

        $('#mask').hide();
        $('.window').hide();
    });

    $("#BtnRedirect").click(function () {

        $('#mask').hide();
        $('.window').hide();

        var YearSelect = $('#ddl_Year').find("option:selected").val();
        var FYear = $('#DDLFinyear').find("option:selected").val();

        $("#ddl_Year").val(FYear).attr('Selected', 'selected');
        BindBuyer(YearSelect, function () {
            BindBuyerTableAD(YearSelect, '', 1);
        });
    });

    $('#WithImage').change(function () {
        var RoptionSelected = $("#ddl_Year").find("option:selected");
        BindBuyerTableAD($("#RoptionSelected").val(), '', 1);
    });
    $('#ddl_Year').change(function () {
        var YearSelected = $(this).find("option:selected").val();
        BindBuyer(YearSelected, function () {
            BindBuyerTableAD(YearSelected, '', 1);
        });
        $('#ddl_Keynumber option').remove();
        //$('#ddl_Keynumber').find('option').remove();
        $('#txtKey').val("");
        $('#ddl_Style').find('option').remove();
        $('#txtstyle').val("");

    });
    //Change Event In Buyer
    $('#ddl_BuyerSearch').change(function () {
        var valueSelected = $(this).find("option:selected").val();
        var YearSelected = $('#ddl_Year').find("option:selected").val();
        $('#txtKey').val("");
        $('#txtstyle').val("");
        BindBuyerTableAD(YearSelected, '', 1);
        Keytable(YearSelected);

        $('#ddl_Keynumber').find('option').remove();
    });
    //Change Event In Key Number 
    $('#ddl_Keynumber').change(function () {
        var YearSelect = $('#ddl_Year').find("option:selected").val();
        StyleTable(YearSelect);
        $('#txtstyle').val("");
        $('#txtKey').val($(this).find("option:selected").text());
        BindBuyerTableAD(YearSelect, '', 1);

    });
    $('#ddl_Style').change(function () {

        var YearSelect = $('#ddl_Year').find("option:selected").val();
        var SelectedStyle = $(this).find("option:selected").text();
        $("#txtstyle").val(SelectedStyle);
        BindBuyerTableAD(YearSelect, '', 1);

    })
    $('#BtnExecute').click(function () {
        var YearSelect = $('#ddl_Year').find("option:selected").val();
        BindBuyerTableAD(YearSelect, '', 1);

    });
    //Style Wise Kye up
    $("#txtstyle").keyup(function (e) {

        if (e.keyCode == 13) {
            $('#ddl_BuyerSearch').val(0).find('option:selected');

            var optionSelected = $('#ddl_Year').find("option:selected");
            var YearSelect = optionSelected.val();

            var optionSelected = $('#ddl_BuyerSearch').find("option:selected");
            var BuyerSeelct = optionSelected.text();

            var txtkeynum = $('#txtKey').val();
            BindBuyerTableAD(YearSelect, '', 1);

        }
    });
    // Key Number TextBox Key Up
    $("#txtKey").keyup(function (e) {
        if (e.keyCode == 13) {
            $('#ddl_BuyerSearch').val(0).find('option:selected');

            var YearSelect = $('#ddl_Year').find("option:selected").val();
            BindBuyerTableAD(YearSelect, '', 1);

        }
    });
    $("#btnNew").click(function () {

        $.ajax(
        {
            type: "GET",
            url: "BuyerOrder_consolidateManage.aspx/CheckUnit",
            //url: URL + "/BindFinDetail",
            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            async: false,
            success: function (response) {
                if (response.d == "1")
                    window.location = "../Entry/Main/Default.aspx?FinId=" + $("#DDLFinyear").val() + "";
                else
                    alert("Order series not define in login Unit.");
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

    });
    $("#APremises").click(function () {
        Linkurl = "/ShippedOrders/Graph/UnShippedOrders/UnshippedDetail.aspx";
        window.open(Linkurl, '_blank', 'width=1000,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    })
    $("#ABuyer").click(function () {
        Linkurl = "/ShippedOrders/Graph/UnShippedOrders/Default.aspx?&Mode=BUYERWISE";
        window.open(Linkurl, '_blank', 'width=1000,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    })
    $("#AMerchant").click(function () {
        Linkurl = "/ShippedOrders/Graph/UnShippedOrders_MerchantWise/Default.aspx?&Mode=MERCHANTWISE";
        window.open(Linkurl, '_blank', 'width=1000,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    })

    $("#BtnHelp").click(function () {

        var page = "../../HelpModal/HelpModalContent.html";
        window.open(page, '_blank', 'width=1000,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
        //$dialog = $('<div></div>')
        //        .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%" align="center"></iframe>')
        //        .dialog({
        //            autoOpen: false,
        //            modal: false,
        //            resizable: true,
        //            position: ['center', 'center'],
        //            height: 500,
        //            width: "87%",
        //            title: "Help",
        //            of: window,
        //            collision: "none"
        //            , create: function (event, ui) {
        //                $(event.target).parent().css('position', 'fixed');
        //            }

        //        });

    })
});

function BindFinacialDetail() {

    $('#DDLFinyear').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: "BuyerOrder_ConsolidateManage.aspx/BindFinDetail",
        //url: URL + "/BindFinDetail",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {
            var activeid = 1;
            $.each(response.d, function () {
                if (this.Active == "True") {
                    $('#DDLFinyear').append($("<option></option>").attr("value", this.Id).text(this.FinYear).attr("selected", "selected"));
                    $('#ddl_Year').append($("<option></option>").attr("value", this.Id).text(this.FinYear).attr("selected", "selected"));
                }
                else {
                    $('#DDLFinyear').append($("<option></option>").attr("value", this.Id).text(this.FinYear));
                    $('#ddl_Year').append($("<option></option>").attr("value", this.Id).text(this.FinYear));
                }
            });


        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function OnLoadCallEditMethod(Compcode, LoginUser, Style, TDate, FDate, IsProjected, CompCodeR, Buyer, Merchant, AddPer, RepPer, SMV, FormType, help) {
    $("#HCompcode").val(Compcode);
    $("#HLoginUser").val(LoginUser);
    $("#HStyle").val(Style);
    $("#HTDate").val(TDate);
    $("#HFDate").val(FDate);
    $("#HIsProjected").val(IsProjected);
    $("#HCompCodeR").val(CompCodeR);
    $("#HBuyer").val(Buyer);
    $("#HMerchant").val(Merchant);
    $("#HSMV").val(SMV);

    $("#BtnHelp").hide();

    //if (help == "1")
    //    $("#BtnHelp").show();

    if (AddPer == '0') {
        $("#btnNew").hide();
    }
    if (RepPer == '0') {
        $("#BtnExport").hide();
    }

    if (FormType == "2" || FormType == "3") {
        $("#btnNew").hide();
        $("#BtnExport").hide();
    }


    $("#HFormType").val(FormType);

    if (SMV == "1")
        $("#lblHead").text("Pending SMV");
    else {
        if (FormType == "2")
            $("#lblHead").text("Style Documents");
        else if (FormType == "3")
            $("#lblHead").text("Group Style");
        else
            $("#lblHead").text("Buyer Order");
    }
}
function BindYear() {
    var currentyear = new Date().getFullYear();
    for (year = currentyear; year >= 2011; year--) {
        $('#ddl_Year')
             .append($("<option></option>")
             .attr("value", (year - 2000))
             .text(year));
    }
}
function BindBuyer(YearSelected, callback) {

    var ddl_BuyerSearch = "";
    var JWithImage = "True";
    var txtkeynum = ($('#txtKey').val().trim() == '-Select-' ? '' : $('#txtKey').val().trim());
    var txtstyle = ($('#txtstyle').val().trim() == '-Select-' ? '' : $('#txtstyle').val().trim());
    var Compcode = $("#HCompcode").val();
    var CompCodeR = $("#HCompCodeR").val();
    var IsProjected = $("#HIsProjected").val();
    var Merchant = $("#HMerchant").val();
    var Style = $("#HStyle").val();
    var LoginUser = $("#HLoginUser").val();
    $('#ddl_BuyerSearch').find('option').remove();
    $.ajax(
    {
        type: "GET",

        url: "BuyerOrder_ConsolidateManage.aspx/BindDatatable",
        contentType: "application/json; charset=utf-8",
        data: {
            WithImage: JSON.stringify(JWithImage), Buyer: JSON.stringify(ddl_BuyerSearch)
             , KeyNumber: JSON.stringify(txtkeynum), StyleFilter: JSON.stringify(txtstyle), Compcode: JSON.stringify(Compcode), CompCodeR: JSON.stringify(CompCodeR), IsProjected: JSON.stringify(IsProjected),
            Merchant: JSON.stringify(Merchant), Style: JSON.stringify(Style), LoginUser: JSON.stringify(LoginUser), YearSelected: JSON.stringify(YearSelected)
        },
        dataType: "json",
        success: function (response) {
            var dtData = [];
            var Count = 0;
            $('#ddl_BuyerSearch').append($("<option selected='true'></option>").attr("value", '0').text(''));
            $.each(response.d, function () {
                if (Count == 0)
                    $('#ddl_BuyerSearch').append($("<option selected='true'></option>").attr("value", this.Id).text(this.Buyer_Name));
                else
                    $('#ddl_BuyerSearch').append($("<option></option>").attr("value", this.Id).text(this.Buyer_Name));
                Count += 1;
            });

            callback();

            var YearSelected = $('#ddl_Year').find("option:selected");
            var BuyerSelected = $('#ddl_BuyerSearch').find("option:selected");
            StyleTable(YearSelected.val());
            Keytable(YearSelected.val());

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg); //errorMessage is id of the div
        }
    }
  );
}

//Bind Style
function StyleTable(YearSelected) {

    var ddl_BuyerSearch = $("#ddl_BuyerSearch").find("Option:selected").val();
    var JWithImage = "True";
    var txtkeynum = ($('#txtKey').val().trim() == '-Select-' ? '' : $('#txtKey').val().trim());
    var txtstyle = ($('#txtstyle').val().trim() == '-Select-' ? '' : $('#txtstyle').val().trim());
    var Compcode = $("#HCompcode").val();
    var CompCodeR = $("#HCompCodeR").val();
    var IsProjected = $("#HIsProjected").val();
    var Merchant = $("#HMerchant").val();
    var Style = $("#HStyle").val();
    var LoginUser = $("#HLoginUser").val();

    $('#ddl_Style').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: "BuyerOrder_ConsolidateManage.aspx/BindDataStyle",
        contentType: "application/json; charset=utf-8",
        data: {
            WithImage: JSON.stringify(JWithImage), Buyer: JSON.stringify(ddl_BuyerSearch)
             , KeyNumber: JSON.stringify(txtkeynum), StyleFilter: JSON.stringify(txtstyle), Compcode: JSON.stringify(Compcode), CompCodeR: JSON.stringify(CompCodeR), IsProjected: JSON.stringify(IsProjected),
            Merchant: JSON.stringify(Merchant), Style: JSON.stringify(Style), LoginUser: JSON.stringify(LoginUser), YearSelected: JSON.stringify(YearSelected)
        },
        dataType: "json",
        success: function (response) {
            var dtData = [];
            $('#ddl_Style').append($("<option selected='true'></option>").attr("value", '0').text('-Select-'));
            $.each(response.d, function () {
                $('#ddl_Style').append($("<option></option>").attr("value", this.Id).text(this.Style));
            });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg); //errorMessage is id of the div
        }
    }
  );
}

//Bind KeyNumber
function Keytable(YearSelected) {
    var ddl_BuyerSearch = $("#ddl_BuyerSearch").find("Option:selected").val();
    var JWithImage = "True";
    var txtkeynum = ($('#txtKey').val().trim() == '-Select-' ? '' : $('#txtKey').val().trim());
    var txtstyle = ($('#txtstyle').val().trim() == '-Select-' ? '' : $('#txtstyle').val().trim());
    var Compcode = $("#HCompcode").val();
    var CompCodeR = $("#HCompCodeR").val();
    var IsProjected = $("#HIsProjected").val();
    var Merchant = $("#HMerchant").val();
    var Style = $("#HStyle").val();
    var LoginUser = $("#HLoginUser").val();

    $('#ddl_Keynumber').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: "BuyerOrder_ConsolidateManage.aspx/bindKeynum",
        contentType: "application/json; charset=utf-8",
        data: {
            WithImage: JSON.stringify(JWithImage), Buyer: JSON.stringify(ddl_BuyerSearch)
             , KeyNumber: JSON.stringify(txtkeynum), StyleFilter: JSON.stringify(txtstyle), Compcode: JSON.stringify(Compcode), CompCodeR: JSON.stringify(CompCodeR), IsProjected: JSON.stringify(IsProjected),
            Merchant: JSON.stringify(Merchant), Style: JSON.stringify(Style), LoginUser: JSON.stringify(LoginUser), YearSelected: JSON.stringify(YearSelected)
        },
        dataType: "json",
        success: function (response) {
            var dtData = [];
            $('#ddl_Keynumber').append($("<option selected='true'></option>").attr("value", '0').text('-Select-'));
            $.each(response.d, function () {
                $('#ddl_Keynumber').append($("<option></option>").attr("value", this.Keynumber).text(this.Keynumber));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg); //errorMessage is id of the div
        }
    }
  );
}
function stopRKey(evt) {
    var evt = (evt) ? evt : ((event) ? event : null);
    var node = (evt.target) ? evt.target : ((evt.srcElement) ? evt.srcElement : null);
    if ((evt.keyCode == 13) && (node.type == "text")) { return false; }
}
document.onkeypress = stopRKey;
function ImageCreate(cellvalue, options, rowObject) {

    var ImageID = rowObject.ImgeID;
    if (ImageID == "0") {
        return '<div class="image-cropper"><img src="/images/ImageNot4.jpg" class="rounded" /></div>';
    } else {
        return '<div class="image-cropper"><img target="_blank" ondblclick="Dbclick(' + options.rowId + ')" id="content-' + options.rowId + '" onmouseover="MouseOver(' + options.rowId + ',event)" onmouseout="MouseOut(' + options.rowId + ')" src="ImageHander.ashx?ImgID=' + ImageID + '" class="rounded" /></div>'
            + ' <div style="display:none; background-color: white; position:absolute" id="DivShow" class="image-cropper1"><img id="Scontent" alt="Setexample" src="" class="rounded1" /></div>';
    }
}

//////////////////////
function BindBuyerTableAD(YearSelected, SortBy, SortType) {

    var ddl_BuyerSearch = $("#ddl_BuyerSearch").find("Option:selected").val();
    if (typeof (ddl_BuyerSearch) == "undefined")
        ddl_BuyerSearch = "";

    var JWithImage = "True";
    var txtkeynum = ($('#txtKey').val().trim() == '-Select-' ? '' : $('#txtKey').val().trim());
    var txtstyle = ($('#txtstyle').val().trim() == '-Select-' ? '' : $('#txtstyle').val().trim());
    var Compcode = $("#HCompcode").val();
    var CompCodeR = $("#HCompCodeR").val();
    var IsProjected = $("#HIsProjected").val();
    var Merchant = $("#HMerchant").val();
    var Style = $("#HStyle").val();
    var LoginUser = $("#HLoginUser").val();

    var SMV = $("#HSMV").val();

    var FormType = $("#HFormType").val();

    $.ajax(
    {
        type: "GET",
        url: "BuyerOrder_ConsolidateManage.aspx/BindData",
        contentType: "application/json; charset=utf-8",
        data: {
            WithImage: JSON.stringify(JWithImage), Buyer: JSON.stringify(ddl_BuyerSearch)
            , KeyNumber: JSON.stringify(txtkeynum), StyleFilter: JSON.stringify(txtstyle), Compcode: JSON.stringify(Compcode), CompCodeR: JSON.stringify(CompCodeR)
            , IsProjected: JSON.stringify(IsProjected), Merchant: JSON.stringify(Merchant), Style: JSON.stringify(Style), LoginUser: JSON.stringify(LoginUser)
            , YearSelected: JSON.stringify(YearSelected), SortBy: JSON.stringify(SortBy), SortType: JSON.stringify(SortType)
            , SMV: JSON.stringify(SMV), FormType: JSON.stringify(FormType)
        },
        dataType: "json",
        async: false,
        success: function (r) {
            $("#BindTable").empty();
            $('#BindTable').append(r.d)

            $(".Option").jqxMenu({ width: '70', height: '30px', autoOpen: false });
            //$(".Option").jqxMenu('setItemOpenDirection', 'Option', 'left', 'up');
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function MouseOver(id, e) {

    var src = $('#ImageID-' + id).attr('href');
    $("#ImageHandle").append("<div align='center' style='background-color: white; position:absolute' id='DivShow' class='image-cropper1'>"
        + "<a onclick='OpenImage(" + id + ")' href='javascript:void(0)'><img id='Scontent-" + id + "' align='center'  src='" + src + "' class='rounded1' /></a></div>")
    var o = {
        left: e.pageX + 50,
        top: e.pageY - 10
    };
    $("#ImageHandle").fadeIn("slow").offset(o);
}

$("#DivShow").hover(function () {


});

function OpenImage(id) {
    // var src = $('#Scontent-' + id).attr('src');
    var src = $('#ImageID-' + id).attr('href');
    window.open(src, 'popup_window', 'width=600,height=500,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    $("#ImageHandle").fadeOut("slow")
    return;
}

function MouseOutTD(id) {
    $("#ImageHandle").fadeOut("slow")
}
$(document).click(function () {
    $('.image-cropper1').hide();

});

function SortFunction(Ctrl, SortBy) {
    var src = $(Ctrl).attr('src').split('/');
    var file = src[src.length - 1];

    if (file.indexOf('Sort1.png') > -1) {
        $(Ctrl).attr("src", "/images/Sort2.png");
        SortType = 2;
    }
    else {
        SortType = 1;
        $(Ctrl).attr("src", "/images/Sort1.png");
    }
    var YearSelect = $('#ddl_Year').find("option:selected").val();
    BindBuyerTableAD(YearSelect, SortBy, SortType);
}

function HandOver(KeyNo) {
    $("#Lblmsg").text('Are you sure to Handover current Key Number :-' + KeyNo + ' ?');

    $("#Dvconfirmdialog").dialog({
        autoOpen: true,
        modal: true,
        draggable: false,
        resizable: false,
        position: ['center', 'center'],
        show: 'blind',
        hide: 'blind',
        width: 'auto',
        title: 'Confirmation',
        buttons: {
            "Confirm": function () {
                $(this).dialog("close");

                $.ajax({
                    type: "GET",
                    url: "BuyerOrder_ConsolidateManage.aspx/UpdateHandOver",
                    contentType: "application/json; charset=utf-8",
                    data: { KeyNo: JSON.stringify(KeyNo) },
                    dataType: "json",
                    success: function (response) {
                        if (parseInt(response.d) > 0) {
                            alert('Key Number has been successfully HandOver !');
                            var YearSelect = $('#ddl_Year').find("option:selected").val();
                            BindBuyer(YearSelect, function () {
                                BindBuyerTableAD(YearSelect, '', 1);
                            });
                        }
                        else {
                            alert('Some error occur !');
                        }
                    },
                    failure: function (errMsg) {
                        $('#errorMessage').text(errMsg); //errorMessage is id of the div
                    }
                }
                      );

            },
            "Close": function () {
                $(this).dialog("close");
            }
        }
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");




}
function RedirectMain(KEY_NUMBER) {
    location.href = "/ExportOrder/Entry/Main/Default.aspx?key_Number=" + KEY_NUMBER + "&FinId=1";
}
function ReDirectBOM(KEY_NUMBER, Style, Buyer) {

    var page = "";
    page = "/ExportOrder/Entry/BOM/Fabric/Default/Fabric_Default_New.aspx?Key_Number=" + KEY_NUMBER + "&BuyerId=" + Buyer + "&RepType=0&StyleId=" + Style + "";
    var $dialog = $('<div Style="padding:0px !important "></div>')
                 .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
                 .dialog({
                     autoOpen: false,
                     modal: false,
                     resizable: true,
                     position: ['center', 'center'],
                     //show: 'blind',
                     //hide: 'blind', 
                     height: 690,
                     width: "100%",
                     minWidth: "1000",
                     maxWidth: "1100",
                     title: "<span Style='padding-left:10px  !important;'>BOM</span>",
                     beforeClose: function () {
                         var CloaseFlg = $(this).children('iframe').contents().find('body');
                         var HLoseFlag = CloaseFlg.find("#HLoseFlag");

                         if ($(HLoseFlag).val() == 1) {
                             $("#Lblmsg").text('Are you sure leave page without saving data  ?');

                             $("#Dvconfirmdialog").dialog({
                                 title: "Warning !",
                                 width: 260,
                                 height: 140,
                                 resizable: false,
                                 modal: true,
                                 autoOpen: true,
                                 buttons: {
                                     "Confirm": function () {
                                         $(HLoseFlag).val(0);
                                         $dialog.dialog('close');
                                         $('#Dvconfirmdialog').dialog("close");

                                     },
                                     "Cancel": function () {
                                         $('#Dvconfirmdialog').dialog("close");
                                         return false;


                                     }
                                 }, position: ['center', 'center']

                             }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

                             return false;

                         }
                     }
                 });
    $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "7px !important").css("font-family", "Calibri");
}
function ReDirectOrderBreakup(KEY_NUMBER, Style, Buyer, StyleName, index) {

    FunCheckSession();

    var page = "";


    var $dialog
    if (index == 1) { //Order  Breakup


        page = "/ExportOrder/Entry/Order_Breakup/OrderBreakup.aspx?KeyNo=" + KEY_NUMBER + "&BuyerId=" + Buyer + "&StyleId=" + Style + "&StyleType=&Del_term=";
        $dialog = $('<div id="DialogOrderBreakup" ></div>')
                  .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%" align="center"></iframe>')
                  .dialog({
                      autoOpen: false,
                      modal: false,
                      resizable: true,
                      position: ['center', 'center'],
                      height: 590,
                      width: "1150px",
                      title: (index == 1 ? "Order Breakup" : "Size Breakup"),
                      id: "DialogOrderBreakup",
                      beforeClose: function () {
                          var CloaseFlg = $(this).children('iframe').contents().find('body');
                          var HLoseFlag = CloaseFlg.find("#HLoseFlag");
                          if ($(HLoseFlag).val() == 1) {
                              $("#Lblmsg").text('Are you sure leave page without saving data  ?');

                              $("#Dvconfirmdialog").dialog({
                                  title: "Warning !",
                                  width: 235,
                                  height: 140,
                                  resizable: false,
                                  modal: true,
                                  autoOpen: true,
                                  buttons: {
                                      "Confirm": function () {
                                          $(HLoseFlag).val(0);
                                          $dialog.dialog('close');
                                          $('#Dvconfirmdialog').dialog("close");

                                      },
                                      "Cancel": function () {
                                          $('#Dvconfirmdialog').dialog("close");
                                          return false;
                                      }
                                  }, position: ['center', 'center']

                              }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

                              return false;

                          }
                      }
                  });


    }
    if (index == 2) { //Size Breakup

        page = "/ExportOrder/Entry/Size_Breakup/Order_Size_Breakup.aspx?KeyNo=" + KEY_NUMBER + "&BuyerId=" + Buyer + "&StyleId=" + Style + "&StyleType=";
        $dialog = $('<div></div>')
                .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%" align="center"></iframe>')
                .dialog({
                    autoOpen: false,
                    modal: false,
                    resizable: true,
                    position: ['center', 'center'],
                    height: 500,
                    width: "87%",
                    title: (index == 1 ? "Order Breakup" : "Size Breakup"),
                    of: window,
                    collision: "none"
                    , create: function (event, ui) {
                        $(event.target).parent().css('position', 'fixed');
                    }

                });
    }
    if (index == 3) { //Size Breakup
        page = "/ExportOrder/Entry/Order_Breakup/Order_ClosingEntry.aspx?KeyNo=" + KEY_NUMBER + "&BuyerId=" + Buyer + "&StyleId=" + Style + "&StyleType=&Del_term=FOB";

        //page = "/ExportOrder/Entry/Size_Breakup/Order_Size_Breakup.aspx?&KeyNo=" + KEY_NUMBER + "&BuyerId=" + Buyer + "&StyleId=" + Style + "&StyleType=";
        $dialog = $('<div></div>')
                .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%" align="center"></iframe>')
                .dialog({
                    autoOpen: false,
                    modal: false,
                    resizable: true,
                    position: ['center', 'center'],
                    height: 500,
                    width: "87%",
                    title: (index == 1 ? "Order Breakup" : "Status Updation"),
                    of: window,
                    collision: "none"
                    , create: function (event, ui) {
                        $(event.target).parent().css('position', 'fixed');
                    }

                });
    }
    if (index == 4) { //Budgeting
        page = "/ExportOrder/Entry/Budgeting/BudgetingJS.aspx?Type=F&KeyNo=" + KEY_NUMBER + "&BuyerId=" + Buyer + "&Style=0";

        //page = "/ExportOrder/Entry/Size_Breakup/Order_Size_Breakup.aspx?&KeyNo=" + KEY_NUMBER + "&BuyerId=" + Buyer + "&StyleId=" + Style + "&StyleType=";
        $dialog = $('<div></div>')
                .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%" align="center"></iframe>')
                .dialog({
                    autoOpen: false,
                    modal: false,
                    resizable: true,
                    position: ['center', 'center'],
                    height: 600,
                    width: "1050",
                    title: "Budgeting",
                    of: window,
                    collision: "none"
                    , create: function (event, ui) {
                        $(event.target).parent().css('position', 'fixed');
                    }

                });
    }
    if (index == 5) { //Report
        page = "/Reports/PrintReport.aspx?KeyNo=" + KEY_NUMBER + "&ReportName=BuyerOrder&Option=0&PrintCopy=0";

        //page = "/ExportOrder/Entry/Size_Breakup/Order_Size_Breakup.aspx?&KeyNo=" + KEY_NUMBER + "&BuyerId=" + Buyer + "&StyleId=" + Style + "&StyleType=";
        $dialog = $('<div></div>')
                .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%" align="center"></iframe>')
                .dialog({
                    autoOpen: false,
                    modal: false,
                    resizable: true,
                    position: ['center', 'center'],
                    height: 500,
                    width: "87%",
                    title: "Summary Report",
                    of: window,
                    collision: "none"
                    , create: function (event, ui) {
                        $(event.target).parent().css('position', 'fixed');
                    }

                });
    }
    if (index == 6) { //Summary Report
        page = "/ExportOrder/Report/OrderSummarySheet/OrderSummarySheet.aspx?Key_Number=" + KEY_NUMBER + "";

        //page = "/ExportOrder/Entry/Size_Breakup/Order_Size_Breakup.aspx?&KeyNo=" + KEY_NUMBER + "&BuyerId=" + Buyer + "&StyleId=" + Style + "&StyleType=";
        $dialog = $('<div></div>')
                .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%" align="center"></iframe>')
                .dialog({
                    autoOpen: false,
                    modal: false,
                    resizable: true,
                    position: ['center', 'center'],
                    height: 500,
                    width: "87%",
                    title: "Detail Report",
                    of: window,
                    collision: "none"
                    , create: function (event, ui) {
                        $(event.target).parent().css('position', 'fixed');
                    }

                });
    }
    if (index == 7) { //Document Uploader
        page = "/UploadDocument/UploadDocNew.aspx?KeyNo=" + KEY_NUMBER + "&StyleNo=" + Style + "&StyleName=" + StyleName;

        //page = "/ExportOrder/Entry/Size_Breakup/Order_Size_Breakup.aspx?&KeyNo=" + KEY_NUMBER + "&BuyerId=" + Buyer + "&StyleId=" + Style + "&StyleType=";
        $dialog = $('<div></div>')
                .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%" align="center"></iframe>')
                .dialog({
                    autoOpen: false,
                    modal: false,
                    resizable: true,
                    position: ['center', 'center'],
                    height: 500,
                    width: 850,
                    title: "Document Uploader",
                    of: window,
                    collision: "none"
                    , create: function (event, ui) {
                        $(event.target).parent().css('position', 'fixed');
                    }

                });
    }
    if (index == 8) { //Thread Calculation Copy
        page = "/ExportOrder/Entry/Thread_Calculation/ThreadCal_Copy.aspx?PopupEnable=1&Key_Number=" + KEY_NUMBER + "";

        $dialog = $('<div></div>')
                .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%" align="center"></iframe>')
                .dialog({
                    autoOpen: false,
                    modal: false,
                    resizable: true,
                    position: ['center', 'center'],
                    height: 400,
                    width: 400,
                    title: "Thread Calculation Copy",
                    of: window,
                    collision: "none"
                    , create: function (event, ui) {
                        $(event.target).parent().css('position', 'fixed');
                    }

                });
    }
    if (index == 9) { //Summary Report
        page = "/Reports/ReportGetData.aspx?Key_number=" + KEY_NUMBER + "&ReportName=BOImport";

        $dialog = $('<div></div>')
            .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%" align="center"></iframe>')
            .dialog({
                autoOpen: false,
                modal: false,
                resizable: true,
                position: ['center', 'center'],
                height: 500,
                width: "87%",
                title: "Detail Report",
                of: window,
                collision: "none"
                , create: function (event, ui) {
                    $(event.target).parent().css('position', 'fixed');
                }

            });
    }
    if (index == 17) { //OB
        location.href = "/ExportOrder/Entry/OperationBreak/OperationBreak.aspx?Key_Number=" + KEY_NUMBER + "&Style=" + Style + "&Buyer=" + Buyer + "";
    }
      if (index == 21) { //Report
            page = "/BuyerOrder/POConfirmation?Key_Number=" + KEY_NUMBER + "&StyleID=" + Style + "";

            //page = "/ExportOrder/Entry/Size_Breakup/Order_Size_Breakup.aspx?&KeyNo=" + KEY_NUMBER + "&BuyerId=" + Buyer + "&StyleId=" + Style + "&StyleType=";
            $dialog = $('<div></div>')
                    .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%" align="center"></iframe>')
                    .dialog({
                        autoOpen: false,
                        modal: false,
                        resizable: true,
                        position: ['center', 'center'],
                        height: 500,
                        width: "87%",
                        title: "PO Confirmation",
                        of: window,
                        collision: "none"
                        , create: function (event, ui) {
                            $(event.target).parent().css('position', 'fixed');
                        }

                    });
        }

    if (index == 20) { //Summary Report
        page = "/BuyerOrder/Key_numberSettings?Key_number=" + KEY_NUMBER + "";

        $dialog = $('<div></div>')
            .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%" align="center"></iframe>')
            .dialog({
                autoOpen: true,
                modal: false,
                resizable: true,
                position: ['center', 'center'],
                height: 450,
                width: "500",
                title: "",
                of: window,
                collision: "none"
                , create: function (event, ui) {
                    $(event.target).parent().css('position', 'fixed');
                }

            });
    }
    else {
        $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
    }

}


function AddGroupStyle(KEY_NUMBER) {

    FunCheckSession();
    var page = "";
    var $dialog
    page = "/BuyerOrder/GroupStyle?Key_number=" + KEY_NUMBER;
    $dialog = $('<div id="DialogOrderBreakup" ></div>')
              .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%" align="center"></iframe>')
              .dialog({
                  autoOpen: false,
                  modal: false,
                  resizable: true,
                  position: ['center', 'center'],
                  width: 450,
                  height: 350,
                  title:  "Group Style",
                  id: "DialogOrderBreakup",
                  beforeClose: function () {
                      var CloaseFlg = $(this).children('iframe').contents().find('body');
                      var HLoseFlag = CloaseFlg.find("#HLoseFlag");
                      if ($(HLoseFlag).val() == 1) {
                          $("#Lblmsg").text('Are you sure leave page without saving data  ?');

                          $("#Dvconfirmdialog").dialog({
                              title: "Warning !",
                              width: 235,
                              height: 140,
                              resizable: false,
                              modal: true,
                              autoOpen: true,
                              buttons: {
                                  "Confirm": function () {
                                      $(HLoseFlag).val(0);
                                      $dialog.dialog('close');
                                      $('#Dvconfirmdialog').dialog("close");

                                  },
                                  "Cancel": function () {
                                      $('#Dvconfirmdialog').dialog("close");
                                      return false;
                                  }
                              }, position: ['center', 'center']

                          }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

                          return false;

                      }
                  }
              });
    $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

}

function  GroupStyleReport(StyleID) {

    FunCheckSession();
    var page = "";
    var $dialog
    page = "/BuyerOrder/FR_Report?StyleID=" + StyleID;
    $dialog = $('<div id="DialogFR_Report" ></div>')
              .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%" align="center"></iframe>')
              .dialog({
                  autoOpen: false,
                  modal: false,
                  resizable: true,
                  position: ['center', 'center'],
                  width: 1000,
                  height: 500,
                  title: "Group Style",
                  id: "DialogFR_Report"
              });
    $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

}

