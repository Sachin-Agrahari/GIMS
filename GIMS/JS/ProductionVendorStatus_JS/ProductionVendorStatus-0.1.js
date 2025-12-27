var URL = "ProductionVendorStatus.aspx";
var CheckHoverPremisesEvent = 0;
var CheckHoverBuyerEvent = 0;
var CheckHoverStyleEvent = 0;
var RefreshGrid = 0;
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;

$(document).ready(function () {
    $("#TxtglobalSearch").show();
    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
    });
    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");
    });


    $("#BtnExecute").click(function () {
        BindReport('', '0'); 
    });

    $("#Txt_DateFrom").datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $("#Txt_DateTo").datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");



    $("#BtnExport").click(function () {
        //var Pr = $('#DvPrint').append();

        window.open('data:application/vnd.ms-excel;filename=WIP; ,' + encodeURIComponent($('#DvPrint').html()));

    });

    $('input[type=radio][name=OrderReport]').change(function () {
        //    GetKeyNos();
        BindReport("");
    });

});


function OnLoadCallEditMethod(Compcode, UserGroupPremises, UserProfile, LoginName, ReportType) {

    $("#HCompcode").val(Compcode);
    $("#HUserProfile").val(UserProfile);
    $("#HLoginName").val(LoginName);
    $("#HReportType").val(ReportType);
    BindParty();
}



function ComboBind(sou, Name, width) {
    var options = {
        dataSource: sou,
        width: width,
        height: 29,
        dropDownWidth: 400,
        dropDownHeight: 150,
        textKey: "DataValue",
        valueKey: "DataID",
        filteringType: "local",
        filteringCondition: "contains",
        highlightMatchesMode: "contains",
        locale: { placeHolder: "Select Jobber" },
        dropDownOrientation: "bottom",
        headerTemplate: " ",
        footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
        itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}"
    };

    $(Name).igCombo(options);
}

function BindParty() {
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindParty",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: {},
        dataType: "json",
        success: function (response) {
            var sou = response.d;
            ComboBind(sou, "#dv_Party", 200);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}


function GetSelectedValue(Dropdown) {

    var SelectedValue = '0';

    var items = $("#" + Dropdown).igCombo('selectedItems');

    if (items != null) {
        $.each(items, function (index) {
            SelectedValue = items[index].data.DataID;
        });
    }

    // if ($("#" + Dropdown).hasClass('ui-igcombo-wrapper')) {
    // if ($("#" + Dropdown).igCombo('value').length > 0)
    //    SelectedValue = $("#" + Dropdown).igCombo('value');
    //  }
    return SelectedValue;
}


function BindReport(KeyNo, Style) {

    var Vendor = GetSelectedValue("dv_Party");
    var JFromDate = $("#Txt_DateFrom").val();
    var JTodate = $("#Txt_DateTo").val();
    var ReportType = $('input[name=ReportType]:checked').val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindReport",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: {
            Vendor: JSON.stringify(Vendor), FromDate: JSON.stringify(JFromDate)
            , Todate: JSON.stringify(JTodate)
            , ReportType: JSON.stringify(ReportType), KeyNo: JSON.stringify(KeyNo)
            , Style: JSON.stringify(Style)
        },
        dataType: "json",
        success: function (response) {
            $('#print-area-2').empty();
            $('#DvPrint').empty();
            $('#print-area-2').append(response.d);
            $('#DvPrint').append(response.d);
            $('#TblMain').DataTable({
                "scrollY": "400px",
                "scrollX": true,
                "scrollCollapse": true,
                "paging": false,
                "bFilter": false,
                "bInfo": false,
                "ordering": false,
                "autoWidth": false,
            });


        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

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
function printpage() {

    var ReportName = "ProductionWIP";
    var panel = document.getElementById("DvPrint");
    var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
    printWindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head>');
    printWindow.document.write(' <style> @page    {   size:  auto;      margin:10px;  }');
    printWindow.document.write('a { text-decoration: none ;color:black   }    a:hover    {        color:white;        text-decoration:none;        cursor:pointer;    }');
    printWindow.document.write('  #TblMain td{  word-wrap: break-word;    } .table {');
    printWindow.document.write('font: normal 11px Arial, Helvetica, sans-serif;');
    printWindow.document.write('border-collapse: collapse;font-size:12px;font-family:Calibri;  ');
    printWindow.document.write('width: 100%;');
    printWindow.document.write('}');


    printWindow.document.write('</style><title>' + ReportName + '</title>');
    printWindow.document.write('</head><body>');
    printWindow.document.write(panel.innerHTML.replace('width: 100%;display:none', 'width:100%;'));
    printWindow.document.write('</body></html>');
    printWindow.document.close();
    setTimeout(function () {
        printWindow.print();
    }, 500);
    setTimeout(function () {
        printWindow.close();
    }, 500);
    $("#TrHeading1").css('display', 'none');
    $("#TrHeading2").css('display', 'none');
    return false;
}
function OpenPopup(KeyNo, Buyer, DepartMent) {
    var URL = "../ProductionDetails_IE/DefaultPopup.aspx?UserControlID=1&Key_Number=" + KeyNo + "&Department=" + DepartMent + "&IE=1&Buyer=" + Buyer + "&ItemDesc=&detail=1";
    window.open(URL, "popUpWindow", "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");
    return false;

}
function GlobalMasterSearchByStyle(StyleIds, Key_NUmbers) {

    var idDetails = jQuery("#JqGridStyleWise_Master").getDataIDs();

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        if ($('#checkboxFormatterStyleMaster-' + CurrRow).is(":checked")) {
            var StyleID = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'StyleID');
            var BuyerID = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'BuyerID');
            var KeyNumber = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'Key_NUmber');
            var StyleNO = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'StyleNO');


            BindReport(KeyNumber, StyleID);
            break;
        }
    }

}