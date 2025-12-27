var URL = "Fabric_Summary.aspx";
var URL2 = "http://localhost:50229/api/Fabric_Ledger";
//var URL2 = "http://192.168.41.19:93/api/Fabric_Ledger";

$(document).ready(function () {
    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
    });
    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");
    });

    $("#BtnTransferIssue").hide();

    $("#BtnShow").click(function () {
        $("#BtnShow").removeClass();
        $("#BtnShow").addClass('btnNew');

        BindSummary();
    });
    $("#BtnPrint").click(function () {
        printpage();
    });
    $('#txtFDate').change(function () {
        $("#BtnShow").removeClass();
        $("#BtnShow").addClass('btnNewHighlighted');
        BindDropdown("#DDLParty", 1);
        BindDropdown("#DDLFabric", 2);
        BindDropdown("#DDLQuality", 3);
        BindDropdown("#DDLProcess", 4);
    });
    $('#txtTDate').change(function () {
        $("#BtnShow").removeClass();
        $("#BtnShow").addClass('btnNewHighlighted');

        BindDropdown("#DDLParty", 1);
        BindDropdown("#DDLFabric", 2);
        BindDropdown("#DDLQuality", 3);
        BindDropdown("#DDLProcess", 4);
    });
    $('#DDLParty').change(function () {
        $("#BtnShow").removeClass();
        $("#BtnShow").addClass('btnNewHighlighted');

        if ($('#DDLParty').find("option:selected").val() == "0")
            $("#BtnTransferIssue").hide();
        else
            $("#BtnTransferIssue").show();

        BindDropdown("#DDLFabric", 2);
        BindDropdown("#DDLProcess", 4);
    });

    $("#DDLFabric").change(function () {
        $("#BtnShow").removeClass();
        $("#BtnShow").addClass('btnNewHighlighted');
        BindDropdown("#DDLQuality", 3);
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

    $("#BtnTransferIssue").click(function () {

        var FromDate = $("#txtFDate").val();
        var ToDate = $("#txtTDate").val();

        var GroupBy = GetGropValue().replace(/\+/g, '*');
        var Party = $("#DDLParty").find('option:selected').val()
        var Fabric = $("#DDLFabric").find('option:selected').val();
        var Quality = $("#DDLQuality").find('option:selected').val();
        var Process = ($("#DDLProcess").find('option:selected').text() == "-Select-" ? "" : $("#DDLProcess").find('option:selected').text());
        var CompCode = $("#HCompcode").val();
        var WithZero = ($("#ChkWithZero").prop('checked') == false ? 0 : 1);
        var PO_No = $("#TxtPO_No").val();
        var SortPONo = ($("#ChkSortPONo").prop('checked') == false ? 0 : 1);

        var URL = "";
        URL = "/ExportOrder/UpDation/Company_Issue_Transfer/Company_Issue_Transfer.aspx?FromDate=" + FromDate + "&ToDate=" + ToDate + "&GroupBy=" + GroupBy
            + "&Party=" + Party + "&Fabric=" + Fabric + "&Quality=" + Quality + "&Process=" + Process
            + "&CompCode=" + CompCode + "&WithZero=" + WithZero + "&PO_No=" + PO_No + "&SortPONo=" + SortPONo + "";

        window.open(URL, 'ModalPopUp', 'width=900,height=1000,left=200,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');

    });

});

function OnLoadMethod(CompCode, Company, Factory, Username, Compname, GrpPermission, ApiPort, Fdate, Key_Number) {
    URL2 = ApiPort + "Fabric_Ledger";

    if (GrpPermission == 1) {
        $("#TDGroupblank").hide();
        $("#TDGroup").show();

    }
    else {
        $("#TDGroupblank").show();
        $("#TDGroup").hide();
    }
    var fdate = new Date(Fdate.trim());
    //var fdate = new Date("2017-04-01");

    $('#txtFDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", fdate);

    $('#txtTDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $("#HCompcode").val(CompCode);

    if (Key_Number != "") {
        $("#BtnShow").hide();
        $("#ChkWithZero").prop('checked', true);
    }

    BindSummary(Key_Number);
    BindDropdown("#DDLParty", 1);
    BindDropdown("#DDLFabric", 2);
    BindDropdown("#DDLProcess", 4);

}
function BindSummary(Key_Number) {
    var Fabric_Yarn_Ledger = GetParameter(0, Key_Number);

    $.ajax(
        {
            type: "GET",
            url: URL2 + "/BindReport",
            data: { modal: JSON.stringify(Fabric_Yarn_Ledger) },
            success: function (response) {
                $("#DvSummary").empty();
                $("#DvSummary").append(response);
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

    $("#TrHeading1").css('display', '');
    $("#TrHeading2").css('display', '');
    var panel = document.getElementById("DvSummary");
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
    }, 500);
    setTimeout(function () {
        printWindow.close();
    }, 500);
    $("#TrHeading1").css('display', 'none');
    $("#TrHeading2").css('display', 'none');
    return false;
}
function BindDropdown(Ctrl, Type) {

    var Fabric_Yarn_Ledger = GetParameter(Type);

    $.ajax(
        {
            type: "GET",
            url: URL2 + "/BindDropDown",
            data: { NewModal: JSON.stringify(Fabric_Yarn_Ledger) },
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
function GetParameter(Type, Key_Number) {
    var GridJdata = new Array();

    var FromDate = $("#txtFDate").val();
    var ToDate = $("#txtTDate").val();

    var GroupBy = GetGropValue();
    var Party = $("#DDLParty").find('option:selected').val()
    var Fabric = $("#DDLFabric").find('option:selected').val();
    var Quality = $("#DDLQuality").find('option:selected').val();
    var Process = ($("#DDLProcess").find('option:selected').text() == "-Select-" ? "" : $("#DDLProcess").find('option:selected').text());
    var CompCode = $("#HCompcode").val();
    var WithZero = ($("#ChkWithZero").prop('checked') == false ? 0 : 1);
    var PO_No = $("#TxtPO_No").val();
    var SortPONo = ($("#ChkSortPONo").prop('checked') == false ? 0 : 1);

    GridJdata[0] = {
        "FromDate": FromDate
            , "ToDate": ToDate
            , "GroupBy": GroupBy
            , "Party": Party
            , "Fabric": Fabric
            , "Quality": Quality
            , "Process": Process
            , "CompCode": CompCode
            , "Type": Type
            , "WithZero": WithZero
            , "PO_No": PO_No
            , "SortPONo": SortPONo
            , "Key_Number": Key_Number
    }

    return GridJdata;
}
function OpenDetailPop(Key_Number, PO_No, GroupDetail, Vendor, Fabric, Quality, Process) {
    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;

    var SortPONo = ($("#ChkSortPONo").prop('checked') == false ? 0 : 1);

    var FromDate = $("#txtFDate").val();
    var ToDate = $("#txtTDate").val();
    var GroupBy = GetGropValue();
    // var Party = $("#DDLParty").find('option:selected').val()
    //  var Fabric = $("#DDLFabric").find('option:selected').val();
    //  var Quality = $("#DDLQuality").find('option:selected').val();
    //  var Process = ($("#DDLProcess").find('option:selected').text() == "-Select-" ? "" : $("#DDLProcess").find('option:selected').text());

    var WithZero = ($("#ChkWithZero").prop('checked') == false ? 0 : 1);

    var CompCode = $("#HCompcode").val();

    Linkurl = "/ExportOrder/Report/Fabric_Yarn_Ledger/FabricDetail.aspx?FromDate=" + FromDate + "&ToDate=" + ToDate + "&GroupBy=" + GroupDetail + "&Party=" + Vendor + "&Fabric=" + Fabric + "";
    Linkurl += "&Quality=" + Quality + "&Process=" + Process + "&CompCode=" + CompCode + "&WithZero=" + WithZero + "&SortPONo=" + SortPONo + "&PO_No=" + PO_No + "&Key_Number=" + Key_Number + "";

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