var URL = "Summary.aspx";
//var URL2 = "http://localhost:50229/api/Yarn_Ledger";
//var URL2 = "http://localhost:50229/api/FabricDetail";

var URL2 = "192.168.41.19:93/api/FabricDetail";

$(document).ready(function () {
    $("#BtnPrint").click(function () {
        printpage();
    });
});
function OnLoadMethod(CompCode, Company, Factory, Username, Compname, GrpPermission, GroupName, FromDate, ToDate, Party
    , Fabric, Quality, Process, WithZero, ApiPort, PO_No, SortPONo, Key_Number) {

    URL2 = ApiPort + "FabricDetail";

    $("#HCompCode").val(CompCode);
    $("#HGroupName").val(GroupName);
    $("#HFromDate").val(FromDate);
    $("#HToDate").val(ToDate);
    $("#HParty").val(Party);
    $("#HFabric").val(Fabric);
    $("#HQuality").val(Quality);
    $("#HProcess").val(Process);
    $("#HWithZero").val(WithZero);
    $("#HPO_No").val(PO_No);
    $("#HSortPONo").val(SortPONo);

    BindSummary(Key_Number);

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
function printpage() {
    //  var originalContents = document.body.innerHTML;
    // var printReport = document.getElementById('DvSummary').innerHTML;
    // document.body.innerHTML = printReport;
    // window.print();
    //  document.body.innerHTML = originalContents;

    var Party = $("#LblVendor").text();

    var panel = document.getElementById("DvSummary");
    var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
    printWindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head>');
    printWindow.document.write(' <style> @page    {   size:  auto;      margin: 0mm;  }');

    printWindow.document.write(' .table {');
    printWindow.document.write('font: normal 11px Arial, Helvetica, sans-serif;');
    printWindow.document.write('border-collapse: collapse;');
    printWindow.document.write('font-size: 12px;');
    printWindow.document.write('font-family: Calibri;   }');
   // table thead {display: table-header-group;}  table tfoot { display: table-footer-group;}  table tbody { display: table-row-group;}  .page-break { page-break-before:always;}");


    printWindow.document.write('.table tr {');
    printWindow.document.write('height: 25px;');
    printWindow.document.write('}');

    printWindow.document.write('.TdLeftHeader {');
    printWindow.document.write('text-align: left;');
    printWindow.document.write('vertical-align: middle;');
    printWindow.document.write('font-weight: bold;');
    printWindow.document.write('padding-left: 5px;');
    printWindow.document.write('}');

    printWindow.document.write('.TdCenterHeader {');
    printWindow.document.write('text-align: center;');
    printWindow.document.write('vertical-align: middle;');
    printWindow.document.write('font-weight: bold;');
    printWindow.document.write('padding-left: 5px;    }');

    printWindow.document.write('.TdRightHeader {');
    printWindow.document.write('text-align: right;');
    printWindow.document.write('vertical-align: middle;');
    printWindow.document.write('font-weight: bold;');
    printWindow.document.write('padding-right: 5px;');
    printWindow.document.write('}');

    printWindow.document.write('.TdLeft {');
    printWindow.document.write('text-align: left;');
    printWindow.document.write('vertical-align: middle;');
    printWindow.document.write('font-weight: normal;');
    printWindow.document.write('padding-left: 5px;');
    printWindow.document.write('}');

    printWindow.document.write(' .TdRight {');
    printWindow.document.write('text-align: right;');
    printWindow.document.write('vertical-align: middle;');
    printWindow.document.write('font-weight: normal;');
    printWindow.document.write('padding-right: 5px;   }');

    printWindow.document.write('.TRGroup {');
    printWindow.document.write('text-align: left;');
    printWindow.document.write('vertical-align: middle;');
    printWindow.document.write('font-weight: bold;');
    printWindow.document.write('padding-left: 5px;    }');

    printWindow.document.write('.TRGroupHead {');
    printWindow.document.write('text-align: center;');
    printWindow.document.write('vertical-align: middle;');
    printWindow.document.write('font-weight: bold;');
    printWindow.document.write('padding-left: 5px;   }');

    printWindow.document.write('.TRGroupTotal {');
    printWindow.document.write('text-align: right;');
    printWindow.document.write('vertical-align: middle;');
    printWindow.document.write('font-weight: bold;');
    printWindow.document.write('padding-right: 5px;   }');

    printWindow.document.write('.TextDate {');
    printWindow.document.write('position: relative;');
    printWindow.document.write('border-radius: 3px;');
    printWindow.document.write('background-color: white;');
    printWindow.document.write('border: solid grey 1px;');
    printWindow.document.write('width: 115px;');
    printWindow.document.write('height: 18px;');
    printWindow.document.write('font-weight: 200;');
    printWindow.document.write('box-shadow: 1px 1px 5px #CCC;    }');

    printWindow.document.write('.TdHead {');
    printWindow.document.write('font-family: Calibri;');
    printWindow.document.write('font-size: 11px;');
    printWindow.document.write('width: 150px;    }');

    printWindow.document.write('.TdHeadname {');
    printWindow.document.write('font-family: Calibri;');
    printWindow.document.write('font-size: 11px;');
    printWindow.document.write('width: 60px;');
    printWindow.document.write('text-align: left;    }');

    printWindow.document.write('.TdHead2 {');
    printWindow.document.write('font-family: Calibri;');
    printWindow.document.write('font-size: 11px;    }');

    printWindow.document.write('.DropDown {');
    printWindow.document.write('position: relative;');
    printWindow.document.write('border-radius: 3px;');
    printWindow.document.write('background-color: white;');
    printWindow.document.write('border: solid grey 1px;');
    printWindow.document.write('width: 120px;');
    printWindow.document.write('height: 22px;');
    printWindow.document.write('font-weight: 200;');
    printWindow.document.write('box-shadow: 1px 1px 5px #CCC;    }');

    printWindow.document.write('.btnNew {');
    printWindow.document.write('font: bold 11px Arial, Helvetica, sans-serif;');
    printWindow.document.write('color: #FFFFFF;');
    printWindow.document.write('text-align: center;');
    printWindow.document.write('width: 75px;');
    printWindow.document.write('height: 25px;');
    printWindow.document.write('cursor: pointer;');
    printWindow.document.write('background: url(../../../images/btn1.png);    }');

    printWindow.document.write('@media only print {');
    printWindow.document.write('#DvSummary {');
    printWindow.document.write('width: auto;');
    printWindow.document.write('height: auto;');
    printWindow.document.write('overflow: visible;');
    printWindow.document.write('background-color: white;          }    }');

    printWindow.document.write('@page {');
    printWindow.document.write('size: auto;');
    printWindow.document.write('margin: 0mm;    }');

    printWindow.document.write('#wait {');
    printWindow.document.write('text-align: center;');
    printWindow.document.write('display: none;');
    printWindow.document.write('width: 200px;');
    printWindow.document.write('height: 89px;');
    printWindow.document.write('border: 0px solid black;');
    printWindow.document.write('position: absolute;');
    printWindow.document.write('top: 50%;');
    printWindow.document.write('left: 50%;');
    printWindow.document.write('padding: 2px;    }');

    printWindow.document.write('</style><title>' + Party + '</title>');
    printWindow.document.write('</head><body>');
    printWindow.document.write(panel.innerHTML);
    printWindow.document.write('</body></html>');
    // printWindow.document.close();
    setTimeout(function () {
        printWindow.print();
    }, 500);
    setTimeout(function () {
          printWindow.close();
    }, 500);
    return false;
}
function GetParameter(Type, Key_Number) {
    var GridJdata = new Array();

    var CompCode = $("#HCompCode").val();
    var GroupName = $("#HGroupName").val().split(',');


    var FromDate = $("#HFromDate").val();
    var ToDate = $("#HToDate").val();
    var Party = $("#HParty").val();
    var Fabric = $("#HFabric").val();
    var Quality = $("#HQuality").val();
    var Process = $("#HProcess").val();
    var Values = "";
    $.each(GroupName, function (index, value) {

        Values += value + "+\'' \''+";
    });

    var GroupBy = Values.slice(0, -1);
    var WithZero = $("#HWithZero").val();

    var PO_No = $("#HPO_No").val();
    var SortPONo = $("#HSortPONo").val();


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