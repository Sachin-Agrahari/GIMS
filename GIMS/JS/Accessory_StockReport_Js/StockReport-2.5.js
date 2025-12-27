var URL2 = "";
var URL = "Stock_report.aspx";

$(document).ready(function () {
    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
    });
    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");
    });
    $("#LblAdvance").click(function () {

        var src = $("#ImgExpand").attr('src');
        var tarr = src.split('/');
        var file = tarr[tarr.length - 1];
        var data = file.split('.')[0];

        if (data == 'Plus1') {
            $("#DvAdvanceFilter").slideDown(500);
            $("#ImgExpand").attr("src", "../../../images/minus.gif");

            openNav();
        }
        else {
            $("#DvAdvanceFilter").slideUp(500);
            closeNav();
            $("#ImgExpand").attr("src", "../../../images/Plus1.png");
        }

    });
    $("#BtnPrint").click(function () {
        printpage();
    });

    $("#BtnExport").click(function () {
        var Party = "Accessory_Stock";
        var panel = document.getElementById("DvSummaryPrint");
        window.open('data:application/vnd.ms-excel,' + encodeURIComponent(panel.innerHTML.replace('width:100%;display:none', 'width:100%;')));
    });

    $("#BtnShow").click(function () {
        var RepType = $("#DDLReportType").find('option:selected').val();
        if (RepType == 0 || RepType == 4)
            BindClosingStock();
        else if (RepType == 1 || RepType == 3)
            BindClosingStockDetail();
        else if (RepType == 2)
            BindClosingStockOP();

        closeNav();
        $("#ImgExpand").attr("src", "../../../images/Plus1.png");
        $("#DvAdvanceFilter").slideUp(500);

    });
    $("#txtFDate").change(function () {
        $("#BtnShow").removeClass();
        $("#BtnShow").addClass('btnNewHighlighted');
    });
    $("#txtTDate").change(function () {
        $("#BtnShow").removeClass();
        $("#BtnShow").addClass('btnNewHighlighted');
    });
    $("#DDLReportType").change(function () {
        $("#DvAdvanceFilter").slideUp('slow');
        $("#ImgExpand").attr("src", "../../../images/Plus1.png");
        $("#BtnShow").removeClass();
        $("#BtnShow").addClass('btnNewHighlighted');
        var reportType = $("#DDLReportType").find('option:selected').val();
        ResetControl();

        if (reportType == 1) {
            $("#DVStatus").show();
            $("#DvChkStyle").show();
            $("#DvChkGroup").show();
            $("#TrProcessGroup").show();
            $("#DvChkColourWise").show();
            openNav();
        }
        else {
            $("#DVStatus").hide();
            $("#DvChkStyle").hide();
            $("#DvDDLStyle").hide();
            $("#DvChkGroup").hide();
            $("#TrProcessGroup").hide();
            $("#DvChkColourWise").hide();
            closeNav();
        }
    });
    $("#ChkWithStyle").change(function () {
        $("#BtnShow").removeClass();
        $("#BtnShow").addClass('btnNewHighlighted');
        $('#DDLStyle').val(0).find('option:selected');

        var StyleCheck = ($(this).prop('checked') == false ? 0 : 1);
        if (StyleCheck == 1) {
            $("#DvDDLStyle").show();
        }
        else
            $("#DvDDLStyle").hide();


    });
    $("#DDLAccessory").change(function () {
        $("#BtnShow").removeClass();
        $("#BtnShow").addClass('btnNewHighlighted');
        BindDropdown('#DDLType', 5);
        BindDropdown('#DDLSize', 6);
        BindDropdown('#DDLColour', 7);
        BindVendor();
    });
    $("#DDLQuantityType").change(function () {
        $("#BtnShow").removeClass();
        $("#BtnShow").addClass('btnNewHighlighted');
    });
    $("#DDLEvaluationItem").change(function () {
        $("#BtnShow").removeClass();
        $("#BtnShow").addClass('btnNewHighlighted');
    });
    $("#ChkWithZero").change(function () {
        $("#BtnShow").removeClass();
        $("#BtnShow").addClass('btnNewHighlighted');
    });
    $("#ChkRateZero").change(function () {
        $("#BtnShow").removeClass();
        $("#BtnShow").addClass('btnNewHighlighted');
    });
    $("input[name='rdShippedStatus']").change(function () {

        $("#BtnShow").removeClass();
        $("#BtnShow").addClass('btnNewHighlighted');
    });
    $("#DDLAccessory").change(function () {
        $("#BtnShow").removeClass();
        $("#BtnShow").addClass('btnNewHighlighted');
    });
    $("#DDLStyle").change(function () {
        $("#BtnShow").removeClass();
        $("#BtnShow").addClass('btnNewHighlighted');
    });
    $('#ChkWithProcess').change(function () {
        $('#DDLProcess').val('0').find('option:selected');

        var ProcessCheck = ($(this).prop('checked') == false ? 0 : 1);
        if (ProcessCheck == 1) {
            $('#TrProcess').show();
        }
        else {
            $('#TrProcess').hide();
        }
    });



});
function OnLoadMethod(CompCode, Company, Factory, Username, Compname, GrpPermission, ApiPort, Fdate, AllPremises) {
    URL2 = ApiPort + "AccessoryStock";


    //var fdate = new Date("2017-04-01");
    var fdate = new Date(Fdate.trim());

    $('#txtFDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", fdate);

    $('#txtTDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $("#HCompcode").val(CompCode);

    if (AllPremises == 1)
        $(".AllPremises").show();
    else
        $(".AllPremises").hide();

    BindVendor();
    BindPremises();
    BindBuyer();

    setTimeout(function () {
        BindDropdown('#DDLAccessory', 1);
        BindDropdown('#DDLStyle', 2);
        BindDropdown('#DDLProcess', 3);
        BindClosingStock();
    }, 1000)


    //BindClosingStock();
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

function BindBuyer() {
    var Compcode = $("#HCompcode").val();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindBuyer",
        contentType: "application/json; charset=utf-8",
        data: {},
        async: false,
        dataType: "json",
        success: function (response) {
            var DataSource = response.d;
            var Ctrl = "DVBuyer";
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
                placeHolder: "Please select Buyer",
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


function BindVendor() {
    var Accessory = $("#DDLAccessory").find("option:selected").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindVendor",
        contentType: "application/json; charset=utf-8",
            data: { Accessory: JSON.stringify(Accessory) },
        dataType: "json",
        async: false,
        success: function (response) {
            var DataSource = response.d;
            var Ctrl = "DVVendor";
            $("#" + Ctrl).igCombo({
                dataSource: DataSource,
                width: 300,
                height: 28,
                dropDownWidth: 400,
                dropDownHeight: 300,
                textKey: "DataValue",
                valueKey: "DataId",
                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "contains",
                placeHolder: "Please select Wash Premises",
                dropDownOrientation: "bottom",
             //   headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
                multiSelection: {
                    enabled: false,
                    showCheckboxes: false,
                },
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

function BindClosingStock() {
    var Fabric_Yarn_Ledger = GetParameter(0);

    $.ajax(
        {
            type: "GET",
            url: URL2 + "/BindClosingStockReport",
            data: { modal: JSON.stringify(Fabric_Yarn_Ledger) },
            async: false,
            success: function (response) {
                $("#DvSummary").empty();
                $("#DvSummaryPrint").empty();
                $("#DvSummary").append(response);
                $("#DvSummaryPrint").append(response.toString().replace('480px', '100%'));

                $('#TblMain').DataTable({
                    "scrollY": "450px",
                    "scrollX": true,
                    "scrollCollapse": true,
                    "paging": false,
                    "bFilter": true,
                    "bInfo": false,
                    "ordering": false,
                });

                $("#BtnShow").removeClass();
                $("#BtnShow").addClass('btnNew');

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindClosingStockDetail() {
    var Fabric_Yarn_Ledger = GetParameter(0);

    $.ajax(
        {
            type: "GET",
            url: URL2 + "/BindClosingStockDetReport",
            data: { modal1: JSON.stringify(Fabric_Yarn_Ledger) },
            async: false,
            success: function (response) {
                $("#DvSummary").empty();
                $("#DvSummaryPrint").empty();
                $("#DvSummary").append(response);
                //  $("#DvSummaryPrint").append("<div> Shipped </div>");
                $("#DvSummaryPrint").append(response.toString().replace('480px', '100%'));

                $('#TblMain').DataTable({
                    "scrollY": "450px",
                    "scrollX": true,
                    "scrollCollapse": true,
                    "paging": false,
                    "bFilter": true,
                    "bInfo": false,
                    "ordering": false,
                });

                $("#BtnShow").removeClass();
                $("#BtnShow").addClass('btnNew');

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindClosingStockOP() {
    var Fabric_Yarn_Ledger = GetParameter(0);

    $.ajax(
        {
            type: "GET",
            url: URL2 + "/BindClosingStockOPReport",
            data: { modal2: JSON.stringify(Fabric_Yarn_Ledger) },
            async: false,
            success: function (response) {
                $("#DvSummary").empty();
                $("#DvSummaryPrint").empty();
                $("#DvSummary").append(response);
                $("#DvSummaryPrint").append(response.toString().replace('560px', '100%'));

                $('#TblMain').DataTable({
                    "scrollY": "450px",
                    "scrollX": true,
                    "scrollCollapse": true,
                    "paging": false,
                    "bFilter": true,
                    "bInfo": false,
                    "ordering": false,
                });

                $("#BtnShow").removeClass();
                $("#BtnShow").addClass('btnNew');

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function GetParameter(Type) {

    var GridJdata = new Array();

    var FromDate = $("#txtFDate").val();
    var ToDate = $("#txtTDate").val();
    var ReportType = $("#DDLReportType").find('option:selected').val()
    var Accessory = $("#DDLAccessory").find('option:selected').val();
    var QuantityType = $("#DDLQuantityType").find('option:selected').val();
    var CompCode = GetSelectedItemfromDropDown("DVPremises");//$("#HCompcode").val();
    var ChkWithZero = ($("#ChkWithZero").prop('checked') == false ? 0 : 1);
    var RateWithZero = ($("#ChkRateZero").prop('checked') == false ? 0 : 1);
    var Status = $("input[name='rdShippedStatus']:checked").val();
    var ItemType = $("#DDLEvaluationItem").find('option:selected').val();

    var WithStyle = ($("#ChkWithStyle").prop('checked') == false ? 0 : 1);
    var WithGroup = ($("#ChkWithGroup").prop('checked') == false ? 0 : 1);
    var StyleId = $("#DDLStyle").find('option:selected').val();

    var AccType = $("#DDLType").find('option:selected').val();
    var AccSize = $("#DDLSize").find('option:selected').val();
    var AccColour = $("#DDLColour").find('option:selected').val();

    var WithProcess = ($("#ChkWithProcess").prop('checked') == false ? 0 : 1);
    var WithProcessGroup = ($("#ChkWithProcessGroup").prop('checked') == false ? 0 : 1);
    var ColourWise = ($("#ChkColourWise").prop('checked') == false ? 0 : 1);

    var Process = $("#DDLProcess").find('option:selected').val();
    var Vendor = GetSelectedItemfromDropDown("DVVendor") == "" ? "0" : GetSelectedItemfromDropDown("DVVendor");
    var Buyer = GetSelectedItemfromDropDown("DVBuyer") == "" ? "" : GetSelectedItemfromDropDown("DVBuyer");
    var PartyType = $("#DDLPartyType").find('option:selected').val();

    GridJdata[0] = {
        "FromDate": FromDate
            , "ToDate": ToDate
            , "ReportType": ReportType
            , "Accessory": Accessory
            , "QuantityType": QuantityType
            , "CompCode": CompCode
            , "Type": Type
            , "WithZero": ChkWithZero
            , "RateWithZero": RateWithZero
            , "Status": Status
            , "ItemType": ItemType
            , "WithStyle": WithStyle
            , "StyleId": StyleId
            , "WithGroup": WithGroup
            , "AccType": AccType
            , "AccSize": AccSize
            , "AccColour": AccColour
            , "WithProcess": WithProcess
            , "WithProcessGroup": WithProcessGroup
            , "Process": Process
            , "Vendor": Vendor
            , "Buyer": Buyer
        , "PartyType": PartyType
        , "ColourWise": ColourWise
    }

    return GridJdata;
}
function printpage() {

    //  $("#TblMain").css("width", 100);

    var Party = "Accessory_Stock";
    var panel = document.getElementById("DvSummaryPrint");

    var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
    printWindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head>');
    printWindow.document.write(' <link href="/css/Stock_ledger_css/ledger.css" rel="stylesheet" />');
    printWindow.document.write('<link href="../../../css/jquery.dataTables.min.css" rel="stylesheet" />');
    printWindow.document.write('<link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />');
    printWindow.document.write(' <style> @page    {   size:  auto;      margin: 0mm;  }');
    printWindow.document.write('a { text-decoration: none ;color:black   }    a:hover    {        color:white;        text-decoration:none;        cursor:pointer;    }');
    printWindow.document.write('</style><title>' + Party + '</title>');
    printWindow.document.write('</head><body>');
    printWindow.document.write(panel.innerHTML.replace('width:100%;display:none', 'width:100%;'));
    printWindow.document.write('</body></html>');

    printWindow.document.close();

    setTimeout(function () {
        printWindow.print();
    }, 500);
    setTimeout(function () {
        printWindow.close();
    }, 500);


    return false;
}
function BindDropdown(Ctrl, index) {
    var Fabric_Yarn_Ledger = GetParameter(index);

    $.ajax(
        {
            type: "GET",
            url: URL2 + "/BindDropDown",
            data: { ItemModal: JSON.stringify(Fabric_Yarn_Ledger), index: JSON.stringify(index) },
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

function OpenClosingStock(Fab_ID, AccType, Size, ColorID, Units, GroupText, Style, Vendor, Buyer) {
    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;
 
    var FDate = $('#txtFDate').val();
    var TDate = $('#txtTDate').val();
    // var CompCode = $("#HCompcode").val();
    var CompCode = GetSelectedItemfromDropDown("DVPremises");

    var parameter = "style=" + Style + "&Key_Number=&Fab_ID=" + Fab_ID + "&PrintID=0&ColorID=" + ColorID + "";
    parameter += "&QualityID=0&MType=A&Import=&Size=" + Size + ""
    parameter += "&Process=&AccType=" + AccType + "&Filter=&Units=" + Units + "&CompCode=" + CompCode + "&FDate=" + FDate + "";
    parameter += "&TDate=" + TDate + "&width=0&GroupText=" + GroupText + "&Vendor=" + Vendor + "&Buyer=" + Buyer;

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
function ResetControl() {
    $('#DDLStyle').val('0').find('option:selected');
    $('#DDLProcess').val('0').find('option:selected');

    $('#TrProcess').hide();
    $('#ChkWithStyle').prop('checked', false);
    $('#ChkWithGroup').prop('checked', false);

    $('#ChkWithProcess').prop('checked', false);
    $('#ChkWithProcessGroup').prop('checked', false);

}