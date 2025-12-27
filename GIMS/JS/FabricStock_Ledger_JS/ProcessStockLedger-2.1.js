var URL2 = "http://192.168.41.19:93/api/ProcessStock";
var URL = "ProcessStock_Ledger.aspx";

$(document).ready(function () {
    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
    });
    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");
    });
    $("#BtnShow").click(function () {
        $('#HKey_Number').val('');
        $("#BtnShow").removeClass();
        $("#BtnShow").addClass('btnNew');

        BindSummary('');
    });
    $("#BtnPrint").click(function () {
        printpage();
    });
    $('#txtFDate').change(function () {
        $("#BtnShow").removeClass();
        $("#BtnShow").addClass('btnNewHighlighted');
        BindDropdown("#DDLFabric", 1);
    });
    $('#txtTDate').change(function () {
        $("#BtnShow").removeClass();
        $("#BtnShow").addClass('btnNewHighlighted');

        BindDropdown("#DDLFabric", 1);
    });
    $('#DDLItemType').change(function () {
        if ($(this).find('option:selected').val() == 0)
            $("#lblMatType").text('All');
        else if ($(this).find('option:selected').val() == 1)
            $("#lblMatType").text('Yarn');
        else if ($(this).find('option:selected').val() == 2)
            $("#lblMatType").text('Fabric');
        BindDropdown("#DDLFabric", 1);

        $("#BtnShow").removeClass();
        $("#BtnShow").addClass('btnNewHighlighted');
    });
    $("#DDLFabric").change(function () {
        $("#BtnShow").removeClass();
        $("#BtnShow").addClass('btnNewHighlighted');
        BindDropdown("#DDLQuality", 2);
    });
    $("#DDLQuality").change(function () {
        $("#BtnShow").removeClass();
        $("#BtnShow").addClass('btnNewHighlighted');
    });
    $("#DDLProcess").change(function () {
        $("#BtnShow").removeClass();
        $("#BtnShow").addClass('btnNewHighlighted');
    });
    $("#ChkWithZero").change(function () {
        $("#BtnShow").removeClass();
        $("#BtnShow").addClass('btnNewHighlighted');
    });
    $("#DDLFilters").change(function () {
        $("#BtnShow").removeClass();
        $("#BtnShow").addClass('btnNewHighlighted');
    });
    $("#ChkWidth").change(function () {
        $("#BtnShow").removeClass();
        $("#BtnShow").addClass('btnNewHighlighted');
    });
    $("#ChkStyle").change(function () {
        $("#RdAll").prop('checked', true);

        $("#BtnShow").removeClass();
        $("#BtnShow").addClass('btnNewHighlighted');
        $("#DVShipped").slideToggle();

    });
    $("input[name='Rdstatus']").change(function () {

        $("#BtnShow").removeClass();
        $("#BtnShow").addClass('btnNewHighlighted');
    });

});
function OnLoadMethod(CompCode, Company, Factory, Username, Compname, GrpPermission, ApiPort, Fdate, Key_Number, AllPremises) {
    URL2 = ApiPort + "ProcessStock";
    if (Key_Number != '') {
        $('#HKey_Number').val(Key_Number);
        $("#ChkStyle").prop('checked', 'checked');
        $("#ChkWithZero").prop('checked', 'checked');
        // $("#ChkStyle").trigger('change');
    }
    $("#HCompcode").val(CompCode);

    //if (GrpPermission == 1) {
    //    $("#TDGroupblank1").hide();
    //    $("#TDGroupblank2").hide();
    //    $("#TDGroup1").show();
    //    $("#TDGroup2").show();

    //}
    //else {
    //    $("#TDGroupblank1").show();
    //    $("#TDGroupblank2").show();
    //    $("#TDGroup1").hide();
    //    $("#TDGroup2").hide();
    //}
    // var fdate = new Date("2017-04-01");

    var fdate = new Date(Fdate.trim());

    if (AllPremises == 1)
        $(".AllPremises").show();
    else
        $(".AllPremises").hide();

    BindPremises();

    $('#txtFDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", fdate);

    $('#txtTDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");


    BindDropdown("#DDLFabric", 1);
    //  BindDropdown("#DDLFabric", 2);
    BindDropdown("#DDLProcess", 3);
    BindSummary(Key_Number);

}


function BindPremises() {
    var Compcode = $("#HCompcode").val();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindPremises",
        contentType: "application/json; charset=utf-8",
        data: {},
        async: false,
        dataType: "json",
        success: function (response) {
            var DataSource = response.d;
            var Ctrl = "DVPremises";
            $("#" + Ctrl).igCombo({
                dataSource: DataSource,
                width: 300,
                height: 28,
                dropDownWidth: 250,
                dropDownHeight: 300,
                textKey: "DataValue",
                valueKey: "DataId",
                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "contains",
                placeHolder: "Please select Wash Premises",
                dropDownOrientation: "bottom",
                headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
                multiSelection: {
                    enabled: true,
                    showCheckboxes: true,
                },

            });

            $("#" + Ctrl).igCombo("value", Compcode);


        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}


function BindSummary(Key_Number) {
    var Fabric_Yarn_Ledger = GetParameter(0, Key_Number);

    $.ajax(
        {
            type: "GET",
            url: URL2 + "/BindReport",
            data: { modal: JSON.stringify(Fabric_Yarn_Ledger) },
            async: false,
            success: function (response) {


                $("#DvSummaryPrint").empty();
                $("#DvSummary").empty();
                $("#DvSummary").append(response);
                $("#DvSummaryPrint").append(response);

                $('#TblMain').DataTable({
                    "scrollY": "450px",
                    // "scrollX": true,
                    //"scrollCollapse": true,
                    "paging": false,
                    "bFilter": true,
                    "bInfo": false,
                    "ordering": false,

                });

                setTimeout(function () {
                    $("#DvSummaryPrint").find('#TrHeading1').css('display', '');
                    $("#DvSummaryPrint").find('#TrHeading2').css('display', '');
                }, 20);


            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function GetGropValue() {
    var Values = "";
    var count = 0;
    $('input[name=GroupItem]:checked').each(function () {
        if (count != 0)
            Values += $(this).val() + "+\'' \''+";
        count += 1;
    });

    return Values.slice(0, -1);
}
function printpage() {
    //  var originalContents = document.body.innerHTML;
    // var printReport = document.getElementById('DvSummary').innerHTML;
    // document.body.innerHTML = printReport;
    // window.print();
    //  document.body.innerHTML = originalContents;

    var Party = $("#DDLParty").find('option:selected').text();
    if (Party == '-Select-') {
        Party = "Fabric_Summary";
    }

    //$("#TrHeading1").css('display', '');
    //$("#TrHeading2").css('display', '');
    var panel = document.getElementById("DvSummaryPrint");

    var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
    printWindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head>');
    printWindow.document.write(' <style> @page    {   size:  auto;      margin: 0mm;  }');
    printWindow.document.write('a { text-decoration: none ;color:black   }    a:hover    {        color:white;        text-decoration:none;        cursor:pointer;    }');
    printWindow.document.write('.table {');
    printWindow.document.write('font: normal 11px Arial, Helvetica, sans-serif;');
    printWindow.document.write('border-collapse: collapse;font-size:12px;font-family:Calibri;  ');
    printWindow.document.write('width: 100%;');
    printWindow.document.write('}');
    printWindow.document.write('.table tr{ height:25px;    }');


    printWindow.document.write('.TdLeftHeader {');
    printWindow.document.write('text-align: left;');
    printWindow.document.write('vertical-align: middle;');
    printWindow.document.write('font-weight: bold;');
    printWindow.document.write('width: 150px;');
    printWindow.document.write('padding-left: 5px;');
    printWindow.document.write('}');
    printWindow.document.write('.TdRightHeader {');
    printWindow.document.write('text-align: right;');
    printWindow.document.write('vertical-align: middle;');
    printWindow.document.write('font-weight: bold;');
    printWindow.document.write('width: 60px;');
    printWindow.document.write('padding-right: 5px;');
    printWindow.document.write('}');

    printWindow.document.write('.TdLeft {');
    printWindow.document.write('text-align: left;');
    printWindow.document.write('vertical-align: middle;');
    printWindow.document.write('font-weight: normal;');
    printWindow.document.write('  width: 150px;');
    printWindow.document.write('padding-left: 5px;');
    printWindow.document.write('}');

    printWindow.document.write('.TdRight {');
    printWindow.document.write('text-align: right;');
    printWindow.document.write('vertical-align: middle;');
    printWindow.document.write('font-weight: normal;');
    printWindow.document.write('width: 60px;');
    printWindow.document.write('padding-right: 5px;');
    printWindow.document.write('}');

    printWindow.document.write('.TRGroup {');
    printWindow.document.write('text-align: left;');
    printWindow.document.write('vertical-align: middle;');
    printWindow.document.write('font-weight: bold;');
    printWindow.document.write('padding-left: 5px;');
    printWindow.document.write('}');

    printWindow.document.write('.TRGroupHead {');
    printWindow.document.write('text-align: center;');
    printWindow.document.write('vertical-align: middle;');
    printWindow.document.write('font-weight: bold;');
    printWindow.document.write('padding-left: 5px;');
    printWindow.document.write('}');

    printWindow.document.write('.TRGroupTotal {');
    printWindow.document.write('text-align: right;');
    printWindow.document.write('vertical-align: middle;');
    printWindow.document.write('font-weight: bold;');
    printWindow.document.write('padding-right: 5px;');
    printWindow.document.write('}');

    printWindow.document.write('.TextDate {');
    printWindow.document.write('position: relative;');
    printWindow.document.write('border-radius: 3px;');
    printWindow.document.write('background-color: white;');
    printWindow.document.write('border: solid grey 1px;');
    printWindow.document.write('width: 115px;');
    printWindow.document.write('height: 18px;');
    printWindow.document.write('font-weight: 200;');
    printWindow.document.write('box-shadow: 1px 1px 5px #CCC;');
    printWindow.document.write('}');

    printWindow.document.write('.TdHead {');
    printWindow.document.write('font-family: Calibri;');
    printWindow.document.write('font-size: 11px;');
    printWindow.document.write('width: 150px;');
    printWindow.document.write('}');

    printWindow.document.write('.TdHeadname {');
    printWindow.document.write('font-family: Calibri;');
    printWindow.document.write('font-size: 11px;');
    printWindow.document.write('width: 60px;');
    printWindow.document.write('text-align: left;');
    printWindow.document.write('}');

    printWindow.document.write('.TdHead2 {');
    printWindow.document.write('font-family: Calibri;');
    printWindow.document.write('font-size: 11px;');
    printWindow.document.write('}');

    printWindow.document.write('.DropDown {');
    printWindow.document.write('position: relative;');
    printWindow.document.write('border-radius: 3px;');
    printWindow.document.write('background-color: white;');
    printWindow.document.write('border: solid grey 1px;');
    printWindow.document.write('width: 120px;');
    printWindow.document.write('    height: 22px;');
    printWindow.document.write('font-weight: 200;');
    printWindow.document.write('box-shadow: 1px 1px 5px #CCC;');
    printWindow.document.write('}');

    printWindow.document.write('.btnNew {');
    printWindow.document.write('font: bold 11px Arial, Helvetica, sans-serif;');
    printWindow.document.write('color: #FFFFFF;');
    printWindow.document.write('text-align: center;');
    printWindow.document.write('width: 75px;');
    printWindow.document.write('height: 25px; cursor: pointer;');
    printWindow.document.write(' background: url(../../../images/btn1.png);');
    printWindow.document.write('}');

    printWindow.document.write('</style><title>' + Party + '</title>');
    printWindow.document.write('</head><body>');
    printWindow.document.write(panel.innerHTML);
    printWindow.document.write('</body></html>');

    printWindow.document.close();


    setTimeout(function () {
        printWindow.print();
        //$("#TrHeading1").css('display', 'none');
        //$("#TrHeading2").css('display', 'none');

    }, 500);
    setTimeout(function () {
        printWindow.close();
    }, 500);

    return false;
}
function BindDropdown(Ctrl, Type) {

    var Fabric_Yarn_Ledger = GetParameter(Type, '');

    $.ajax(
        {
            type: "GET",
            url: URL2 + "/BindDropDown",
            data: { NewModal: JSON.stringify(Fabric_Yarn_Ledger) },
            async: false,
            success: function (data) {
                $(Ctrl).find('option').remove();
                $(Ctrl).append($("<option></option>").attr("value", "0").text("-Select-"));
                $.each(data, function (key, item) {
                    $(Ctrl).append($("<option></option>").attr("value", item.DataId).text(item.DataValue));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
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
    if (checkedItems.length > 2)
        checkedItems = checkedItems.substring(0, checkedItems.length - 1);
    return checkedItems;
}

function GetParameter(Type, Key_Number) {

    var Width = ($("#ChkWidth").is(':checked')) ? true : false;
    var Style = ($("#ChkStyle").is(':checked')) ? true : false;

    var GridJdata = new Array();
    var FromDate = $("#txtFDate").val();
    var ToDate = $("#txtTDate").val();

    // var GroupBy = GetGropValue();
    var ItemType = $("#DDLItemType").find('option:selected').val()
    var Fabric = $("#DDLFabric").find('option:selected').val();
    var Quality = $("#DDLQuality").find('option:selected').val();
    var Process = ($("#DDLProcess").find('option:selected').text() == "-Select-" ? "" : $("#DDLProcess").find('option:selected').text());
   // var CompCode = $("#HCompcode").val();
    var CompCode = GetSelectedItemfromDropDown("DVPremises");//$("#HCompcode").val();
    var WithZero = ($("#ChkWithZero").prop('checked') == false ? 0 : 1);
    var Filters = $("#DDLFilters").find('option:selected').val();
    if (Width) {
        Filters += "," + "Width";
    }
    if (Style) {
        Filters += "," + "Style";
    }

    var Status = $("input[name='Rdstatus']:checked").val();
    var WithoutLiability = ($("#ChkLiability").prop('checked') == false ? 0 : 1);
    var OnlyLiability = ($("#ChkOnlyLiability").prop('checked') == false ? 0 : 1);
    var PartyType = $("#DDLPartyType").find('option:selected').val();

    GridJdata[0] = {
        "FromDate": FromDate
            , "ToDate": ToDate
            , "GroupBy": Filters
            , "ItemType": ItemType
            , "Fabric": Fabric
            , "Quality": Quality
            , "Process": Process
            , "CompCode": CompCode
            , "Type": Type
            , "WithZero": WithZero
            , "Status": Status
            , "WithoutLiability": WithoutLiability
            , "Key_Number": Key_Number
            , "Liability": OnlyLiability
          , "PartyType": PartyType
    }

    return GridJdata;
}
function OpenDetailPop(style, Key_Number, Fab_ID, PrintID, ColorID, QualityID, MType, Import, Size, Process, AccType, Filter, Units, width) {
    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;


    var FDate = $('#txtFDate').val();
    var TDate = $('#txtTDate').val();
    var CompCode = $("#HCompcode").val();

    var Key_Number = $('#HKey_Number').val();
    if (Key_Number != '') {
        CompCode = '';
    }
    var GroupText = $("#DDLFilters").find('option:selected').val();
    var WidthChek = ($('#ChkWidth').prop('checked') == true ? 1 : 0);

    var parameter = "style=" + style + "&Key_Number=" + Key_Number + "&Fab_ID=" + Fab_ID + "&PrintID=" + PrintID + "&ColorID=" + ColorID + "";
    parameter += "&QualityID=" + QualityID + "&MType=" + MType + "&Import=" + Import + "&Size=" + Size + ""
    parameter += "&Process=" + Process + "&AccType=" + AccType + "&Filter=" + Filter + "&Units=" + Units + "&CompCode=" + CompCode + "&FDate=" + FDate + "";
    parameter += "&TDate=" + TDate + "&width=" + width + "&GroupText=" + GroupText + "&WidthChek=" + WidthChek + "";

    Linkurl = "/Production/Report/MatCompleteDet/MatCompleteDetail.aspx?" + parameter + "";
    window.open(Linkurl, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');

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