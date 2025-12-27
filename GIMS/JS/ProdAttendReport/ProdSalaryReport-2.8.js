var URL = "ProdSalaryReport.aspx";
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
    $("#txt_chkDept").change(function () {
        if ($("#txt_chkDept").prop("checked") == true) {
            $("#txt_chkOther").removeAttr("disabled");
        }
        else {
            $("#txt_chkOther").removeAttr("checked");
            $("#txt_chkOther").attr("disabled", true);
        }
    });


    $("#BtnExecute").click(function () {
        if ($('#ChkCompare').prop('checked')) {
            var DDLMonth = $("#DDLMonth").jqxComboBox('getSelectedItem').value;
            var DDLYear = $("#DDLYear").jqxComboBox('getSelectedItem').value;

            var DDLMonthCompare = $("#DDLMonthCompare").jqxComboBox('getSelectedItem').value;
            var DDLYearCompare = $("#DDLYearCompare").jqxComboBox('getSelectedItem').value;

            if (parseInt(DDLMonth) == parseInt(DDLMonthCompare) && parseInt(DDLYear) == parseInt(DDLYearCompare)) {
                alert('Comparision  Moth/Year can`t be same !');
                return;
            }

            if (parseInt(DDLYear) == parseInt(DDLYearCompare) && parseInt(DDLMonth) > parseInt(DDLMonthCompare)) {
                alert('Comparision  Moth/Year can`t be less !');
                return;
            }

            if (parseInt(DDLYear) > parseInt(DDLYearCompare)) {
                alert('Comparision  Moth/Year can`t be less !');
                return;
            }
        }
        BindReport('', '', 0, '', '', '', 0);
    });

    $("#btnPreviewExecute").click(function () {
        var Location = $("#HLocation").val();
        var Compcode = GetSelectedItemPremises('DDLPremises');
        var DDLMonth = $("#DDLMonth").jqxComboBox('getSelectedItem').value;
        var DDLYear = $("#DDLYear").jqxComboBox('getSelectedItem').value;
        BindPreviewReport(Location, Compcode)
    })

    //$("#btnPreviewPrint").click(function () {
    //    //tablesToExcel(['MainTable'], ['MainTable'], 'TestBook.xls', 'Excel');

    // //   tablesToExcel(['MainTable'], ['ProductDay2'], 'TestBook.xls', 'Excel')

    //})

    $("#BtnPreview").click(function () {
        $("#div_Preview").dialog({
            width: 1100,
            height: 500,
            resizable: false,
            modal: true,
            autoOpen: true,
            position: ['center', 'center'],
            title: ''
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px")
                       .css("font-family", "Calibri").css("font-weight", "bold").css("font-size", "15px");
    })

    $('#ChkCompare').change(function () {
        if ($('#ChkCompare').prop('checked')) {
            $('#DDLMonthCompare').show();
            $('#DDLYearCompare').show();
        }
        else {
            $('#DDLMonthCompare').hide();
            $('#DDLYearCompare').hide();
        }
    });

});

function BindPreviewReport(Location, Compcode) {
    $('#div_PreviewDetail').empty();
    //var Location = '239'
    //var Compcode = 'GG239'
    var DDLMonth = $("#DDLMonth").jqxComboBox('getSelectedItem').value;
    var DDLYear = $("#DDLYear").jqxComboBox('getSelectedItem').value;

    if ($('#txt_chkSummary').prop('checked')) {
        BindReport('', '', 0, Compcode, DDLMonth, DDLYear, 1);
        $('#div_PreviewDetail').append("<br/><br/>");
        $('#div_PreviewDetail').append("<br class='PageBreakAfter'/>");
    }

    //BindReport(Location, 'OTHER SALARY ', 0, Compcode, DDLMonth, DDLYear, 2);
    //$('#div_PreviewDetail').append("<br/><br/>");


    if ($('#txt_chkSalary').prop('checked')) {

        if ($("#HHeader").val().indexOf("CUTTING,") > 0) {            
            $('#div_PreviewDetail').append("<H1>CUTTING SALARY<H1/>");
            BindReport(Location, 'CUTTING', 0, Compcode, DDLMonth, DDLYear, 1);
            $('#div_PreviewDetail').append("<br class='PageBreakAfter'/>");
        }

        if ($("#HHeader").val().indexOf("SEWING,") > 0) {            
            $('#div_PreviewDetail').append("<H1>SEWING SALARY<H1/>");
            BindReport(Location, 'SEWING', 0, Compcode, DDLMonth, DDLYear, 2);
            $('#div_PreviewDetail').append("<br class='PageBreakAfter'/>");
        }

        if ($("#HHeader").val().indexOf("EMBROIDERY,") > 0) {            
            $('#div_PreviewDetail').append("<H1>EMBROIDERY SALARY<H1/>");
            BindReport(Location, 'EMBROIDERY', 0, Compcode, DDLMonth, DDLYear, 3);
            $('#div_PreviewDetail').append("<br class='PageBreakAfter'/>");
        }

        if ($("#HHeader").val().indexOf("WASHING,") > 0) {            
            $('#div_PreviewDetail').append("<H1>EMBROIDERY SALARY<H1/>");
            BindReport(Location, 'WASHING', 0, Compcode, DDLMonth, DDLYear, 4);            
            $('#div_PreviewDetail').append("<br class='PageBreakAfter'/>");
        }

        if ($("#HHeader").val().indexOf("FINISHING,") > 0) {            
            $('#div_PreviewDetail').append("<H1>EMBROIDERY SALARY<H1/>");
            BindReport(Location, 'FINISHING', 0, Compcode, DDLMonth, DDLYear, 5);
            $('#div_PreviewDetail').append("<br class='PageBreakAfter'/>");
        }

        if ($("#HHeader").val().indexOf("PACKING,") > 0) {            
            $('#div_PreviewDetail').append("<H1>PACKING SALARY<H1/>");
            BindReport(Location, 'PACKING', 0, Compcode, DDLMonth, DDLYear, 5);
            $('#div_PreviewDetail').append("<br class='PageBreakAfter'/>");
        }
    }

    if ($('#txt_chkStaff').prop('checked')) {        

        var items = $("#DDLPremises").jqxComboBox('getCheckedItems');
        var checkedText = "";
        $.each(items, function (index) {
            checkedText += this.label.trim() + ",";
        });

        if (checkedText.indexOf("R") == -1)
            $('#div_PreviewDetail').append("<H1>GAURAV STAFF SALARY<H1/>");
        else
            $('#div_PreviewDetail').append("<H1>RICHA STAFF SALARY<H1/>");

        BindReport(Location, 'OTHER SALARY ', 0, Compcode, DDLMonth, DDLYear, 6);
        $('#div_PreviewDetail').append("<br class='PageBreakAfter'/>");
    }

    if ($('#txt_chkProdQty').prop('checked')) {

        if ($("#HHeader").val().indexOf("CUTTING,") > 0) {            
            $('#div_PreviewDetail').append("<H1>CUTTING QTY<H1/>");
            BindReport(Location, 'CUTTING', 2, Compcode, DDLMonth, DDLYear, 7);
            $('#div_PreviewDetail').append("<br class='PageBreakAfter'/>");
        }

        if ($("#HHeader").val().indexOf("CUTTING1,") > 0) {            
            $('#div_PreviewDetail').append("<H1>CUTTING1 QTY<H1/>");
            BindReport(Location, 'CUTTING1', 4, Compcode, DDLMonth, DDLYear, 8);
            $('#div_PreviewDetail').append("<br class='PageBreakAfter'/>");
        }

        if ($("#HHeader").val().indexOf("SEWING,") > 0) {            
            $('#div_PreviewDetail').append("<H1>SEWING QTY<H1/>");
            BindReport(Location, 'SEWING', 2, Compcode, DDLMonth, DDLYear, 9);
            $('#div_PreviewDetail').append("<br class='PageBreakAfter'/>");
        }

        if ($("#HHeader").val().indexOf("SEWING1,") > 0) {            
            $('#div_PreviewDetail').append("<H1>SEWING1 QTY<H1/>");
            BindReport(Location, 'SEWING1', 4, Compcode, DDLMonth, DDLYear, 10);
            $('#div_PreviewDetail').append("<br class='PageBreakAfter'/>");
        }

        if ($("#HHeader").val().indexOf("SEWING1,") > 0) {            
            $('#div_PreviewDetail').append("<H1>EMBROIDERY QTY<H1/>");
            BindReport(Location, 'EMBROIDERY', 2, Compcode, DDLMonth, DDLYear, 11);
            $('#div_PreviewDetail').append("<br class='PageBreakAfter'/>");
        }

        if ($("#HHeader").val().indexOf("EMBROIDERY1,") > 0) {            
            $('#div_PreviewDetail').append("<H1>EMBROIDERY1 QTY <H1/>");
            BindReport(Location, 'EMBROIDERY1', 4, Compcode, DDLMonth, DDLYear, 12);
            $('#div_PreviewDetail').append("<br class='PageBreakAfter'/>");
        }

        if ($("#HHeader").val().indexOf("WASHING,") > 0) {            
            $('#div_PreviewDetail').append("<H1>WASHING QTY<H1/>");
            BindReport(Location, 'WASHING', 2, Compcode, DDLMonth, DDLYear, 13);
            $('#div_PreviewDetail').append("<br class='PageBreakAfter'/>");
        }

        if ($("#HHeader").val().indexOf("WASHING1,") > 0) {            
            $('#div_PreviewDetail').append("<H1>WASHING1 QTY <H1/>");
            BindReport(Location, 'WASHING1', 4, Compcode, DDLMonth, DDLYear, 14);
            $('#div_PreviewDetail').append("<br class='PageBreakAfter'/>");
        }

        if ($("#HHeader").val().indexOf("FINISHING,") > 0) {            
            $('#div_PreviewDetail').append("<H1>FINISHING QTY<H1/>");
            BindReport(Location, 'FINISHING', 2, Compcode, DDLMonth, DDLYear, 15);
            $('#div_PreviewDetail').append("<br class='PageBreakAfter'/>");
        }

        if ($("#HHeader").val().indexOf("FINISHING1,") > 0) {            
            $('#div_PreviewDetail').append("<H1>FINISHING1 QTY <H1/>");
            BindReport(Location, 'FINISHING1', 4, Compcode, DDLMonth, DDLYear, 16);
            $('#div_PreviewDetail').append("<br class='PageBreakAfter'/>");
        }

        if ($("#HHeader").val().indexOf("PACKING,") > 0) {            
            $('#div_PreviewDetail').append("<H1>PACKING QTY<H1/>");
            BindReport(Location, 'PACKING', 2, Compcode, DDLMonth, DDLYear, 17);
            $('#div_PreviewDetail').append("<br class='PageBreakAfter'/>");
        }

        if ($("#HHeader").val().indexOf("PACKING1,") > 0) {            
            $('#div_PreviewDetail').append("<H1>PACKING1 QTY <H1/>");
            BindReport(Location, 'PACKING1', 4, Compcode, DDLMonth, DDLYear, 18);
            $('#div_PreviewDetail').append("<br class='PageBreakAfter'/>");
        }

        
        $('#div_PreviewDetail').append("<H1>OTHER COST <H1/>");
        BindReport(Location, 'OTHER COST', 4, Compcode, DDLMonth, DDLYear, 19);
        $('#div_PreviewDetail').append("<br class='PageBreakAfter'/>");
    }

    if ($('#txt_chkShipQty').prop('checked')) {        
        $('#div_PreviewDetail').append("<H1>SHIPMENT<H1/>");
        BindReport(Location, 'OTHER SALARY ', 1, Compcode, DDLMonth, DDLYear, 20);
        $('#div_PreviewDetail').append("<br class='PageBreakAfter'/>");
    }

    //$('#div_PreviewDetail').append("<H1 class='PageBreakAfter'>CUTTING QTY<H1/>");
    //BindReport(Location, 'CUTTING', 1, Compcode, DDLMonth, DDLYear, 2);
    //$('#div_PreviewDetail').append("<br/><br/>");

    //$('#div_PreviewDetail').append("<H1 class='PageBreakAfter' >SEWING QTY<H1/>");
    //BindReport(Location, 'SEWING', 1, Compcode, DDLMonth, DDLYear, 3);
    //$('#div_PreviewDetail').append("<br/><br/>");

    //$('#div_PreviewDetail').append("<H1 class='PageBreakAfter' >EMBROIDERY QTY <H1/>");
    //BindReport(Location, 'EMBROIDERY', 1, Compcode, DDLMonth, DDLYear, 4);
    //$('#div_PreviewDetail').append("<br/><br/>");

    //$('#div_PreviewDetail').append("<H1 class='PageBreakAfter' >WASHING QTY <H1/>");
    //BindReport(Location, 'WASHING', 1, Compcode, DDLMonth, DDLYear, 5);
    //$('#div_PreviewDetail').append("<br/><br/>");

    //$('#div_PreviewDetail').append("<H1 class='PageBreakAfter' >FINISHING QTY <H1/>");
    //BindReport(Location, 'FINISHING', 1, Compcode, DDLMonth, DDLYear, 6);
    //$('#div_PreviewDetail').append("<br/><br/>");

    //$('#div_PreviewDetail').append("<H1 class='PageBreakAfter' >PACKING QTY <H1/>");
    //BindReport(Location, 'PACKING', 1, Compcode, DDLMonth, DDLYear, 7);
    //$('#div_PreviewDetail').append("<br/><br/>");




    //

    //BindReport(Location, 'CUTTING', 3, Compcode, DDLMonth, DDLYear, 14);
    //$('#div_PreviewDetail').append("<br/><br/>");

    //BindReport(Location, 'Sewing', 3, Compcode, DDLMonth, DDLYear, 15);
    //$('#div_PreviewDetail').append("<br/><br/>");

    //BindReport(Location, '	EMBROIDERY', 3, Compcode, DDLMonth, DDLYear, 16);
    //$('#div_PreviewDetail').append("<br/><br/>");

    //BindReport(Location, 'WASHING', 3, Compcode, DDLMonth, DDLYear, 17);
    //$('#div_PreviewDetail').append("<br/><br/>");

    //BindReport(Location, 'FINISHING', 3, Compcode, DDLMonth, DDLYear, 18);
    //$('#div_PreviewDetail').append("<br/><br/>");

    //BindReport(Location, 'PACKING', 3, Compcode, DDLMonth, DDLYear, 19);
    //$('#div_PreviewDetail').append("<br/><br/>");
    //



    // printDiv('div_PreviewDetail');

    //tablesToExcel(['Tbl-1', 'Tbl-2', 'Tbl-3', 'Tbl-4', 'Tbl-5', 'Tbl-6', 'Tbl-7', 'Tbl-8', 'Tbl-9', 'Tbl-10', 'Tbl-11', 'Tbl-12', 'Tbl-13'
    //, 'Tbl-14', 'Tbl-15', 'Tbl-16', 'Tbl-17', 'Tbl-18', 'Tbl-19', 'Tbl-20', 'Tbl-21', 'Tbl-22', 'Tbl-23', 'Tbl-24', 'Tbl-25', 'Tbl-26']
    //, ['SUMMARY', 'CUTTING SALARY', 'SEWING SALARY', 'EMBROIDERY SALARY', 'WASHING SALARY', 'FINISHING SALARY', 'PACKING SALARY'
    //    , 'CUTTING QUANTITY', 'SEWING QUANTITY', 'EMBROIDERY QUANTITY', 'WASHING QUANTITY', 'FINISHING QUANTITY', 'PACKING QUANTITY'
    //    , 'CUTTING AVG. PRICE', 'SEWING AVG. PRICE', 'EMBROIDERY AVG. PRICE', 'WASHING AVG. PRICE', 'FINISHING AVG. PRICE', 'PACKING AVG. PRICE'
    //    , 'CUTTING COST', 'SEWING COST', 'EMBROIDERY COST', 'WASHING COST', 'FINISHING COST', 'PACKING COST', 'OTHER COST'
    //  ]
    //    , Compcode + '.xls', 'Excel')


    //tablesToExcel(['Tbl-1', 'Tbl-2', 'Tbl-3', 'Tbl-4', 'Tbl-5', 'Tbl-6', 'Tbl-7', 'Tbl-8', 'Tbl-9', 'Tbl-10', 'Tbl-11', 'Tbl-12', 'Tbl-13'
    //    , 'Tbl-14', 'Tbl-15', 'Tbl-16', 'Tbl-17', 'Tbl-18', 'Tbl-19', 'Tbl-20', 'Tbl-21', 'Tbl-22', 'Tbl-23', 'Tbl-24', 'Tbl-25', 'Tbl-26']
    //    , ['ProductDay1', 'ProductDay2', 'ProductDay3', 'ProductDay4', 'ProductDay5', 'ProductDay6', 'ProductDay7', 'ProductDay8'
    //        , 'ProductDay9', 'ProductDay10', 'ProductDay11', 'ProductDay12', 'ProductDay13'
    //        , 'ProductDay14', 'ProductDay15', 'ProductDay16', 'ProductDay17', 'ProductDay18', 'ProductDay19', 'ProductDay20', 'ProductDay21'
    //        , 'ProductDay22', 'ProductDay23', 'ProductDay24', 'ProductDay25', 'ProductDay26']
    //        , Compcode + '.xls', 'Excel')

}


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

    var source = [
    "01",
    "02",
    "03",
    "04",
    "05",
    "06",
    "07",
    "08",
    "09",
    "10",
    "11",
    "12"
    ];

    var source2 = [
  "01",
  "02",
  "03",
  "04",
  "05",
  "06",
  "07",
  "08",
  "09",
  "10",
  "11",
  "12"
    ];
    // Create a jqxComboBox
    $("#DDLMonth").jqxComboBox({ source: source, selectedIndex: 0, width: '50px', height: '25px', });
    $("#DDLMonthCompare").jqxComboBox({ source: source2, selectedIndex: 0, width: '50px', height: '25px', });
    var sourceYear = [
        "2024",
        "2023",
        "2022",
        "2021",
        "2020",
        "2019",
       "2018",
       "2017"
    ];

    var sourceYear2 = [
     "2024",
     "2023",
     "2022",
     "2021",
     "2020",
     "2019",
     "2018",
     "2017"
    ];
    // Create a jqxComboBox
    $("#DDLYear").jqxComboBox({ source: sourceYear, selectedIndex: 0, width: '70px', height: '25px', });
    $("#DDLYearCompare").jqxComboBox({ source: sourceYear2, selectedIndex: 0, width: '70px', height: '25px', });

    var sourceCompany = [
        "",
        "RC",
        "GI"
    ];
    $("#DDLCompany").jqxComboBox({ source: sourceCompany, selectedIndex: 0, placeHolder: 'Company...', width: '70px', height: '25px', });

    $('#DDLCompany').on('select', function (event) {
        var DDLCompany = $("#DDLCompany").jqxComboBox('getSelectedItem').value;
        BindPremise(DDLCompany);
    });

    BindPremise('');

    // BindPremises(LoginName);
    BindReport('', '', 0, '', '', '', 0);
}
function BindReport(Location, Department, QtyFlag, CompCode, Mnth, year, Preview) {

    var DDLMonth = $("#DDLMonth").jqxComboBox('getSelectedItem').value;
    var DDLYear = $("#DDLYear").jqxComboBox('getSelectedItem').value;
    if (Mnth != '')
        DDLMonth = Mnth;
    if (Mnth != '')
        DDLYear = year;

    var DDLMonthCompare = $("#DDLMonthCompare").jqxComboBox('getSelectedItem').value;
    var DDLYearCompare = $("#DDLYearCompare").jqxComboBox('getSelectedItem').value;

    var DDLCompany = $("#DDLCompany").jqxComboBox('getSelectedItem').value;

    // var Compcode = $("#HCompcode").val();
    var LoginName = $("#HLoginName").val();

    var chkDept = "";
    if ($("#txt_chkDept").prop("checked") == true)
        chkDept = "1";
    else
        chkDept = "0";

    var chkOther = "";
    if ($("#txt_chkOther").prop("checked") == true)
        chkOther = "1";
    else
        chkOther = "0";

    var RType = $("#HReportType").val();

    var Comapare = $('#ChkCompare').prop('checked');
    var Allpremiess = GetSelectedItemPremises('DDLPremises');
    if (CompCode != "")
        Allpremiess = CompCode;

    $("#BtnPreview").hide();
    if (Allpremiess.indexOf(",") == -1 && Allpremiess != "") {
        $("#BtnPreview").show();
    }

    var Showship = "";
    if ($("#ChkShipQty").prop("checked") == true)
        Showship = "1";
    else
        Showship = "0";

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindReport",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: {
            DDLMonth: JSON.stringify(DDLMonth)
            , DDLYear: JSON.stringify(DDLYear)
            , Department: JSON.stringify(Department)
            , Location: JSON.stringify(Location)
            , chkDept: JSON.stringify(chkDept)
            , chkOther: JSON.stringify(chkOther)
            , QtyFlag: JSON.stringify(QtyFlag)
            , Comapare: JSON.stringify(Comapare)
            , DDLMonthCompare: JSON.stringify(DDLMonthCompare)
            , DDLYearCompare: JSON.stringify(DDLYearCompare)
            , Allpremiess: JSON.stringify(Allpremiess)
            , DDLCompany: JSON.stringify(DDLCompany)
            , Showship: JSON.stringify(Showship)
            , CompCode: JSON.stringify(CompCode)
            , Preview: JSON.stringify(Preview)
        },
        dataType: "json",
        success: function (response) {

            if (Preview == 0) {

                if (Location == "" && QtyFlag == 0) {
                    var dd = response.d.split('@*');
                    $('#print-area-2').empty();
                    $('#print-area-2').append(dd[0]);


                    $('#MainTable').DataTable({
                        "scrollY": "400px",
                        "paging": false,
                        "scrollX": true,
                        "ordering": false,
                        "searching": false
                        //fixedColumns: {
                        //    leftColumns: 3,
                        //    rightColumns: 1
                        //}
                    });

                    var dt = $('#MainTable').DataTable(); //hide the first column 
                    dt.column(0).visible(false);

                    $('#div_PreviewDetail').empty();
                    $('#div_PreviewDetail').append(dd[0]);
                    $("#HHeader").val(dd[1]);
                    $("#HLocation").val(dd[2]);

                    $("#H77").empty();
                    $("#H77").append(dd[3]);

                    $("#H389RI").empty();
                    $("#H389RI").append(dd[4]);

                }
                else {
                    $('#div_Detail').empty();
                    $('#div_Detail').append(response.d);
                }
            }
            else {
                var dd = response.d.split('@*');
                $('#div_PreviewDetail').append(dd[0]);
            }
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
function OpenPopUp(Location, Department, QtyFlag, Compcode, Mnth, year) {
      

    if (QtyFlag != 5 && QtyFlag != 6)
    BindReport(Location, Department, QtyFlag, Compcode, Mnth, year, 0);

    if (QtyFlag == 4) {
        $("#div_Popup").dialog({
            width: 1100,
            height: 500,
            resizable: false,
            modal: true,
            autoOpen: true,
            position: ['center', 'center'],
            title: ''
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px")
                       .css("font-family", "Calibri").css("font-weight", "bold").css("font-size", "15px");
    }
    else {
        
        if (QtyFlag == 5) {
            $("#div_Detail").empty();
            $("#div_Detail").append($("#H77").html());
        }
        if (QtyFlag == 6) {
            $("#div_Detail").empty();
            $("#div_Detail").append($("#H389RI").html());
        }

        
        $("#div_Popup").dialog({
            width: 900,
            height: 500,
            resizable: false,
            modal: true,
            autoOpen: true,
            position: ['center', 'center'],
            title: ''
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px")
                           .css("font-family", "Calibri").css("font-weight", "bold").css("font-size", "15px");
    }

}
function BindPremise(Type) {

    $.ajax(
    {
        type: "GET",
        url: URL + "/Bindpremises",

        contentType: "application/json; charset=utf-8",
        data: { Type: JSON.stringify(Type) },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            $("#DDLPremises").jqxComboBox({ selectedIndex: -1, source: sou, dropDownWidth: 200, displayMember: "DataValue", valueMember: "DataId", width: 118, checkboxes: true, height: 25, placeHolder: 'Premises ...', searchMode: 'containsignorecase', autoComplete: true });


        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function GetSelectedItemPremises(Dropdown) {

    var items = $("#" + Dropdown).jqxComboBox('getCheckedItems');
    var checkedItems = "";
    var checkedText = "";
    $.each(items, function (index) {
        checkedItems += this.value.trim() + ",";
        checkedText += this.label.trim() + ",";
    });
    if (checkedItems != "")
        checkedItems = checkedItems.slice(0, -1);
    //checkedItems = checkedItems.substring(0, checkedItems.length - 2);    
    $("#" + Dropdown).attr('title', checkedText);
    return checkedItems;

}
var tablesToExcel = (function () {
    var uri = 'data:application/vnd.ms-excel;base64,'

    , tmplWorkbookXML = '<?xml version="1.0"?><?mso-application progid="Excel.Sheet"?><Workbook xmlns="urn:schemas-microsoft-com:office:spreadsheet"  '
      + ' xmlns:o="urn:schemas-microsoft-com:office:office" xmlns:x="urn:schemas-microsoft-com:office:excel" xmlns:ss="urn:schemas-microsoft-com:office:spreadsheet">'
      + '<DocumentProperties xmlns="urn:schemas-microsoft-com:office:office"><Author>Richa</Author><Created>{created}</Created></DocumentProperties>'
      + '<Styles>'

      + '<Style ss:ID="Currency"><NumberFormat ss:Format="Currency"></NumberFormat></Style>'

      + '<Style ss:ID="Date"><NumberFormat ss:Format="Medium Date"></NumberFormat></Style>'


  + ' <Style ss:ID="s62"> '
  + '    <Alignment ss:Vertical="Bottom"/> '
  + ' <Borders/>'
    + '  <Interior/>'
   + '  </Style>'
   + '  <Style ss:ID="s63">'
   + '   <Alignment ss:Vertical="Bottom"/>'
   + '   <Borders/>'
  + '    <Font ss:FontName="Calibri" x:Family="Swiss" ss:Size="11" ss:Color="#000000"/> '
   + '   <Interior/> '
   + '  </Style> '
   + '  <Style ss:ID="s64"> '
   + '   <Alignment ss:Horizontal="Left" ss:Vertical="Center"/> '
   + '   <Borders> '
   + '    <Border ss:Position="Bottom" ss:LineStyle="Continuous" ss:Color="#C00000"/> '
  + '     <Border ss:Position="Left" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
  + '     <Border ss:Position="Right" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
   + '    <Border ss:Position="Top" ss:LineStyle="Continuous" ss:Color="#C00000"/> '
   + '   </Borders>'
  + '    <Font ss:FontName="Calibri" x:Family="Swiss" ss:Size="9" ss:Color="#000000" ss:Bold="1"/> '
  + '   <Interior ss:Color="#FFFF00" ss:Pattern="Solid"/> '
   + '   <NumberFormat/> '
   + '   <Protection/> '
  + '   </Style>'
   + '  <Style ss:ID="s65"> '
    + '  <Alignment ss:Horizontal="Right" ss:Vertical="Center"/> '
    + '  <Borders> '
    + '   <Border ss:Position="Bottom" ss:LineStyle="Continuous" ss:Color="#C00000"/> '
   + '    <Border ss:Position="Left" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
   + '    <Border ss:Position="Right" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
   + '    <Border ss:Position="Top" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
  + '    </Borders>'
    + '  <Font ss:FontName="Calibri" x:Family="Swiss" ss:Size="9"/>'
   + '   <Interior ss:Color="#FFFF00" ss:Pattern="Solid"/>'
  + '   </Style>'
   + '  <Style ss:ID="s66">'
  + '    <Alignment ss:Vertical="Center" ss:WrapText="1"/>'
  + '    <Borders>'
  + '     <Border ss:Position="Bottom" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
  + '     <Border ss:Position="Left" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
   + '    <Border ss:Position="Right" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
  + '     <Border ss:Position="Top" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
  + '    </Borders>'
   + '   <Font ss:FontName="Calibri" x:Family="Swiss" ss:Size="9"/>'
   + '   <Interior ss:Color="#FFFF00" ss:Pattern="Solid"/>'
   + '  </Style>'
   + '  <Style ss:ID="s67">'
   + '   <Alignment ss:Vertical="Bottom"/>'
   + '   <Borders>'
   + '    <Border ss:Position="Bottom" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
   + '    <Border ss:Position="Left" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
  + '     <Border ss:Position="Right" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
  + '     <Border ss:Position="Top" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
  + '    </Borders>'
   + '   <Font ss:FontName="Calibri" x:Family="Swiss" ss:Size="9" ss:Color="#000000"/>'
  + '    <Interior/>'
   + '   <NumberFormat/>'
   + '   <Protection/>'
   + '  </Style>'
   + '  <Style ss:ID="s68">'
  + '    <Borders>'
  + '     <Border ss:Position="Bottom" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
   + '    <Border ss:Position="Left" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
   + '    <Border ss:Position="Right" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
   + '    <Border ss:Position="Top" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
  + '    </Borders>'
   + '   <Font ss:FontName="Calibri" x:Family="Swiss" ss:Size="9" ss:Color="#000000"/>'
  + '   </Style>'
   + '  <Style ss:ID="s69">'
   + '   <Alignment ss:Vertical="Bottom"/>'
  + '    <Borders>'
   + '    <Border ss:Position="Bottom" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
  + '     <Border ss:Position="Left" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
   + '    <Border ss:Position="Right" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
   + '    <Border ss:Position="Top" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
   + '   </Borders>'
   + '   <Interior/>'
  + '   </Style>'
   + '  <Style ss:ID="s70">'
  + '    <Alignment ss:Horizontal="Left" ss:Vertical="Bottom"/>'
   + '   <Borders>'
   + '    <Border ss:Position="Bottom" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
  + '     <Border ss:Position="Left" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
   + '    <Border ss:Position="Right" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
   + '    <Border ss:Position="Top" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
   + '   </Borders>'
   + '   <Font ss:FontName="Calibri" x:Family="Swiss" ss:Size="9" ss:Color="#000000"/>'
   + '   <Interior/>'
   + '   <NumberFormat/>'
   + '   <Protection/>'
  + '   </Style>'
   + '  <Style ss:ID="s71">'
   + '   <Alignment ss:Horizontal="Left" ss:Vertical="Bottom"/>'
   + '   <Borders>'
      + ' <Border ss:Position="Bottom" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
   + '  <Border ss:Position="Left" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
    + '   <Border ss:Position="Right" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
    + '   <Border ss:Position="Top" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
  + '    </Borders>'
  + '    <Interior/>'
  + '   </Style>'
  + '   <Style ss:ID="s72">'
  + '    <Alignment ss:Horizontal="Left" ss:Vertical="Bottom"/>'
  + '    <Borders/>'
  + '    <Interior/>'
  + '   </Style>'
  + '   <Style ss:ID="s73">'
   + '   <Alignment ss:Vertical="Bottom"/>'
  + '    <Borders>'
  + '     <Border ss:Position="Bottom" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
  + '     <Border ss:Position="Left" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
  + '     <Border ss:Position="Right" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
  + '     <Border ss:Position="Top" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
  + '    </Borders>'
  + '    <Font ss:FontName="Calibri" x:Family="Swiss" ss:Size="11" ss:Color="#000000"  ss:Bold="1"/>'
   + '   <Interior/>'
  + '   </Style>'
   + '  <Style ss:ID="s74">'
   + '   <Alignment ss:Horizontal="Left" ss:Vertical="Center"/>'
   + '   <Borders>'
  + '     <Border ss:Position="Bottom" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
   + '    <Border ss:Position="Left" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
   + '    <Border ss:Position="Right" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
  + '     <Border ss:Position="Top" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
  + '    </Borders>'
  + '    <Font ss:FontName="Calibri" x:Family="Swiss" ss:Size="9"/>'
   + '   <Interior ss:Color="#FFFF00" ss:Pattern="Solid"/>'
  + '   </Style>'
  + '   <Style ss:ID="s75">'
  + '    <Alignment ss:Horizontal="Left" ss:Vertical="Bottom"/>'
  + '    <Borders>'
  + '     <Border ss:Position="Bottom" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
   + '    <Border ss:Position="Left" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
   + '    <Border ss:Position="Right" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
   + '    <Border ss:Position="Top" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
  + '    </Borders>'
   + '   <Font ss:FontName="Calibri" x:Family="Swiss" ss:Size="9" ss:Color="#000000"/>'
  + '    <NumberFormat ss:Format="Short Date"/>'
   + '  </Style>'
  + '   <Style ss:ID="s76">'
  + '    <Alignment ss:Horizontal="Center" ss:Vertical="Center"/>'
   + '   <Borders>'
   + '    <Border ss:Position="Bottom" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
   + '    <Border ss:Position="Left" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
   + '    <Border ss:Position="Right" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
   + '    <Border ss:Position="Top" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
   + '   </Borders>'
  + '    <Font ss:FontName="Calibri" x:Family="Swiss" ss:Size="9" ss:Color="#000000"   ss:Bold="1"/>'
   + '   <Interior ss:Color="#FFFF00" ss:Pattern="Solid"/>'
  + '    <NumberFormat/>  '
   + '   <Protection/>'
   + '  </Style>'
  + '   <Style ss:ID="s77">'
   + '   <Alignment ss:Vertical="Bottom"/>'
   + '   <Borders>'
   + '    <Border ss:Position="Left" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
  + '     <Border ss:Position="Right" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
  + '     <Border ss:Position="Top" ss:LineStyle="Continuous" ss:Color="#C00000"/>'
   + '   </Borders>'
  + '    <Font ss:FontName="Calibri" x:Family="Swiss" ss:Size="9" ss:Color="#000000"/>'
  + '   </Style>'
   + '  <Style ss:ID="s79">'
   + '   <Alignment ss:Horizontal="Center" ss:Vertical="Center" ss:WrapText="1"/>'
   + '   <Borders/>'
  + '    <Font ss:FontName="Calibri" x:Family="Swiss" ss:Size="12" ss:Color="#002060" ss:Bold="1"/> '
   + '   <Interior ss:Color="#FFFFFF" ss:Pattern="Solid"/> '
   + '   <NumberFormat/> '
  + '    <Protection/>'
  + '   </Style>'

      + '</Styles>'
      + '{worksheets}</Workbook>'
      //, tmplWorkbookXML = '<html xmlns:o="urn:schemas-microsoft-com:office:office" xmlns:x="urn:schemas-microsoft-com:office:excel" xmlns="http://www.w3.org/TR/REC-html40"><head><!--[if gte mso 9]><xml><x:ExcelWorkbook><x:ExcelWorksheets><x:ExcelWorksheet><x:Name>{worksheet}</x:Name><x:WorksheetOptions><x:DisplayGridlines/></x:WorksheetOptions></x:ExcelWorksheet></x:ExcelWorksheets></x:ExcelWorkbook></xml><![endif]--></head><body><table>{table}</table></body></html>'
    , tmplWorksheetXML = '<Worksheet ss:Name="{nameWS}"><Table>{rows}</Table></Worksheet>'
    , tmplCellXML = '<Cell{attributeStyleID}{attributeFormula}><Data ss:Type="{nameType}">{data}</Data></Cell>'
    , base64 = function (s) { return window.btoa(unescape(encodeURIComponent(s))) }
    , format = function (s, c) { return s.replace(/{(\w+)}/g, function (m, p) { return c[p]; }) }
    return function (tables, wsnames, wbname, appname) {
        var ctx = "";
        var workbookXML = "";
        var worksheetsXML = "";
        var rowsXML = "";




        for (var i = 0; i < tables.length; i++) {
            if (!tables[i].nodeType) tables[i] = document.getElementById(tables[i]);
            rowsXML += ' <Column ss:StyleID="s72" ss:Width="25.5"/>';
            rowsXML += ' <Column ss:StyleID="s62" ss:Width="38.25"/>';
            rowsXML += ' <Column ss:StyleID="s62" ss:Width="114"/>';
            rowsXML += ' <Column ss:StyleID="s62" ss:Width="108.75"/>';
            rowsXML += ' <Column ss:StyleID="s62" ss:Width="63.75"/>';
            rowsXML += ' <Column ss:StyleID="s72" ss:Width="50.25"/>';
            for (var j = 0; j < tables[i].rows.length; j++) {
                //if(i <3)                
                //    rowsXML += '<Row ss:StyleID="s62" >'ss:Height="33.75"
                //else
                if (j < 3) {
                    rowsXML += ' <Row ss:AutoFitHeight="0" > '
                    rowsXML += '  <Cell ss:MergeAcross="' + (tables[i].rows[j].cells.length - 1) + '" ss:StyleID="s79"><Data ss:Type="String">' + tables[i].rows[j].cells[0].innerHTML + '</Data></Cell> '
                    rowsXML += ' </Row> '
                }
                else {
                    rowsXML += '<Row>'
                    for (var k = 0; k < tables[i].rows[j].cells.length; k++) {

                        var dataType = tables[i].rows[j].cells[k].getAttribute("data-type");
                        //var dataStyle = (j < 3 ? "s64" : "s77");//tables[i].rows[j].cells[k].getAttribute("data-style");

                        var dataStyle = (j < 4 ? (j == 3 ? "s64" : "s62") : "s77");

                        var dataValue = tables[i].rows[j].cells[k].getAttribute("data-value");
                        dataValue = (dataValue) ? dataValue : tables[i].rows[j].cells[k].innerHTML;
                        var dataFormula = tables[i].rows[j].cells[k].getAttribute("data-formula");
                        dataFormula = (dataFormula) ? dataFormula : (appname == 'Calc' && dataType == 'DateTime') ? dataValue : null;

                        ctx = {
                            //attributeStyleID: (dataStyle == 'Currency' || dataStyle == 'Date') ? ' ss:StyleID="' + dataStyle + '"' : ''
                            attributeStyleID: ' ss:StyleID="' + dataStyle + '"'
                               , nameType: (dataType == 'Number' || dataType == 'DateTime' || dataType == 'Boolean' || dataType == 'Error') ? dataType : 'String'
                               , data: (dataFormula) ? '' : dataValue
                               , attributeFormula: (dataFormula) ? ' ss:Formula="' + dataFormula + '"' : ''
                        };
                        rowsXML += format(tmplCellXML, ctx);
                    }
                    rowsXML += '</Row>'
                }
            }
            ctx = { rows: rowsXML, nameWS: wsnames[i] || 'Sheet' + i };

            worksheetsXML += format(tmplWorksheetXML, ctx);
            rowsXML = "";
        }

        ctx = { created: (new Date()).getTime(), worksheets: worksheetsXML };
        workbookXML = format(tmplWorkbookXML, ctx);

        console.log(workbookXML);

        var link = document.createElement("A");
        link.href = uri + base64(workbookXML);
        link.download = wbname || 'Workbook.xls';
        link.target = '_blank';
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
    }
})();