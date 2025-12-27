<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_UpDation_TaxInvoice_MonthlyTaxInvoice" Codebehind="MonthlyTaxInvoice.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />

    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>

    <link href="/css/jquery.dataTables.min.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery.dataTables.min.js" type="text/javascript"></script>

    <script type="text/javascript">
        var URL = 'MonthlyTaxInvoice.aspx';

        $(document).ready(function () {
            $('#txtFromDate').datepicker({
                dateFormat: 'dd-M-yy',
                maxDate: 0,
            }).datepicker("setDate", "-20");

            $('#txtToDate').datepicker({
                dateFormat: 'dd-M-yy',
                maxDate: 0,
            }).datepicker("setDate", "0");

            BindCompany();
            $('#BtnExecute').click(function () {
                BindReport();
            });


            BindVendor();

            BindReport();

            $('#txtFromDate').change(function () {
                BindVendor();
            });
            $('#txtToDate').change(function () {
                BindVendor();
            });
            $('#DDLCompany').change(function () {
                BindVendor();
            });
        });
        function BindReport() {
            var FromDate = $('#txtFromDate').val();
            var ToDate = $('#txtToDate').val();
            var Company = $('#DDLCompany').find('option:selected').val();
            var Party = GetValue('DV_Party');// $('#DDLParty').find('option:selected').val();

            $.ajax(
          {
              type: "GET",
              url: URL + "/BindReport",
              contentType: "application/json; charset=utf-8",
              data: { FromDate: JSON.stringify(FromDate), ToDate: JSON.stringify(ToDate), Company: JSON.stringify(Company), Party: JSON.stringify(Party) },
              dataType: "json",
              async: false,
              success: function (response) {
                  $('#MainDiv').html('');
                  $('#Printarea').html('');
                  var sou = response.d;
                  $('#MainDiv').append(sou);


                  $('#Printarea').append(sou);

                  var table = $('#Tblmain').DataTable({
                      "scrollY": "400px",
                      "scrollCollapse": true,
                      "paging": false,
                      "scrollX": false,
                      "ordering": false,

                  });

                  $('#Tblmain tbody').on('click', 'td.details-control', function () {
                      var tr = $(this).closest('tr');
                      var row = table.row(tr);
                      var CurrRow = tr.attr('id');


                      if (row.child.isShown()) {
                          // This row is already open - close it
                          row.child.hide();
                          tr.removeClass('shown');
                      }

                      else {

                          // Open this row
                          row.child(format(row.data(), CurrRow)).show();
                          tr.addClass('shown');

                      }

                  });
                  //table.rows().every(function () {

                  //    // If row has details collapsed
                  //    if (!this.child.isShown()) {
                  //        // Open this row
                  //        this.child(format(this.data())).show();
                  //        $(this.node()).addClass('shown');

                  //    }

                  //});
                  function format(d, CurrRow) {

                      var Datatype = $('#HDatatype' + CurrRow).val();
                      var Vendor = $('#HVendor' + CurrRow).val();
                      var CompCode = $('#HCompCode' + CurrRow).val();
                      var Tax_Invoice_No = $('#HTax_Invoice_No' + CurrRow).val();


                      var Newarr;
                      $.ajax(
                             {
                                 type: "GET",
                                 url: URL + "/BindInvoiceDetail",
                                 contentType: "application/json; charset=utf-8",
                                 data: { Datatype: JSON.stringify(Datatype), Vendor: JSON.stringify(Vendor), CompCode: JSON.stringify(CompCode), Tax_Invoice_No: JSON.stringify(Tax_Invoice_No) },
                                 dataType: "json",
                                 async: false,
                                 success: function (response) {
                                     Newarr = response.d;
                                 },
                                 failure: function (errMsg) {
                                     $('#errorMessage').text(errMsg);
                                 }
                             });

                      var RetTable = '';
                      RetTable = '<table cellpadding="5" cellspacing="0" border="0" style="padding-left:225px;">';

                      $.each(Newarr, function () {

                          RetTable += '<tr>';
                          RetTable += '<td style="border: none;"> <b>Challan #:- &nbsp;&nbsp;&nbsp;</b></td><td style="border: none;">  <a herf="javascript:void(0);" ';
                          RetTable += ' onclick="OpenChallanReport(\'' + this.ChallanNo + '\',' + CurrRow + ')"><u style="color:blue">' + this.ChallanNo + '</u></a></td> ';

                          RetTable += '<td style="border: none;">   <b>Amount :-</b></td><td style="border: none;text-align:right">  &nbsp;&nbsp;&nbsp;';
                          RetTable += '  <span style="text-align:right;width:200px;"> ' + this.Amount + '<span></td>';

                          '</tr>'

                      });

                      '</table>';


                      return RetTable;
                  }


              },
              failure: function (errMsg) {
                  $('#errorMessage').text(errMsg);
              }
          });

        }
        function ExportReport() {
            var html = $("#Printarea").html();
            window.open('data:application/vnd.ms-excel,' + escape(html));
        }
        function PrintReport() {

            var panel = document.getElementById("Printarea");
            var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
            printWindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head>');
            printWindow.document.write(' <style> @page    {   size:  auto;      margin: 0mm;  }');
            printWindow.document.write('.table { font: normal 11px Arial, Helvetica, sans-serif;border-collapse: collapse;font-size: 12px;font-family: Calibri;}.table ');
            printWindow.document.write('td {padding-left: 3px;padding-right: 3px;}');
            printWindow.document.write('.btnNew {');
            printWindow.document.write('font: bold 11px Arial, Helvetica, sans-serif;');
            printWindow.document.write('color: #FFFFFF;');
            printWindow.document.write('text-align: center;');
            printWindow.document.write('width: 75px;');
            printWindow.document.write('height: 25px; cursor: pointer;');
            printWindow.document.write(' background: url(/images/btn1.png);');
            printWindow.document.write('}');
            printWindow.document.write('.anchertag {        text-decoration: none;color: black;}');
            printWindow.document.write('@media print { a[href] {  text-decoration: none;color: black;}    }');
            printWindow.document.write('</style>');
            printWindow.document.write('</head><body>');
            printWindow.document.write('<br/><br/>' + panel.innerHTML);
            printWindow.document.write('</body></html>');
            printWindow.document.close();

            // setTimeout(function () {
            printWindow.print();
            //   }, 1000);
            // setTimeout(function () {
            printWindow.close();
            //}, 500);
            return false;
        }
        function BindCompany() {

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindCompany",
                contentType: "application/json; charset=utf-8",
                data: {},
                dataType: "json",
                async: false,
                success: function (response) {
                    $('#DDLCompany').html('');
                    $.each(response.d, function () {
                        $('#DDLCompany').append($("<option></option>").attr("value", this.Id).text(this.CompanyName));
                    });


                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }
        function BindVendor() {

            var FromDate = $('#txtFromDate').val();
            var ToDate = $('#txtToDate').val();
            var Company = $('#DDLCompany').find('option:selected').val();


            $.ajax(
            {
                type: "GET",
                url: URL + "/BindParty",
                contentType: "application/json; charset=utf-8",
                data: { FromDate: JSON.stringify(FromDate), ToDate: JSON.stringify(ToDate), Company: JSON.stringify(Company) },
                dataType: "json",
                async: false,
                success: function (response) {
                    //$('#DDLParty').html('');
                    //$('#DDLParty').append($("<option selected='selected'></option>").attr("value", 0).text('-Select-'));
                    //$.each(response.d, function () {
                    //    $('#DDLParty').append($("<option></option>").attr("value", this.Id).text(this.Vendor));
                    //});

                    var sou = response.d;
                    $("#DV_Party").jqxComboBox({
                        dropDownWidth: 300,
                        selectedIndex: -1, displayMember: "Vendor"
                        , valueMember: "Id", source: sou, width: 200
                        , placeHolder: "Vendor", autoComplete: true, selectionMode: "dropDownList"

                    });


                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }
        function OpenReport(CurrRow) {

            var Datatype = $('#HDatatype' + CurrRow).val();
            var Vendor = $('#HVendor' + CurrRow).val();
            var CompCode = $('#HCompCode' + CurrRow).val();
            var Tax_Invoice_No = $('#HTax_Invoice_No' + CurrRow).val();
            var MatType = 'F';
            if (Datatype == 'Fabric')
                MatType = 'F';
            else if (Datatype == 'Accessory')
                MatType = 'A';
            else if (Datatype == 'Production')
                MatType = 'P';
            else if (Datatype == 'Sample')
                MatType = 'S';

            print(Tax_Invoice_No, CompCode, MatType);

        }
        function print(ChallanNo, Compcode, HMatType) {
            var page = "/Reports/TaxInvoicePrint.aspx?ChallanNo=" + ChallanNo + "&CompCode=" + Compcode + "&MatType=" + HMatType + "";

            window.open(page, "popUpWindow" + ChallanNo, "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");

            //var $dialog = $('<div></div>')
            //                .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="900px"></iframe>')
            //                .dialog({
            //                    autoOpen: true,
            //                    modal: true,                               
            //                    height: 600,
            //                    width: "95%",
            //                    title: ""
            //                }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

        }
        function OpenChallanReport(ChallanNo, CurrRow) {
            var Datatype = $('#HDatatype' + CurrRow).val();
            var Vendor = $('#HVendor' + CurrRow).val();
            var CompCode = $('#HCompCode' + CurrRow).val();
            var Tax_Invoice_No = $('#HTax_Invoice_No' + CurrRow).val();
            var MatType = 'F';
            if (Datatype == 'Fabric')
                MatType = 'F';
            else if (Datatype == 'Accessory')
                MatType = 'A';
            else if (Datatype == 'Production')
                MatType = 'P';
            else if (Datatype == 'Sample')
                MatType = 'S';
            if (MatType != 'S')
                printChallan(ChallanNo, CompCode, MatType);
        }

        function printChallan(ChallanNo, CompCode, MatType) {
            var page = "";

            if (MatType == "F")
                page = "/Reports/PrintReport.aspx?ChallanNo=" + ChallanNo + "&MatType=F&Compcode=" + CompCode + "&ReportName=Fabric&Option=0";
            else if (MatType == "A")
                page = "/Reports/PrintReport.aspx?ChallanNo=" + ChallanNo + "&MatType=A&Compcode=" + CompCode + "&ReportName=Accessory&Option=0";
            else if (MatType == "P")
                page = "/Reports/PrintReport.aspx?ChallanNo=" + ChallanNo + "&MatType=P&Compcode=" + CompCode + "&ReportName=Production&Option=0";
            else if (MatType == "S")
                page = "/Reports/PrintReport.aspx?ChallanNo=" + ChallanNo + "&MatType=S&Compcode=" + CompCode + "&ReportName=SAMPLE&Option=0";
            window.open(page, "popUpWindow" + ChallanNo, "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");


            //if (HMatType == "F")
            //    page = "/Reports/IssueChallan.aspx?ChallanNo=" + ChallanNo + "&MatType=F&Compcode=" + Compcode + "&Direct=1";
            //else if (HMatType == "A")
            //    page = "/Reports/IssueChallanAcc.aspx?ChallanNo=" + ChallanNo + "&MatType=F&Compcode=" + Compcode + "&Direct=1";

            //if (HMatType != 'P') {

            //    window.open(page, "popUpWindow" + ChallanNo, "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");

            //var $dialog = $('<div></div>')
            //                .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="900px"></iframe>')
            //                .dialog({
            //                    autoOpen: true,
            //                    modal: true,                                  
            //                    height: 600,
            //                    width: "95%",
            //                    title: ""
            //                }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

            //}

        }
        function OpenDownloadAll(CurrRow) {
            var Datatype = $('#HDatatype' + CurrRow).val();
            var Vendor = $('#HVendor' + CurrRow).val();
            var CompCode = $('#HCompCode' + CurrRow).val();
            var Tax_Invoice_No = $('#HTax_Invoice_No' + CurrRow).val();

            $.ajax(
                {
                    type: "GET",
                    url: URL + "/BindInvoiceDetail",
                    contentType: "application/json; charset=utf-8",
                    data: {
                        Datatype: JSON.stringify(Datatype), Vendor: JSON.stringify(Vendor), CompCode: JSON.stringify(CompCode)
                        , Tax_Invoice_No: JSON.stringify(Tax_Invoice_No)
                    },
                    dataType: "json",
                    async: false,
                    success: function (response) {
                        var MatType = 'F';
                        if (Datatype == 'Fabric')
                            MatType = 'F';
                        else if (Datatype == 'Accessory')
                            MatType = 'A';
                        else if (Datatype == 'Production')
                            MatType = 'P';

                        //var Taxpage = "/Reports/TaxInvoicePrint.aspx?ChallanNo=" + Tax_Invoice_No + "&CompCode=" + CompCode + "&MatType=" + MatType + "";
                        //window.open(Taxpage, "popUpWindow" + Tax_Invoice_No, "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");

                        var AllChallanNo = '';
                        $.each(response.d, function () {
                            AllChallanNo += this.ChallanNo + ',';

                        });

                        var lastChar = AllChallanNo.slice(-1);
                        if (lastChar == ',') {
                            AllChallanNo = AllChallanNo.slice(0, -1);
                        }

                        var page = "";
                        //if (MatType == "F")
                        //    page = "/Reports/IssueChallan.aspx?ChallanNo=" + AllChallanNo + "&MatType=F&Compcode=" + CompCode + "&Direct=1";
                        //else if (MatType == "A")
                        //    page = "/Reports/IssueChallanAcc.aspx?ChallanNo=" + AllChallanNo + "&MatType=A&Compcode=" + CompCode + "&Direct=1";

                        //if (MatType != 'P') {
                        //    window.open(page, "popUpWindow" + AllChallanNo, "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");
                        //}

                        if (MatType == "F")
                            page = "/Reports/PrintReport.aspx?ChallanNo=" + AllChallanNo + "&MatType=F&Compcode=" + CompCode + "&ReportName=Fabric&Option=0";
                        else if (MatType == "A")
                            page = "/Reports/PrintReport.aspx?ChallanNo=" + AllChallanNo + "&MatType=A&Compcode=" + CompCode + "&ReportName=Accessory&Option=0";
                        else if (MatType == "P")
                            page = "/Reports/PrintReport.aspx?ChallanNo=" + AllChallanNo + "&MatType=P&Compcode=" + CompCode + "&ReportName=Production&Option=0";

                        window.open(page, "popUpWindow" + AllChallanNo, "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");

                    },
                    failure: function (errMsg) {
                        $('#errorMessage').text(errMsg);
                    }
                });
        }

    </script>

    <style type="text/css">
        td.details-control {
            background: url('/images/details_open.png') no-repeat center center;
            cursor: pointer;
        }

        tr.shown td.details-control {
            background: url('/images/details_close.png') no-repeat center center;
        }

        .HeadTd {
            font-family: Calibri;
            font-weight: bold;
            font-size: 12px;
        }

        .TxtDate {
            width: 69px;
            font-family: Calibri;
            font-size: 12px;
            border: 1px solid #e0d4d4;
            height: 23px;
        }

        #wait {
            text-align: center;
            display: none;
            width: 200px;
            height: 89px;
            border: 0px solid black;
            position: absolute;
            top: 50%;
            left: 50%;
            padding: 2px;
        }

        /*a {
            text-decoration: none;
            color: black;
        }*/

        .DropDown {
            font-family: Calibri;
            border: 1px solid gray;
            height: 25px;
            width: 150px;
            font-size: 12px;
        }

        td.details-control {
            background: url('/images/details_open.png') no-repeat center center;
            cursor: pointer;
            padding-left: 27px !important;
        }

        .DownLoadAll {
            background: url('/images/download.png') no-repeat center center;
            cursor: pointer;
            padding-left: 27px !important;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <table>

        <tr>
            <td style="width: 160px;">
                <select id="DDLCompany" class="DropDown">
                    <option value="0">-Select-</option>
                </select>
            </td>
            <td style="font-family: Calibri; font-size: 12px; width: 200px"><b>From</b>
                <input type="text" id="txtFromDate" class="TxtDate" /><b>To </b>
                <input type="text" id="txtToDate" class="TxtDate" />

            </td>

            <td style="width: 20px;"><b>Vendor</b>
                <%--<select id="DDLParty" class="DropDown">
                    <option value="0">-Select-</option>
                </select>--%>
                
            </td>

            <td>
                <div id="DV_Party">
                </div>
            </td>

            <td></td>

            <td></td>

            <td></td>

            <td></td>
            <td class="HeadTd">
                <input type="button" id="BtnExecute" value="Execute" class="btnNew" />

            </td>

        </tr>
        <tr>
            <td colspan="8">
                <hr style="display: block; height: 1px; border: 0; border-top: 1px solid #ccc; margin: 0em 0; padding: 0; width: 115%" />

            </td>
            <td align="right">
                <img src="../../../images/excel_icon.jpg" onclick="javascript:ExportReport();" alt="Export" style="width: 20px; height: 20px;" title="Export to Excel.." />
                <img src="../../../images/printerImage.jpg" onclick="javascript:PrintReport();" alt="Print" style="width: 20px; height: 20px;" title="Print Report.." />

            </td>
        </tr>
        <tr>
            <td colspan="9">
                <div id="MainDiv" style="width: 1200px;">
                </div>

                <div id="Printarea" style="display: none">
                </div>

            </td>
        </tr>

    </table>

    <div id="wait" style="display: none">
        <div>
            <br />
            <br />

            <img src='/images/updateProgress.gif' alt="Wait" />
            <br />
            Please Wait While Loading Data ...
        </div>
    </div>
</asp:Content>

