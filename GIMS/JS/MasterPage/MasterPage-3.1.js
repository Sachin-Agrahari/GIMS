var MasterMenuURL = "";// location.origin;
function FunMasterJSfirstLoad(MasterUID, MasterLoginName, MasterUserProfile, MastermFlag, MasterPremisesR, MasterCookieConnection, MasterCompanyName, MasterCompanyID, MasterCompanyUnit, MasterPrmisesID, MasterUserGroupPremises, Festival) {

    $("#MasterUID").val(MasterUID);
    $("#MasterUserProfile").val(MasterUserProfile)
    $("#MastermFlag").val(MastermFlag);
    $("#MasterPremisesR").val(MasterPremisesR);
    $("#MasterCookieConnection").val(MasterCookieConnection);
    $("#MasterCompanyName").val(MasterCompanyName);
    $("#MasterCompanyID").val(MasterCompanyID);
    $("#MasterCompanyUnit").val(MasterCompanyUnit);
    $("#MasterPrmisesID").val(MasterPrmisesID);
    $("#MasterLoginName").val(MasterLoginName);
    $("#MasterGroupPremises").val(MasterUserGroupPremises);
    $("#MasterFestival").val(Festival);
    //////  Festival Welcome Method
    if ($(window).width() < 1024) {
        $("#MainImgWelCome").css("width", "938px")
    }

    var Day = new Date().getDate();

    if (Festival == "1") {

        if (Day == 31) {
            $('#MainImgWelCome').attr('src', '/images/Festival1.jpg');
            $("#DivWelComeFestival").css("display", "block");
            $('#MainImgWelCome').show("explode");
        }
        if (Day < 4) {
            $('#MainImgWelCome').attr('src', '/images/Festival2.jpeg');
            $("#DivWelComeFestival").css("display", "block");
            $('#MainImgWelCome').show("explode");
        }

        //    if (Day == 31) {
        //        $('#MainImgWelCome').attr('src', '/images/Diwali3.jpeg');
        //        $("#DivWelComeFestival").css("display", "block");            
        //        $('#MainImgWelCome').show("explode");
        //    }

    }

    ////////  Close
    //if (MasterLoginName.toUpperCase() == "AJAYGUPTA" || MasterLoginName.toUpperCase() == "DEVELOPER") {
    //    $("#MasterImgExpandMenu").css("display", "block")
    //    $("#MasterTD").css("display", "block")
    //}

    var now = new Date();
    var hours = now.getHours();
    var msg;
    if (hours < 12) msg = "Good Morning !";
    else if (hours >= 12 && hours < 16) msg = "Good Afternoon !";
    else if (hours >= 16 && hours < 20) msg = "Good Evening !";
    else if (hours >= 20 && hours <= 24) msg = "Good Night !";
    MasterLoginName = "Hi " + MasterLoginName
    $("#MasterLBL_LoginName").text(MasterLoginName);
    $("#MasterLBL_greetmsg").text(msg);


    FunHeaderMainParent();
    FunFillPREMISES(MasterCompanyID)

    $("#MasterDDL_Premisis option").each(function () {
        if ($(this).text() == MasterCompanyUnit) {
            $(this).attr('selected', 'selected');
        }
    });

    setTimeout(mycode, 120000);
}


var tid = setTimeout(mycode, 120000);
function mycode() {
    // do some stuff...

    var JQLoginName = $("#MasterLoginName").val()
    $.ajax(
        {
            type: "GET",
            url: MasterMenuURL + "/MainMasterPageJS.aspx/Master_Timer",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: { MS_LoginName: JSON.stringify(JQLoginName) },
            dataType: "json",
            success: function (response) {
                var ret = response.d.split('*');
                if (ret[1] == 1) {
                    window.open("/LoginNew.aspx", "_self");
                }
                else
                    tid = setTimeout(mycode, ret[0]);
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }

        });

    // repeat myself
}

$(document).ready(function () {

    $("#TxtglobalSearch").hide();
    $("#ImgWelComeDelete").click(function () {
        FunMasterFestivalSessionRemove();
    })
    setTimeout(function () {
        FunMasterFestivalSessionRemove();
    }, 5000);
    $("#MasterBtnLogout").click(function () {
        FunMasterlogOut();
    })
    $("#MasterLBL_greetmsg").click(function () {
        FunMasterlogOut();
    })
    $("#MasterLogoutImgLink").click(function () {
        FunMasterlogOut();
    })
    $('#MasterDDL_Premisis').change(function () {
        var JQSessionCompcode = $(this).find("Option:selected").attr("title");
        var JQSessionCompcodetext = $(this).find("Option:selected").text();
        var JQSessionPremisesId = $(this).find("Option:selected").val();
        FunSessionCreate(JQSessionCompcode, JQSessionCompcodetext, JQSessionPremisesId)
    });
    $("#MasterBtnSave").click(function () {
        FunGenerateNewPassword();
    })
    $("#MasterDivForgetpassword").mouseleave(function () {
        $("#MasterDivForgetpassword").slideUp().css("display", "none");
    })
    $("#Mastertxtpwd2").keyup(Funvalidate);
    $(".MasterLogout").mouseover(function () {
        // $("#MasterMainParent").removeClass("Addmenu-mn");
        $("#validate-status").text('');
        FunProfileDetails();
    });
    $(".MasterLogout").mouseout(function () {
        FunProfileDetailsOut();
    });
    $("#MasterImgExpandMenu").click(function () {
        //     $("#MasterMainParent").removeClass("Addmenu-mn");
        $("#MasterDivImgExpandMenu").slideDown();
    })
    $("#MasterDivImgExpandMenu").mouseleave(function () {
        $("#MasterDivImgExpandMenu").css("display", "none");
    });

    $("#TxtglobalSearch").bind("paste", function (e) {
        $(this).css("width", 200);
    });
    $("#TxtglobalSearch").click(function (e) {
        $(this).css("width", 200);
    });
    $("#TxtglobalSearch").mouseleave(function (e) {
        if ($(this).val().trim() == '') {
            $(this).css("width", 200);

        }
    });
    //$("#TxtglobalSearch").keypress(function (e) {
    //    if (e.which == 13) {
    //        $('#TxtglobalSearch').addClass('loadinggif');
    //        BindGridStyleWise_Master($(this).val(), '', '');
    //    }
    //});


    $('#TxtglobalSearch').bind('keydown', function (e) { //on keydown for all textboxes.
        if (e.keyCode == 13) //if this is enter key.
        {
            $('#TxtglobalSearch').addClass('loadinggif');
            BindGridStyleWise_Master($(this).val(), '', '');
            e.preventDefault();
        }
    });

    $("#TxtglobalSearch").keyup(function (e) {
        if ($('#TxtglobalSearch').val() == '') {
            $("#MasterStyleID").val('');
        }
        else {
            $(this).css("width", 200);
        }
    });
    $("#btnMasterSearchStyle").click(function () {

        var GridJdata = new Array();
        var idDetails = jQuery("#JqGridStyleWise_Master").getDataIDs();

        var Arrindex = 0;
        var AllStyle = "";
        var AllKeyNO = "";
        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = idDetails[j];
            var ch = $('#checkboxFormatterStyleMaster-' + CurrRow).prop('checked');
            if (ch == true) {

                var style = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'StyleID');
                var Key_NUmber = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'Key_NUmber');

                AllStyle += style + ',';
                AllKeyNO += Key_NUmber + ',';
            }
        }

        $("#MasterStyleID").val(AllStyle);
        GlobalMasterSearchByStyle(AllStyle, AllKeyNO);
        FunSaveDefaultStyle(AllStyle, AllKeyNO);
        $("#DivStyle_Master").dialog('close');



    });

    $("#btnMasterAddNotification").click(function () {

        var GridJdata = new Array();
        var idDetails = jQuery("#JqGridStyleWise_Master").getDataIDs();

        var Arrindex = 0;
        var AllStyle = "";
        var AllKeyNO = "";
        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = idDetails[j];
            var ch = $('#checkboxFormatterStyleMaster-' + CurrRow).prop('checked');
            if (ch == true) {

                var style = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'StyleID');
                var Key_NUmber = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'Key_NUmber');

                AllStyle += style + ',';
                AllKeyNO += Key_NUmber + ',';
            }
        }

        NotificationStyle(AllStyle, AllKeyNO);
    });

    $("#txtsearchstyle_Master").keypress(function (e) {
        if (e.which == 13) {
            BindGridStyleWise_Master($("#TxtglobalSearch").val().toString().toUpperCase().trim(), $(this).val().trim(), '');
        }
    });
});
$(document).keyup(function (e) {
    if (e.keyCode == 27) {
        $("#2Div1024").show();
        $("#Mastermainmenu").show();
        $("#ImgCollapseExpand").attr('src', '/images/SortDesc.png');
    }
    else if (e.keyCode == 112) {

        $("#2Div1024").hide();
        $("#Mastermainmenu").hide();
        $("#ImgCollapseExpand").attr('src', '/images/SortAsc.png');
    }
});
function ParentOut(thisvalue, ID) {
    $("#ParentAdd-" + ID + "").removeClass("MainParentAddcss")
}
function ParentOvr(thisvalue, ID) {
    $("#ParentAdd-" + ID + "").addClass("MainParentAddcss")
}

function FunHeaderMainParent() {

    var JQLoginName = $("#MasterLoginName").val()
    $.ajax(
        {
            type: "GET",
            url: "/MainMasterPageJS.aspx/Master_FillMainParent",
            contentType: "application/json; charset=utf-8",
            async: false,
            // headers: { 'Access-Control-Allow-Origin': '*' },
            data: { MS_LoginName: JSON.stringify(JQLoginName) },
            dataType: "json",
            success: function (response) {
                var str = "";
                var id = 0;
                var ClassChange = "";
                var changeWidth = "";
                var Datalength = response.d.length;
                $("#MasterCountMainMenu").val(Datalength);
                var Style = "";
                var Style1 = "";
                var top = "";
                if (($(window).width() < 1024)) {
                    if (Datalength > 8) {
                        Style = 'padding: 4px 29px 7px !important'
                        Style1 = 'margin-top: 26px;'
                        top = "top:22px"
                    }
                }

                $.each(response.d, function () {
                    id++

                    if (this.URL == "") {
                        str += '<li onmouseout="ParentOut(this,' + this.Parent_Id + ')" id="ParentAdd-' + this.Parent_Id + '" onmouseover="ParentOvr(this,' + this.Parent_Id + ')" >';
                        str += '<a style="' + Style + '" href="javascript:void(0)" style="' + changeWidth + '"  class="arrow" onmouseover="FunfillSubParent(' + this.Parent_Id + ')"><i></i>' + this.Menu_Name + '</a>'

                        str += '<ul onmouseout="ParentOut(this,' + this.Parent_Id + ')"  style="z-index: 99999 !important;width: auto !important;border-bottom:3px solid #12A1D1 !important;" id="Ms-HeadParent-' + this.Parent_Id + '" ></ul></li>';
                    }
                    else {
                        str += '<li onmouseout="ParentOut(this,' + this.Parent_Id + ')" id="ParentAdd-' + this.Parent_Id + '" onmouseover="ParentOvr(this,' + this.Parent_Id + ')" >';
                        str += '<a style="' + Style + '" style="' + changeWidth + '"   class="" style="font-size: 10px !important;" href="/' + this.URL + '" ><i></i>' + this.Menu_Name + '</a>'
                        str += '<ul onmouseout="ParentOut(this,' + this.Parent_Id + ')"  style="z-index: 99999 !important;width: auto !important;border-bottom:3px solid #12A1D1 !important;" id="Ms-HeadParent-' + this.Parent_Id + '" ></ul></li>';
                    }

                });

                $('#MasterMainParent').append(str);
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }

        });

}
function FunfillSubParent(JQParentID) {
    // $("#MasterMainParent").addClass("Addmenu-mn");
    FunCheckSession();
    var JQLoginName = $("#MasterLoginName").val()
    $('#Ms-HeadParent-' + JQParentID + '').html('');
    $.ajax(
        {
            type: "GET",
            url: "/MainMasterPageJS.aspx/Master_FillSubParent",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: { MS_ParentID: JSON.stringify(JQParentID), MS_LoginName: JSON.stringify(JQLoginName) },
            dataType: "json",
            success: function (response) {
                var str = "";
                var id = 0;
                var strdiv = "";
                $.each(response.d, function () {
                    id++

                    if (this.URL == 0) {
                        str += '<li class="Subparent1" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + JQParentID + '" />';
                        str += '<a title="' + this.Tooltip + '" onmouseover="FunfillSubChild(this,' + this.Parent_Id
                            + ',event)" class="arrow" style="font-size: 10px !important;" href="javascript:void(0)" >' + this.Menu_Name + '</a>';



                        if (this.Parent_Id == 32)
                            str += '<div class="Hcol-4" id="SubParentChilddd-' + this.Parent_Id + '" style="width:160px;" ></div></li>';
                        else
                            str += '<ul id="SubParentChilddd-' + this.Parent_Id + '" style="min-width: 100;max-width: 270px;border-bottom: 4px solid #12A1D1 !important"></ul></li>';


                        // str += '<ul id="SubParentChilddd-' + this.Parent_Id + '" style="min-width: 100;max-width: 270px;border-bottom: 4px solid #12A1D1 !important"></ul></li>';

                    } else {
                        str += '<li class="Subparent1"><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + JQParentID + '" />';
                        str += '<a title="' + this.Tooltip + '" class="" style="font-size: 10px !important;" href="/' + this.URL + '" >' + this.Menu_Name + '</a></li>';
                    }

                });

                $('#Ms-HeadParent-' + JQParentID + '').append(str);

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function MenuChangeOT() {
    //  $("#MasterMainParent").addClass("Addmenu-mn");
}
function MenuChangeOV() {

}
function PlaceHoldTbl(thiss, e) {
    var parentOffset = $(thiss).parent().offset();
    var relX = e.pageX - parentOffset.left;
    var relY = e.pageY - parentOffset.top;
    if ($(window).width() < 1024) {
        if (relY > 1) {
            //$("#MasterMainParent").removeClass("Addmenu-mn");
        }
    }
}
function FunfillSubChild(thisID, JQParentID, e) {
    var NextDiv = ($(thisID).next('div').attr('id'));
    $('#' + NextDiv).css('display', 'block')

    var mainparentid = $('#mainparentid-' + JQParentID).val();
    $('#SubParentChilddd-' + JQParentID).html('');
    var JQLoginName = $("#MasterLoginName").val()

    $.ajax(
        {
            type: "GET",
            url: MasterMenuURL + "/MainMasterPageJS.aspx/Master_fillSubChild",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: { MS_ParentID: JSON.stringify(JQParentID), MS_LoginName: JSON.stringify(JQLoginName) },
            dataType: "json",
            success: function (response) {
                var str = "";
                var strdiv = "";
                var id = 0;
                var MenuLength = $("#MasterCountMainMenu").val();
                var ClassChange = "Hcol-4";
                var ChangeStyle = "";
                if (MenuLength < 5) {
                    ClassChange = "ChangeLeftHcol-4";
                    ChangeStyle = "margin-top: -15px; margin-right: -15px";

                } else if (MenuLength > 9) {
                    if ($(window).width() < 1024) {
                        ClassChange = "ChangeLeftHcol-4";
                    }
                }

                $.each(response.d, function () {
                    id++
                    if (mainparentid == 41 || (mainparentid == 28 && this.ProdEntry == 1)) {
                        if (this.Parent_Id == 100) {//|| this.Parent_Id == 278

                            strdiv += '<div class="Hcol-4" id="DivbParentChildpPaent-' + this.Parent_Id + '" style="width:160px;' + ChangeStyle + '" ></div>';
                            if (this.URL == 0) {
                                str += '<li class="Subparent2" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />';
                                str += '<a title="' + this.Tooltip + '" style="font-size: 10px !important; " class="arrow" href="javascript:void(0)" onmouseover="EmbfillSubParentChild(this,' + this.Parent_Id + ')"> ' + this.Menu_Name + '</a>';
                                str += '' + strdiv + '</ul></li>'
                            } else {
                                str += '<li  class="Subparent2"><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />';
                                str += '<a title="' + this.Tooltip + '" style="font-size: 10px !important;"  href="/' + this.URL + '" onmouseover="EmbfillSubParentChild(this,' + this.Parent_Id + ')"> ' + this.Menu_Name + '</a></li>'
                            }

                        } else {

                            strdiv += '<div class="' + ClassChange + '" id="DivbParentChildpPaent-' + this.Parent_Id + '" style="" ></div>';
                            if (this.URL == 0) {
                                str += '<li class="Subparent2" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />';
                                str += '<a title="' + this.Tooltip + '" style="font-size: 10px !important; " class="arrow" href="javascript:void(0)" onmouseover="FunfillSubParentChild(this,' + this.Parent_Id + ')"> ' + this.Menu_Name + '</a>';
                                str += '' + strdiv + '</ul></li>'
                            } else {
                                str += '<li  class="Subparent2"><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />';
                                str += '<a title="' + this.Tooltip + '" style="font-size: 10px !important;"  href="/' + this.URL + '" onmouseover="FunfillSubParentChild(this,' + this.Parent_Id + ')"> ' + this.Menu_Name + '</a></li>'
                            }
                        }

                    } else {

                        if (this.URL == 0) {
                            str += '<li class="Subparent2" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />';
                            str += '<a title="' + this.Tooltip + '" style="font-size: 10px !important;" class="arrow" href="javascript:void(0)" onmouseover="FunfillSubParentChild(this,' + this.Parent_Id + ')"> ' + this.Menu_Name + '</a>';
                            str += '<ul id="SubParentChildpPaent-' + this.Parent_Id + '" style="border-bottom: 4px solid #12A1D1 !important;min-width: 100;max-width: 270px;"></ul></li>'
                        } else {
                            str += '<li  class="Subparent2"><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />';
                            str += '<a title="' + this.Tooltip + '" style="font-size: 10px !important;"  href="/' + this.URL + '" onmouseover="FunfillSubParentChild(this,' + this.Parent_Id + ')"> ' + this.Menu_Name + '</a></li>'
                        }
                    }
                });

                $('#SubParentChilddd-' + JQParentID).append(str);


            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function FunfillSubParentChild(thistext, JQParentID) {

    var mainparentid = $('#mainparentid-' + JQParentID).val();
    var JQLoginName = $("#MasterLoginName").val()
    var thistext = $(thistext).attr("href")


    $.ajax(
        {
            type: "GET",
            url: MasterMenuURL + "/MainMasterPageJS.aspx/Master_fillSubParentChild",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: { MS_ParentID: JSON.stringify(JQParentID), MS_LoginName: JSON.stringify(JQLoginName) },
            dataType: "json",
            success: function (response) {
                var str = "";
                var str1 = "";
                var str2 = "";
                var str3 = "";
                var str4 = "";
                var str5 = "";
                var id = 0;
                var groupingDiv = "";
                var Header = "";
                var ORDER = "";
                var RECEIVING = "";
                var REJECT = "";
                var RETURN = "";
                var KAJBUTTON = "";
                var Comparison = "";
                var DISPATCH = "";
                var Datalength = response.d.length;

                var InnerOl = "";
                var ProdEntry = 0;
                var StyleA = "font-size:12px !important;font-weight: normal !important;padding: 2px 3px 0px !important;border-bottom: 0px solid #e4e4e4 !important";
                $.each(response.d, function () {

                    ProdEntry = this.ProdEntry;
                    if (mainparentid == 41) {
                        Comparison += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                            + '<a  id="ThisHeartext-' + this.Parent_Id + '" class="ParentsubHeader" title="' + this.Tooltip + '"  href="/' + this.URL + '" onmouseover="m(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                    }

                    if (mainparentid == 28 && ProdEntry == 1) {

                        if (this.Groupingvalue == 'ORDER') {

                            id = 1
                            Header = '<h4 class="HeaderGrouping"  style="font-size:12px !important;">' + this.Groupingvalue + '</h4>'
                            if (this.URL == 0) {
                                str += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                                    + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '"  class="ParentsubHeader" title="' + this.Tooltip + '"  href="javascript:void(0)" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></ul></li>'
                                ORDER = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol >' + str + '</ol></div>'
                            }
                            else {
                                str += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                                    + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '" class="ParentsubHeader" title="' + this.Tooltip + '" href="/' + this.URL + '" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                                ORDER = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str + '</ol></div>'
                            }

                        }

                        if (this.Groupingvalue == 'RECEIVING' || this.Groupingvalue == 'DISPATCH') {
                            id = 2
                            Header = '<h4 class="HeaderGrouping"  style="font-size:12px !important;">' + this.Groupingvalue + '</h4>'
                            if (this.URL == 0) {
                                str1 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                                    + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '"  class="ParentsubHeader" title="' + this.Tooltip + '" href="javascript:void(0)" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                                RECEIVING = '<div class="col-1"id="Div' + id + '" style="">' + Header + '<ol  >' + str1 + '</ol></div>'
                            } else {
                                str1 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                                    + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '" class="ParentsubHeader" title="' + this.Tooltip + '" href="/' + this.URL + '" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                                RECEIVING = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str1 + '</ol></div>'
                            }

                        }

                        if (this.Groupingvalue == 'REJECT') {
                            id = 3
                            Header = '<h4 class="HeaderGrouping"  style="font-size:12px !important;">' + this.Groupingvalue + '</h4>'
                            if (this.URL == 0) {
                                str2 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                                    + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '"  class="ParentsubHeader" title="' + this.Tooltip + '" href="javascript:void(0)" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                                REJECT = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str2 + '</ol></div>'
                            } else {
                                str2 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                                    + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '" class="ParentsubHeader" title="' + this.Tooltip + '" href="/' + this.URL + '" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                                REJECT = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str2 + '</ol></div>'
                            }
                        }

                        if (this.Groupingvalue == 'RETURN') {
                            id = 4
                            Header = '<h4 class="HeaderGrouping"  style="font-size:12px !important;">' + this.Groupingvalue + '</h4>'
                            if (this.URL == 0) {
                                str3 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                                    + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '"  class="ParentsubHeader" title="' + this.Tooltip + '" href="javascript:void(0)" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                                RETURN = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str3 + '</ol></div>'
                            } else {
                                str3 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                                    + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '" class="ParentsubHeader" title="' + this.Tooltip + '"  href="/' + this.URL + '" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                                RETURN = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str3 + '</ol></div>'
                            }
                        }

                        //if (this.Groupingvalue == 'DISPATCH') {
                        //    id = 5
                        //    Header = '<h4 class="HeaderGrouping"  style="font-size:12px !important;">' + this.Groupingvalue + '</h4>'
                        //    if (this.URL == 0) {
                        //        str4 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                        //            + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '"  class="ParentsubHeader" title="' + this.Tooltip + '" href="javascript:void(0)" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                        //        DISPATCH = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str4 + '</ol></div>'
                        //    } else {
                        //        str4 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                        //            + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '" class="ParentsubHeader" title="' + this.Tooltip + '"  href="/' + this.URL + '" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                        //        DISPATCH = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str4 + '</ol></div>'
                        //    }
                        //}

                    } else {

                        if (this.URL == 0) {
                            str += '<li class="Subparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                                + '<a style="font-size: 10px !important;" class="arrow" title="' + this.Tooltip + '" href="javascript:void(0)" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ')"> ' + this.Menu_Name + '</a><ul id="SubParentChildSubChild-' + this.Parent_Id + '" style="min-width: 100;max-width: 270px;"></ul></li>'
                        } else {
                            str += '<li class="Subparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                                + '<a style="font-size: 10px !important;"  href="/' + this.URL + '" title="' + this.Tooltip + '" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ')"> ' + this.Menu_Name + '</a></li>'
                        }
                    }
                });

                if (mainparentid == 28 && ProdEntry == 1) {

                    $('#DivbParentChildpPaent-' + JQParentID).html('')
                    $('.Hcol-4').css("display", "none");
                    $('.ChangeLeftHcol-4').css("display", "none");
                    $("#DivbParentChildpPaent-" + JQParentID).css("display", "block");
                    $('#DivbParentChildpPaent-' + JQParentID).append(ORDER + RECEIVING + REJECT + RETURN + DISPATCH);

                } else if (mainparentid == 41) {

                    $('#DivbParentChildpPaent-' + JQParentID).css("width", "250px")
                    $('.Hcol-4').css("display", "none");
                    $('.ChangeLeftHcol-4').css("display", "none");
                    $('#DivbParentChildpPaent-' + JQParentID).html('')

                    if (thistext == "javascript:void(0)") {
                        $("#DivbParentChildpPaent-" + JQParentID).css("display", "block");
                        $('#DivbParentChildpPaent-' + JQParentID).append('<div class="col-1"><ol>' + Comparison + '</ol><div>');
                    }
                } else {
                    $('#SubParentChildpPaent-' + JQParentID).html('')
                    $('#SubParentChildpPaent-' + JQParentID).append(str)
                }


            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function EmbfillSubParentChild(thistext, JQParentID) {

    var mainparentid = $('#mainparentid-' + JQParentID).val();
    $('#SubParentChildpPaent-' + JQParentID).html('')
    $('#DivbParentChildpPaent-' + JQParentID).html('')
    $('#SubParentChildSubChild-' + mainparentid).html('');
    var ThisHeartext = $("#ThisHeartext-" + JQParentID + "").text()
    var JQLoginName = $("#MasterLoginName").val()
    $.ajax(
        {
            type: "GET",
            url: MasterMenuURL + "/MainMasterPageJS.aspx/EMBfillSubParentChildParent",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: { MS_ParentID: JSON.stringify(JQParentID), MS_LoginName: JSON.stringify(JQLoginName) },
            dataType: "json",
            success: function (response) {

                var Datalength = response.d.length;
                var CountMainMenu = $("#MasterCountMainMenu").val();
                var InnerOl = "";
                var Style = "";
                var Style1 = "";
                var ClassChange = "SubParentChildParent";
                if (CountMainMenu <= 5) {
                    ClassChange = "SubParentChildParentLeft";
                }
                if (($(window).width() < 1024)) {
                    if (CountMainMenu > 8) {
                        Style1 = 'left:0;margin-left: 113px;'
                    }
                }



                $.each(response.d, function () {
                    InnerOl += '<input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + JQParentID + '" /><li >';
                    InnerOl += '<a style="' + Style + '" id="Embdery-' + this.Parent_Id + '" class="arrowdiv" onmouseover="FunBindSubParentChildParent(this,' + this.Parent_Id + ')" href="javascript:void(0)">' + this.Menu_Name + '</a></li>'

                });

                var SubInnerDivv = "<div class='" + ClassChange + "' id='SubParentChildParent-" + JQParentID + "' Style='" + Style1 + "'></div>";
                $('.Hcol-4').css("display", "none");
                $('.ChangeLeftHcol-4').css("display", "none");
                $("#DivbParentChildpPaent-" + JQParentID).css("display", "block");
                $("#DivbParentChildpPaent-" + JQParentID).css("width", "140px");
                $("#DivbParentChildpPaent-" + JQParentID).css("min-height", "122px");
                $("#DivbParentChildpPaent-" + JQParentID).css("max-height", "500px");
                $("#DivbParentChildpPaent-" + JQParentID).addClass("OLEmbroidery");
                $('#DivbParentChildpPaent-' + JQParentID).append("" + SubInnerDivv + "<ol style='padding-top: 12px;' >" + InnerOl + "</ol>");


            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function FunBindSubParentChildParent(thistext, JQParentID) {

    FunCommonBindParent(thistext, JQParentID)
}
function FunCommonBindParent(thistext, JQParentID) {

    var mainparentid = $('#mainparentid-' + JQParentID).val();
    var JQLoginName = $("#MasterLoginName").val()
    $.ajax(
        {
            type: "GET",
            url: MasterMenuURL + "/MainMasterPageJS.aspx/Master_fillSubParentChildParent",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: { MS_ParentID: JSON.stringify(JQParentID), MS_LoginName: JSON.stringify(JQLoginName) },
            dataType: "json",
            success: function (response) {
                var str = "";
                var str1 = "";
                var str2 = "";
                var str3 = "";
                var str4 = "";
                var str5 = "";
                var id = 0;
                var groupingDiv = "";
                var Header = "";
                var ORDER = "";
                var RECEIVING = "";
                var REJECT = "";
                var RETURN = "";
                var KAJBUTTON = "";
                var Comparison = "";
                var DISPATCH = "";
                var Datalength = response.d.length;

                var StyleA = "font-size:12px !important;font-weight: normal !important;padding: 2px 3px 0px !important;border-bottom: 0px solid #e4e4e4 !important";
                $.each(response.d, function () {

                    if (this.Groupingvalue == 'ORDER') {
                        id = 1
                        Header = '<h4 class="HeaderGrouping"  style="font-size:12px !important;">' + this.Groupingvalue + '</h4>'
                        if (this.URL == 0) {
                            str += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                                + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '"  class="ParentsubHeader" title="' + this.Tooltip + '"  href="javascript:void(0)" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></ul></li>'
                            ORDER = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str + '</ol></div>'
                        } else {
                            str += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                                + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '" class="ParentsubHeader" title="' + this.Tooltip + '" href="/' + this.URL + '" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                            ORDER = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str + '</ol></div>'
                        }
                    }
                    if (this.Groupingvalue == 'RECEIVING') {
                        id = 2
                        Header = '<h4 class="HeaderGrouping"  style="font-size:12px !important;">' + this.Groupingvalue + '</h4>'
                        if (this.URL == 0) {
                            str1 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                                + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '"  class="ParentsubHeader" title="' + this.Tooltip + '" href="javascript:void(0)" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                            RECEIVING = '<div class="col-1"id="Div' + id + '" style="">' + Header + '<ol  >' + str1 + '</ol></div>'
                        } else {
                            str1 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                                + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '" class="ParentsubHeader" title="' + this.Tooltip + '" href="/' + this.URL + '" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                            RECEIVING = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str1 + '</ol></div>'
                        }

                    }
                    if (this.Groupingvalue == 'REJECT') {
                        id = 3
                        Header = '<h4 class="HeaderGrouping"  style="font-size:12px !important;">' + this.Groupingvalue + '</h4>'
                        if (this.URL == 0) {
                            str2 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                                + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '"  class="ParentsubHeader" title="' + this.Tooltip + '" href="javascript:void(0)" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                            REJECT = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str2 + '</ol></div>'
                        } else {
                            str2 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                                + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '" class="ParentsubHeader" title="' + this.Tooltip + '" href="/' + this.URL + '" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                            REJECT = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str2 + '</ol></div>'
                        }
                    }

                    if (this.Groupingvalue == 'RETURN') {
                        id = 4
                        Header = '<h4 class="HeaderGrouping"  style="font-size:12px !important;">' + this.Groupingvalue + '</h4>'
                        if (this.URL == 0) {
                            str3 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                                + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '"  class="ParentsubHeader" title="' + this.Tooltip + '" href="javascript:void(0)" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                            RETURN = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str3 + '</ol></div>'
                        } else {
                            str3 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                                + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '" class="ParentsubHeader" title="' + this.Tooltip + '"  href="/' + this.URL + '" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                            RETURN = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str3 + '</ol></div>'
                        }
                    }

                    if (this.Groupingvalue == 'DISPATCH') {
                        id = 5
                        Header = '<h4 class="HeaderGrouping"  style="font-size:12px !important;">' + this.Groupingvalue + '</h4>'
                        if (this.URL == 0) {
                            str4 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                                + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '"  class="ParentsubHeader" title="' + this.Tooltip + '" href="javascript:void(0)" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                            DISPATCH = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str4 + '</ol></div>'
                        } else {
                            str4 += '<li class="liSubparent3" ><input type="hidden" id="mainparentid-' + this.Parent_Id + '" value="' + mainparentid + '" />'
                                + '<a style="' + StyleA + '" id="ThisHeartext-' + this.Parent_Id + '" class="ParentsubHeader" title="' + this.Tooltip + '"  href="/' + this.URL + '" onmouseover="fillSubParentChildParent(this,' + this.Parent_Id + ',0)"> ' + this.Menu_Name + '</a></li>'
                            DISPATCH = '<div class="col-1" id="Div' + id + '" style="">' + Header + '<ol  >' + str4 + '</ol></div>'
                        }
                    }


                });
                $('.ChangeLeftHcol-4').css("display", "none");
                $('#SubParentChildParent-' + mainparentid).html('')
                $("#SubParentChildParent-" + mainparentid).css("display", "block");
                $("#SubParentChildParent-" + mainparentid).css("width", (200 * Datalength).toString() + "px");
                $("#SubParentChildParent-" + mainparentid).css("min-height", "260px");
                // $("#SubParentChildParent-" + mainparentid).css("max-height", "124px");
                $('#SubParentChildParent-' + mainparentid).append(ORDER + RECEIVING + REJECT + RETURN + DISPATCH);

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function FunFillPREMISES(JQCompanyID) {
    $('#MasterDDL_Premisis').find('option').remove();
    $.ajax(
        {
            type: "GET",
            url: MasterMenuURL + "/MainMasterPageJS.aspx/Master_FillPREMISES",
            contentType: "application/json; charset=utf-8",
            data: { Cs_premisesid: JSON.stringify(JQCompanyID) },
            dataType: "json",
            async: false,
            success: function (response) {
                $.each(response.d, function () {
                    $('#MasterDDL_Premisis').append($("<option title=" + this.CompCode + " ></option>").attr("value", this.ID).text(this.value));
                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function FunMasterlogOut() {
    //localStorage.clear();
    localStorage.removeItem('ColorObject'); 
    localStorage.removeItem('PrintObject'); 
    $.ajax(
        {
            type: "GET",
            url: MasterMenuURL + "/MainMasterPageJS.aspx/logOut",
            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            async: false,
            success: function (response) {
                
                window.open(response.d, "_self");
                //window.location.replace("http://" + response.d + "/LoginNew.aspx");
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function FunSessionCreate(JQSessionCompcode, JQSessionCompcodetext, JQSessionPremisesId) {

    var UserProfile = $("#MasterUserProfile").val();

    $.ajax(
        {
            type: "GET",
            url: MasterMenuURL + "/MainMasterPageJS.aspx/SessionCompcode",
            contentType: "application/json; charset=utf-8",
            data: {
                SessionCompcode: JSON.stringify(JQSessionCompcode), SessionCompcodetext: JSON.stringify(JQSessionCompcodetext)
                , jSessionPremisesId: JSON.stringify(JQSessionPremisesId), UserProfile: JSON.stringify(UserProfile)
            },
            dataType: "json",
            async: false,
            success: function (response) {
                location.reload();
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}
//function FunCheckSession() {

//    var JQLoginName = $("#MasterLoginName").val()
//    var JUID = $("#MasterUID").val();
//    var JUserProfile = $("#MasterUserProfile").val()
//    var JmFlag = $("#MastermFlag").val()
//    var JPremisesR = $("#MasterPremisesR").val()
//    var JCookieConnection = $("#MasterCookieConnection").val()
//    var JCompanyName = $("#MasterCompanyName").val()
//    var JCompanyID = $("#MasterCompanyID").val()
//    var JCompanyUnit = $("#MasterCompanyUnit").val()
//    var JPrmisesID = $("#MasterPrmisesID").val()
//    var UserGroupPremises = $("#MasterGroupPremises").val();

//    return $.ajax(
//  {
//      type: "GET",
//      url: "/MainMasterPageJS.aspx/CountSession",
//      contentType: "application/json; charset=utf-8",
//      data: {
//          UID: JSON.stringify(JUID), MS_LoginName: JSON.stringify(JQLoginName), UserProfile: JSON.stringify(JUserProfile), mFlag: JSON.stringify(JmFlag)
//          , PremisesR: JSON.stringify(JPremisesR), CookieConnection: JSON.stringify(JCookieConnection), CompanyName: JSON.stringify(JCompanyName)
//          , CompanyID: JSON.stringify(JCompanyID), CompanyUnit: JSON.stringify(JCompanyUnit), PrmisesID: JSON.stringify(JPrmisesID), UserGroupPremises: JSON.stringify(UserGroupPremises)
//      },
//      dataType: "json",
//      async: false,
//      success: function (response) {

//          if (response.d == 0) {
//              alert("Session Expired.Please Re-Login ...");
//              //   logOut();
//          }
//      },
//      failure: function (errMsg) {
//          $('#errorMessage').text(errMsg);
//      }
//  }).responseText;
//}

function FunCheckSession() {

    var JQLoginName = $("#MasterLoginName").val()
    var JUID = $("#MasterUID").val();
    var JUserProfile = $("#MasterUserProfile").val()
    var JmFlag = $("#MastermFlag").val()
    var JPremisesR = $("#MasterPremisesR").val()
    var JCookieConnection = $("#MasterCookieConnection").val()
    var JCompanyName = $("#MasterCompanyName").val()
    var JCompanyID = $("#MasterCompanyID").val()
    var JCompanyUnit = $("#MasterCompanyUnit").val()
    var JPrmisesID = $("#MasterPrmisesID").val()
    var UserGroupPremises = $("#MasterGroupPremises").val();

    return $.ajax(
        {
            type: "GET",
            url: MasterMenuURL + "/MainMasterPageJS.aspx/CountSession",
            contentType: "application/json; charset=utf-8",
            data: {
                UID: JSON.stringify(JUID), MS_LoginName: JSON.stringify(JQLoginName), UserProfile: JSON.stringify(JUserProfile), mFlag: JSON.stringify(JmFlag)
                , PremisesR: JSON.stringify(JPremisesR), CookieConnection: JSON.stringify(JCookieConnection), CompanyName: JSON.stringify(JCompanyName)
                , CompanyID: JSON.stringify(JCompanyID), CompanyUnit: JSON.stringify(JCompanyUnit), PrmisesID: JSON.stringify(JPrmisesID), UserGroupPremises: JSON.stringify(UserGroupPremises)
            },
            dataType: "json",
            async: false,
            success: function (response) {
                var RetData = response.d;
                var ArrVal = RetData.split('$');
                if (ArrVal[0] == 0) {
                    alert("Session Expired.Please Re-Login ...");
                    //   logOut();
                }
                else {
                    var PremisesId = $('#MasterDDL_Premisis').find('option:selected').val();
                    //$('#MasterDDL_Premisis').val(ArrVal[1]).find('option:selected');
                    if (PremisesId != ArrVal[1] || JQLoginName != ArrVal[2]) {
                        location.reload();
                    }


                }

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        }).responseText;
}

function FunGenerateNewPassword() {
    var OldPwd = $("#MastertxtOldpwd").val();
    if (OldPwd == "") {
        $("#validate-status").text("Please Enter Old Password");
        return;
    }
    var txtpwd = $("#Mastertxtpwd1").val();

    if (txtpwd == "") {
        $("#validate-status").text("Please Enter Password");
        return;
    }
    var txtpwd = $("#Mastertxtpwd2").val();
    if (txtpwd == "") {
        $("#validate-status").text("Enter Confirm Password");
        return;
    }

    $.ajax({
        type: 'POST',
        url: MasterMenuURL + "/MainMasterPageJS.aspx/ForgetPassword",
        data: "{Pass:" + JSON.stringify(txtpwd) + ",OldPwd:" + JSON.stringify(OldPwd) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            if (parseInt(r.d) > 0) {
                alert("Password changed Successfully !")
            } else {
                alert("Password doesn't match! ")
            }
        }
    });
}
function FunMasterForgetPassword() {
    $("#MasterDivForgetpassword").slideDown().css("display", "block");
    $("#Mastertxtpwd1").val('');
    $("#Mastertxtpwd2").val('');
    $("#MastertxtOldpwd").val('');
}
function Funvalidate() {

    var password1 = $("#Mastertxtpwd1").val();
    var password2 = $("#Mastertxtpwd2").val();
    if (password1 == password2) {
        $("#validate-status").text("valid");
    }
    else {
        $("#validate-status").text("invalid");
    }
}
function FunProfileDetails() {
    $("#UserProfile-content").css('display', 'block')
}
function FunProfileDetailsOut() {
    $("#UserProfile-content").css('display', 'none')
}
function FunMasterFestivalSessionRemove() {
    $.ajax(
        {
            type: "GET",
            url: MasterMenuURL + "/MainMasterPageJS.aspx/FestivalSessionRemove",
            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            async: false,
            success: function (response) {
                if (response.d == "0") {

                    $('#MainImgWelCome').hide("explode");
                    $("#DivWelComeFestival").css("display", "none");
                }
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
/////
function MasterMenuImg1() {
    var url = "http://192.168.41.4:89/DirectLogin.aspx";
    window.open(url, '_blank');
}
function MasterMenuImg2() {
    var url = "http://192.168.41.19:92/DirectLogin.aspx";
    window.open(url, '_blank');
}
function MasterMenuImg3() {
    var url = "http://192.168.41.19:96/DirectLogin.aspx";
    window.open(url, '_blank');
}
function MasterMenuImg4() {
    var url = "http://192.168.41.19:85/DirectLogin.aspx";
    window.open(url, '_blank');
}
function MasterMenuImg5() {
    var url = "http://192.168.41.19:90/DirectLogin.aspx";
    window.open(url, '_blank');
}
function GlobalSearch() {
    alert('Search')
}

function ClickExpand() {
    if ($("#2Div1024").is(":visible")) {
        //  $("#ImgCollapseExpand").show();
        $("#2Div1024").hide();
        $("#Mastermainmenu").hide();
        $("#ImgCollapseExpand").attr('src', '/images/SortAsc.png');
    }
    else {
        //  $("#ImgCollapseExpand").hide();
        $("#2Div1024").show();
        $("#Mastermainmenu").show();
        $("#ImgCollapseExpand").attr('src', '/images/SortDesc.png');
    }
}

function BindGridStyleWise_Master(StyleID, CStyle, Fabric) {

    var JUID = $("#MasterUID").val();

    $('#JqGridStyleWise_Master').jqGrid('GridUnload');
    $("#JqGridStyleWise_Master").jqGrid({
        url: "/MainMasterPageJS.aspx/GridStyle",
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { StyleID: StyleID.trim(), CustomStyle: CStyle.trim(), Fabric: Fabric.trim(), UserId: JUID },
        colNames: ['', 'Premises', 'Key Number', 'Style',
            'Buyer/Marchent', 'Brand', 'Description', 'Order Date', 'Order<br/> Qty', 'Shipped<br/> Qty', 'Shipped<br/> Date', 'Shipped<br/> Status', '', '', '', '', 'Fabric'],
        colModel: [
            { name: 'Check_Box', index: 'Check_Box', editable: false, index: 'Check_Box', width: 20, align: 'center', resizable: false, edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }, formatter: checkboxFormatterStyle, sortable: false, search: false },
            { name: 'Premises', index: 'Premises', align: 'left', width: 60, search: false },
            { name: 'Key_NUmber', index: 'Key_NUmber', align: 'left', width: 70, search: false },
            { name: 'StyleIMG', index: 'StyleIMG', align: 'left', width: 80, search: false, formatter: DlinkStyle },
            { name: 'BuyerName', index: 'BuyerName', align: 'left', width: 120, search: false },
            { name: 'BrandName', index: 'BrandName', align: 'left', width: 60, search: false },
            { name: 'DESCRIPTION', index: 'DESCRIPTION', align: 'left', width: 60, search: false },
            { name: 'ORDER_DATE', index: 'ORDER_DATE', align: 'left', width: 80, search: false },
            { name: 'OrderQty', index: 'OrderQty', align: 'right', width: 60, search: false },
            { name: 'ShippedQty', index: 'ShippedQty', align: 'right', width: 60, search: false },
            { name: 'Final_Ship_Date', index: 'Final_Ship_Date', align: 'left', width: 60, search: false },
            { name: 'ShippedStatus', index: 'ShippedStatus', align: 'left', width: 60, search: false },

            //HiddenField
            { name: 'is_Checked', index: 'is_Checked', align: 'left', hidden: true },
            { name: 'StyleID', index: 'StyleID', align: 'left', hidden: true },
            { name: 'BuyerID', index: 'BuyerID', align: 'left', hidden: true },
            { name: 'StyleNO', index: 'StyleNO', align: 'left', width: 80, search: false, hidden: true },
            { name: 'Item', index: 'Item', align: 'left', width: 40, search: false, formatter: ChallFrr },
        ],
        pager: '#JqGridStyleWisePagging_Master',
        height: 330,
        width: 950,
        rowNum: 50,
        rowList: [30, 60, 90, 100, 130, 160, 190, 200],
        sortorder: 'desc',
        cellsubmit: 'clientArray',
        editurl: 'clientArray',
        edittext: 'Edit',
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        multiselect: false,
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
                    $('#TxtglobalSearch').removeClass('loadinggif');
                    if ($("#JqGridStyleWise_Master").getDataIDs().length >= 1) {
                        SearchPopupStyle();

                    }

                }
            }
        },



    });
    //$("#JqGridStyleWise_Master").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, });
}

function DlinkStyle(cellvalue, options, rowObject) {

    return "<a style='display:none' id='ImageID-" + rowObject.StyleID + "' href='/ExportOrder/Search/ImageHander.ashx?StyleID=" + rowObject.StyleID + "'></a><a onmouseover='MouseOver(" + rowObject.StyleID + ",event)' onmouseout='MouseOut(" + rowObject.StyleID + ",event)' href='javascript:void(0)'><u>" + rowObject.StyleNO + "</u><a>";

    //   return "<a onmouseover='MouseOver(" + rowObject.StyleID + ",event)' onmouseout='MouseOut(" + rowObject.StyleID + ",event)' href='javascript:void(0)'>" + rowObject.StyleNO + "<a>";

    //return '<a href="javascript:void(0);" id="lnkChallan' + options.rowId + '" onClick="OpenFabric(\'' + rowObject.Key_NUmber + '\')"> <u> ' + rowObject.Item + ' </u> </a>';
}

function MouseOut(id) {

    $("#Master_ImageHandle").fadeOut("slow")
}

function OpenImage(id) {
    // var src = $('#Scontent-' + id).attr('src');
    var src = $('#ImageID-' + id).attr('href');
    window.open(src, 'popup_window', 'width=600,height=500,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    $("#ImageHandle").fadeOut("slow")
    return;
}


function MouseOver(id, e) {
    $("#Master_ImageHandle").empty();
    var src = $('#ImageID-' + id).attr('href');
    $("#Master_ImageHandle").append("<div align='center' style='background-color: white; position:absolute' id='DivShow' class='image-cropper1'>"
        + "<a onclick='OpenImage(" + id + ")' href='javascript:void(0)'><img id='Scontent-" + id + "' align='center'  src='" + src + "' style='max-width:200px;max-height:200px;' class='rounded1' /></a></div>")
    var o = {
        left: e.pageX + 10,
        top: e.pageY - 10,

    };
    $("#Master_ImageHandle").fadeIn("slow").offset(o);
}

function ChallFrr(cellvalue, options, rowObject) {
    if (rowObject.Item === undefined || rowObject.Item === 'NULL' || rowObject.Item === null || rowObject.Item == "&nbsp;" || rowObject.Item == " ") {
        return '';
    }
    else
        return '<a href="javascript:void(0);" id="lnkChallan' + options.rowId + '" onClick="OpenFabric(\'' + rowObject.Key_NUmber + '\')"> <u> ' + rowObject.Item + ' </u> </a>';
}
function OpenFabric(KeyNo) {
    var page = "";
    page = "/TandAapproval/FabricPop.aspx?Key=" + KeyNo + "&Key1=F";
    $('<div></div>')
        .html('<iframe style="border: 0px; " src="' + page + '" width="750px" height="550px"></iframe>')
        .dialog({
            title: "Fabric Details..",
            autoOpen: true,
            modal: true,
            resizable: true,
            //show: 'blind',
            //hide: 'blind',
            height: 600,
            width: 780,
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
}
function checkboxFormatterStyle(cellvalue, options, rowObject) {
    return '<input type="checkbox" id="checkboxFormatterStyleMaster-' + options.rowId + '" > ';
}
function SearchPopupStyle() {
    $("#DivStyle_Master").dialog({
        title: "Search  Style..",
        width: 1000,
        height: 500,
        resizable: false,
        modal: true,
        autoOpen: true,
        position: ['center', 'center'],
        //   show: 'blind',
        //  hide: 'blind',
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

    //var $dialog = parent.$('<div></div>')
    //           .html('<iframe style="border: 0px; " src="' + URL + '" width="100%" height="100%"></iframe>')
    //           .dialog({
    //               autoOpen: false,
    //               modal: true,
    //               //show: 'blind',
    //               //hide: 'blind',
    //               height: height,
    //               width: width,
    //               title: ""
    //           });
    //  $dialog.dialog('open');


    return false;
};

function FunSaveDefaultStyle(Styles, Key_Numbers) {
    var MasterLoginName = $("#MasterLoginName").val();

    $.ajax({
        type: 'POST',
        url: MasterMenuURL + "/MainMasterPageJS.aspx/SaveDefaultStyle",
        data: "{Styles:" + JSON.stringify(Styles) + ",Key_Numbers:" + JSON.stringify(Key_Numbers) + ",MasterLoginName:" + JSON.stringify(MasterLoginName) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {

        }
    });
}

function NotificationStyle(Styles, Key_Numbers) {

    $.ajax({
        type: 'POST',
        url: MasterMenuURL + "/MainMasterPageJS.aspx/NotificationStyle",
        data: "{Styles:" + JSON.stringify(Styles) + ",Key_Number:" + JSON.stringify(Key_Numbers) + " }",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            alert("Saved")
        }
    });
}




function setHtmlcontentSession() {
    var htmlContent = $('#dv_ReportPrint').html();

    $.ajax({
        type: 'POST',
        url: MasterMenuURL + "/MainMasterPageJS.aspx/SessionHtmlReport",
        data: JSON.stringify({ htmlContent: htmlContent }),
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function () {
            window.open("/Utils/SendMail", "popupWindow", "width=900, height=700, scrollbars=yes");
        },
        error: function (xhr, status, error) {
            console.error('AJAX error:', error);
        }
    });
}

