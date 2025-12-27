var URL = "LoginNew.aspx";
var tester = $('#wrapper');
var checkUser = "";
$(document).ready(function () {

    $("#txtusername").val("");
    $("#txtusername").blur(function () {
        if ($(this).val() == "")
            return;
        checkUser = GetCompany_Permisses();
    });

    $("#txtusername").keyup(function (e) {
        if (checkUser.indexOf('?') !== -1)
            return;
        if (e.keyCode == 13) {
            CallSubmit();
        }
    //    if (e.keyCode == 50) {
      //      $("#txtusername").val($("#txtusername").val() + "richagroup.com")
      //  }
    });
    $("#txtpassword").keyup(function (e) {
        if (checkUser.indexOf('?') !== -1)
            return;
        if (e.keyCode == 13) {
            CallSubmit();
        }
    });
    $("#btnlogin").click(function () {
        CallSubmit();
        // $("#login").hide();
        //CallSubmit();

    });

    $("#DllPremises").live('keypress', function (e) {
        Login();
    });

    $("#DllPremises").keyup(function (e) {
        if (e.keyCode == 13) {
            var DllPremises = $('#DllPremises').find("option:selected");
            var SelDllPremises = DllPremises.val();
            BindCompanyName(SelDllPremises);
            Login();
        }
    });

    $("#btnOK").click(function () {
        // $("#Confirmdialog").dialog("open");
        Login();
    });
    $("#DllPremises").change(function () {



    });
    //$("#lblCompanyname").blink();
    $("#Confirmdialog").dialog({
        autoOpen: false,
        modal: true,
        draggable: false,
        resizable: false,
        position: ['center', 'center'],
        show: 'blind',
        hide: 'blind',
        //  width: 400,

        buttons: {
            "Confirm": function () {
                //CreateNewStyle();

            },
            "Cancel": function () {
                $("#Confirmdialog").dialog("close");
            }
        }
    });


    $('#TxtNewPasswd').keyup(function () {
        if ($('#TxtReNewPasswd').val().trim() != '') {
            if ($('#TxtReNewPasswd').val().trim() != $('#TxtNewPasswd').val().trim()) {
                $('#lblValidatemsg').text('Password does not match !');
            }
            else {
                $('#lblValidatemsg').text('');
            }
        }


    });

    $('#TxtReNewPasswd').keyup(function () {
        if ($('#TxtReNewPasswd').val().trim() != '') {
            if ($('#TxtReNewPasswd').val().trim() != $('#TxtNewPasswd').val().trim()) {
                $('#lblValidatemsg').text('Password does not match !');
            }
            else {
                $('#lblValidatemsg').text('');
            }
        }
    });

    $("#btnSave").click(function () {

        var Username = $("#txtusername").val();
        var MobileNo = $("#txtMobileNo").val();
        if (MobileNo.length < 10) {
            alert("Incorrect Mobile No.");
            return false;
        }

        $.ajax(
        {
            type: "GET",
            url: URL + "/Btn_UpdateProfile",
            contentType: "application/json; charset=utf-8",
            data: { Username: JSON.stringify(Username), MobileNo: JSON.stringify(MobileNo) },
            dataType: "json",
            success: function (response) {
                GetDefaultpagePermission();
            },
            failure: function (errMsg) {
                // $('#errorMessage').text(errMsg);
            }

        })

    });

});
function BindPremises() {

    var Username = $("#txtusername").val();
    Username = "'" + Username + "'";
    $('#DllPremises').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindPremise",
        contentType: "application/json; charset=utf-8",
        data: { Username: Username, },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                if (this.LastActive == "1")
                    $('#DllPremises').append($("<option selected='selected' ></option>").attr("value", this.Comp_Code).text(this.Premises));
                else
                    $('#DllPremises').append($("<option></option>").attr("value", this.Comp_Code).text(this.Premises));
            });

            var DllPremises = $('#DllPremises option:selected').val();
            BindCompanyName(DllPremises)
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function GetCompany_Permisses() {
    var Username = $("#txtusername").val();
    Username = "'" + Username + "'";
    return $.ajax(
    {
        type: "GET",
        url: URL + "/GetCompany_Permisses",
        contentType: "application/json; charset=utf-8",
        data: { UserID: Username, },
        dataType: "json",
        async: false,
        success: function (response) {
            var ArrRet = (response.d).split('#');

            var user_lock = ArrRet[0];

            if (user_lock != "??") {
                if (user_lock == "L") {
                    $("#txtusername").val('');
                    $("#txtusername").focus();
                    $("#txtpassword").val("");
                    alert("Your Account is Disabled! Contact Admin");
                    return false;
                }
                else if (user_lock == 1) {
                    $("#txtusername").val('');
                    $("#txtusername").focus();
                    $("#txtpassword").val("");
                    alert("Your Account has been locked.");

                    return false;
                }
                else {
                    if (ArrRet[1].trim() == '' || ArrRet[2] == "1") {

                        if (ArrRet[2] == "1") {
                            alert("Your Password Has Been Expired");
                        }

                        OpenChangePdwd(ArrRet[1], 1);
                    }


                    BindPremises();
                    $("#txtpassword").val("");
                }
            }
            else {
                alert("Invalid user Name !");
                $("#txtpassword").val("");
                return false;
            }
        },
        failure: function (errMsg) {
            alert("Your Account has been locked.")
            //$('#errorMessage').text(errMsg);
        }
    }).responseText;
}

function GetDefaultpagePermission() {

    var Username = $("#txtusername").val();
    Username = "'" + Username + "'";
    var Password = $("#txtpassword").val();
    Password = "'" + Password + "'";
    $.ajax(
    {
        type: "GET",
        url: URL + "/GetDefaultpagePermission",
        contentType: "application/json; charset=utf-8",
        data: { LoginName: Username, Pwd: Password },
        dataType: "json",
        success: function (response) {
            $("select #DllPremises").prop('selectedIndex', 1);

            if (response.d == 0) {
                alert("User Name or Password incorrect !");
                $("#txtpassword").val("");
                $("#txtusername").val("");
                return false;
            } else if (response.d == 2) {
                alert("Authentication failed ! Please contact with administrator");
            }
            else {
                if (response.d == 5)
                    OpenProfileDialog();
                else {
                    if ($("#DllPremises option").length === 1) {
                        Login();
                    }
                    else {
                        OpenPremisesDialog();
                        // ShowUpdatePanel();
                    }
                }
            }
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    }).responseText;

}

function Login() {
    var Username = $("#txtusername").val();
    var txtpassword = $("#txtpassword").val();

    var DllPremises = $('#DllPremises').find("option:selected");
    var SelDllPremises = DllPremises.val();

    Username = "'" + Username + "'";
    txtpassword = "'" + txtpassword + "'";
    SelDllPremises = "'" + SelDllPremises + "'";

    $.ajax(
    {
        type: "GET",
        url: URL + "/Btn_Login",
        contentType: "application/json; charset=utf-8",
        data: { Username: Username, PremisesId: SelDllPremises, Password: txtpassword },
        dataType: "json",
        success: function (response) {
            // $.each(response.d, function () {
            var dtCheck = response.d

            if (dtCheck == 0) {
                alert("Invalid Login Details!")
                $("#btnlogin").show();
                return false;
            }
            else if (dtCheck == 1) {
                alert("Your last login session was terminated incorrectly or is currently active. Please wait for the session out time or contact EDP !")
            }
            else if (dtCheck == 2) {
                alert("Your Password Has Been Expired");
            }
            else if (dtCheck == 3) {
                alert("Same User ID logged in another system. please logout first.");
            }
                //else if (dtCheck == null || dtCheck == "") {
                //    if ($("#txtusername").val() == "AJAYGUPTA") {
                //        window.location.href = 'DashBoard.aspx';
                //    }
                //    else {
                //        window.location.href = 'TandAapproval/buyerwise-performance.aspx?id=1';
                //        // window.location.href = 'TandAapproval/BuyerWise_Performance.aspx?id=3';
                //    }
                //}
                //else if ($("#txtusername").val().toUpperCase() == "AJAYGUPTA") {
                //    window.location.href = 'DashBoard.aspx';
                //}

            else {
                // window.location.href = 'TandAapproval/BuyerWise_Performance.aspx?id=3';
                window.location.href = response.d;
            }


        },
        failure: function (errMsg) {
            // $('#errorMessage').text(errMsg);
        }

    })
}

function BindCompanyName(DllPremises) {
    DllPremises = "'" + DllPremises + "'";
    $.ajax(
    {
        type: "GET",
        url: URL + "/GetCompanyByPremisesId",
        contentType: "application/json; charset=utf-8",
        data: { premisesId: DllPremises, },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                // alert(this.CompanyName)
                $("#lblCompanyname").text(this.CompanyName);
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}
(function ($) {
    $.fn.blink = function (options) {
        var defaults = {
            delay: 500
        };
        var options = $.extend(defaults, options);

        return this.each(function () {
            var obj = $(this);
            setInterval(function () {
                if ($(obj).css("visibility") == "visible") {
                    $(obj).css('visibility', 'hidden');
                }
                else {
                    $(obj).css('visibility', 'visible');
                }
            }, options.delay);
        });
    }
}(jQuery))
function CallSubmit() {

    var Check = GetDefaultpagePermission();

    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;


    var SelDllPremises = $('#DllPremises')
    var DllPremises = $(SelDllPremises).find("option").length
    if (DllPremises == "") {
        alert("Please Select Premises");
        return false;
    }
    var password = $("#txtpassword").val();
    if (password == "") {
        alert("Please Enter Password")
        return false;
    }

}
function OpenPremisesDialog() {
    $("#DVPremises").dialog({
        resizable: false,
        modal: true,
        width: 337,
        height: 130,
        autoOpen: false,
        //position: [539, 210]
    });
    $(".ui-dialog-titlebar").hide();
    $('#DVPremises').dialog('open');
    return false;
}

function OpenProfileDialog() {
    $("#DVProfile").dialog({
        resizable: false,
        modal: true,
        width: 337,
        height: 130,
        autoOpen: false,
        position: [539, 210]
    });
    $(".ui-dialog-titlebar").hide();
    $('#DVProfile').dialog('open');
    return false;
}

function restrictInput(myfield, e) {
    if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57) || $(myfield).val().indexOf('.') != -1) {
        //display error message
        $("#errmsg").html("Digits Only").show().fadeOut("slow");
        return false;
    }
}

function ShowUpdatePanel() {
    $.blockUI({
        //  message: '<img src="../../../images/332.GIF" alt="gif"/>',
        //message: 'Please wait...',
        message: '',
        css: {
            border: 'none',
            padding: '15px',
            backgroundColor: '#000',
            '-webkit-border-radius': '10px',
            '-moz-border-radius': '10px',
            opacity: .5,
            color: '#fff',
            theme: true,
            baseZ: 2000

        }
    });
    //    setTimeout($.unblockUI, 8000);
}
function CConfirmDefaultPassword() {

    var Username = $("#txtusername").val();

    var DllPremises = $('#DllPremises').find("option:selected");
    var SelDllPremises = DllPremises.val();


    $("#Confirmdialog").dialog("close");

    $.ajax({
        type: 'POST',
        url: URL + "/UpdateDefaultPage",

        data: "{Compcode:" + JSON.stringify(SelDllPremises) + ",Login:" + JSON.stringify(Username) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {


        }
    });

}
function OpenChangePdwd(OldPwd, Type) {
    $('#TxtUserId').val($('#txtusername').val());

    if (Type == 0) {
        $('#TxtUserId').prop('disabled', false);
    } else {
        $('#TxtUserId').prop('disabled', true);
    }

    $("#DvDialogChngPwd").dialog({
        autoOpen: true,
        modal: true,
        draggable: false,
        resizable: false,
        position: ['center', 'center'],
        show: 'blind',
        hide: 'blind',
        title: 'Change Password ...',
        buttons: {
            "Confirm": function () {
                if ($('#TxtUserId').val().trim() == '') {
                    $('#lblValidatemsg').text('User Id can`t be blank !');
                    return;
                }

                if ($('#TxtNewPasswd').val().trim() == OldPwd) {
                    $('#lblValidatemsg').text("Old and New Password can't be same !");
                    return;
                }

                if ($('#TxtNewPasswd').val() != '' && $('#TxtReNewPasswd').val()) {
                    if ($('#TxtNewPasswd').val() == $('#TxtReNewPasswd').val()) {
                        ValidateUpdatePassword($('#TxtUserId').val(), OldPwd, $('#TxtReNewPasswd').val());
                    }
                    else {
                        $('#lblValidatemsg').text('Password does not match !');
                    }
                }
                else {
                    $('#lblValidatemsg').text('Password can`t be blank !');
                }

            },
            "Cancel": function () {
                $(this).dialog("close");
            }
        }
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "16px").css("font-family", "Calibri").css("font-weight", "bold");
}
function ValidateUpdatePassword(UserName, Oldpwd, NewPwd) {

    $.ajax({
        type: 'POST',
        url: URL + "/ChangePassword",

        data: "{UserName:" + JSON.stringify(UserName) + ",Oldpwd:" + JSON.stringify(Oldpwd) + ",NewPwd:" + JSON.stringify(NewPwd) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',

        success: function (r) {
            if (parseInt(r.d) > 0) {
                $('#lblValidatemsg').text('Password changed successfully !');
                $("#DvDialogChngPwd").dialog("close");
            }
            else {
                $('#lblValidatemsg').text('Something wrong ! Please contact to admin');
            }

        }
    });

}