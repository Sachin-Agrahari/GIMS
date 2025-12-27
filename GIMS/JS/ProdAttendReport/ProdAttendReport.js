var URL = "ProdAttendReport.aspx";
var CheckHoverPremisesEvent = 0;
var CheckHoverBuyerEvent = 0;
var RefreshGrid = 0;

var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;

$(document).ready(function () {

    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
    });
    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");
    });

    //$('#DDLPremises').on('select', function (event) {
    //    BindBuyer();
    //});

    $("#PremisesSelAll").change(function () {
        CheckedAllPremises();
    });

    $("#BtnExecute").click(function () {
        BindReport(0, '');
    });

    $("#BtnConfirm").click(function () {
        BindReport(2, '');
    });

    $("#BtnRefresh").click(function () {
        BindReport(2, '');
    });

    $("#btnlogin").click(function () {

        var UserName = $("#txtusername").val();
        var Pass = $("#txtpassword").val();
        $.ajax(
       {
           type: "GET",
           url: URL + "/Login",
           contentType: "application/json; charset=utf-8",
           async: false,
           data: {
               Username: JSON.stringify(UserName)
               , Password: JSON.stringify(Pass)
           },
           dataType: "json",
           success: function (response) {
               if (response.d == "0")
                   alert('Incorrect password');
               if (response.d == "2") {
                   $("#HReportType").val("1");
                   BindReport(2, '');
                   $("#dv_Login").dialog("close");
               }
               if (response.d == "1") {
                   $("#HReportType").val("0");
                   BindReport(2, '');
                   $("#dv_Login").dialog("close");
               }

               //BindReport(2, '');
               //$("#dv_Login").dialog("close");

           },
           failure: function (errMsg) {
               $('#errorMessage').text(errMsg);
           }
       });

    });

});

function OnLoadCallEditMethod(Compcode, UserGroupPremises, UserProfile, LoginName, Factory, CONFIRM, SPECIAL) {
    $("#DDL_Premise").hide();
    $("#HCompcode").val(Compcode);
    $("#HLoginName").val(LoginName);
    $("#txtusername").val(LoginName);

    $("#HCONFIRM").val(CONFIRM);
    $("#HSPECIAL").val(SPECIAL);

    if ($("#HSPECIAL").val() == "0")
        $("#HReportType").val("0");

    $("#txt_FDate").datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "-1");

    $("#txt_TDate").datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "-1");

    BindPremises(LoginName);
    BindReport(0, '');
}

function BindPremises(LoginName) {

    // $('#DDLPremises').find('label').remove();
    //  $('#DDLPremises').find('#RBS').remove();
    //var UserGroupPremises = $("#HGroupCompcode").val();

    $.ajax(
    {

        type: "GET",
        url: URL + "/BindPremises",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: { LoginName: JSON.stringify(LoginName) },
        dataType: "json",
        success: function (response) {

            var Factory = $("#HPremisesId").val();
            var sou = response.d;
            // checkboxes: true,
            $("#DDLPremises").jqxComboBox({
                selectedIndex: 0, source: sou, dropDownWidth: 200, displayMember: "PREMISES"
                , valueMember: "Compcode", width: 200, height: 25, placeHolder: 'Premises ...', searchMode: 'containsignorecase', autoComplete: true
            });
            //  $("#DDLPremises").jqxComboBox('val', Compcode);

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function BindReport(Refresh, Department) {    

    if ($("#HReportType").val() == "2") {
        $("#dv_Login").dialog({
            width: 1200,
            height: 600,
            resizable: false,
            modal: true,
            autoOpen: true,
            position: ['center', 'center'],
        }).prev(".ui-dialog-titlebar").css("background", "white").css("padding-left", "15px")
          .css("font-family", "Calibri").css("font-weight", "bold").css("font-size", "15px");
    }
    else {

        var JProdPremises = $("#DDLPremises").jqxComboBox('getSelectedItem').value;
        var JFromDate = $("#txt_FDate").val();
        var ToDate = $("#txt_TDate").val();
        var rdReportType = $("input[name='ReportType']:checked").val();

        var Compcode = $("#HCompcode").val();
        var LoginName = $("#HLoginName").val();
        var EmployeeCode = $("#txt_EmployeeCode").val();
        var chkAll = "";

        if ($("#txt_chkAll").prop("checked") == true)
            chkAll = "1";
        else
            chkAll = "0";
        var RType = $("#HReportType").val();

        $.ajax(
        {
            type: "GET",
            url: URL + "/BindReport",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: {
                ProdPremises: JSON.stringify(JProdPremises)
                , FromDate: JSON.stringify(JFromDate)
                , ToDate: JSON.stringify(ToDate)
                , ReportType: JSON.stringify(rdReportType)
                , Department: JSON.stringify(Department)
                , Compcode: JSON.stringify(Compcode)
                , LoginName: JSON.stringify(LoginName)
                , Status: JSON.stringify(Refresh)
                , EmpCode: JSON.stringify(EmployeeCode)
                , chkAll: JSON.stringify(chkAll)
                , RType: JSON.stringify(RType)
            },
            dataType: "json",
            success: function (response) {
                if (Department == "") {
                    var dd = response.d.split('@*');
                    $('#print-area-2').empty();
                    $('#print-area-2').append(dd[0]);

                    $("#BtnConfirm").hide();
                    $("#BtnRefresh").hide();
                    
                    if (JFromDate == ToDate && rdReportType != "2" && $("#HCONFIRM").val() == "1") {
                        if (dd[1] == "0") {
                            $("#BtnConfirm").show();
                        }
                        else {
                            $("#BtnRefresh").show();
                        }
                    }

                    if (rdReportType == "2") {
                        $("#txt_TDate").hide();
                        $(".chkAll").hide();
                        $("#txt_EmployeeCode").hide();
                    }
                    else
                    {
                        $("#txt_TDate").show();
                        $(".chkAll").show();
                        $("#txt_EmployeeCode").show();
                    }
                }
                else {
                    $('#div_Detail').empty();
                    $('#div_Detail').append(response.d);
                }
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
    }
}

//function BindReportDetail(Department) {

//    var JProdPremises = $("#DDLPremises").jqxComboBox('getSelectedItem').value;
//    var JFromDate = $("#txt_Date").val();
//    var rdReportType = $("input[name='ReportType']:checked").val();

//    $('#div_Detail').empty();
//    $.ajax(
//    {
//        type: "GET",
//        url: URL + "/BindReport",
//        contentType: "application/json; charset=utf-8",
//        async: false,
//        data: {
//            ProdPremises: JSON.stringify(JProdPremises)
//            , FromDate: JSON.stringify(JFromDate)
//            , ReportType: JSON.stringify(rdReportType)
//            , Department: JSON.stringify(Department)
//        },
//        dataType: "json",
//        success: function (response) {
//            $('#div_Detail').append(response.d);
//        },
//        failure: function (errMsg) {
//            $('#errorMessage').text(errMsg);
//        }
//    });

//}

function restrictInput(myfield, e, restrictionType, checkdot) {
    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);

    // if user pressed esc... remove focus from field...
    if (code == 27) { this.blur(); return false; }

    //alert(e.which)
    if (character == "." && e.which == 46) { this.blur(); return false; }

    // ignore if the user presses other keys
    // strange because code: 39 is the down key AND ' key...
    // and DEL also equals .
    if (!e.ctrlKey && code != 9 && code != 8 && code != 36 && code != 37 && code != 38 && (code != 39 || (code == 39 && character == "'")) && code != 40 || e.which == 46) {
        if (character.match(restrictionType) || code == 39) {
            if (checkdot == "checkdot") {
                return !isNaN(myfield.value.toString() + character);
            } else {
                return true;
            }
        } else {
            return false;
        }
    }
}

function OpenDatePopUp(Date) {

    $("#txt_FDate").val(Date);
    $("#txt_TDate").val(Date);

    BindReport(0, "");
    // BindReportDetail(Department);

    //$("#div_Detail").dialog({
    //    width: 800,
    //    height: 400,
    //    resizable: false,
    //    modal: true,
    //    autoOpen: true,
    //    position: ['center', 'center'],
    //    title: ''
    //}).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px")
    //    .css("font-family", "Calibri").css("font-weight", "bold").css("font-size", "15px");

}

function OpenPopUp(Department) {
    BindReport(0, Department);
    // BindReportDetail(Department);

    $("#div_Detail").dialog({
        width: 800,
        height: 400,
        resizable: false,
        modal: true,
        autoOpen: true,
        position: ['center', 'center'],
        title: ''
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px")
        .css("font-family", "Calibri").css("font-weight", "bold").css("font-size", "15px");

}

//function OpenPopUp(Compcode) {
//    $("#DDLPremises").jqxComboBox('val', Compcode);
//    $('input[name=ReportType][value=1]').prop('checked', 'checked');
//    BindReport(0, '');
//}

