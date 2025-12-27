<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="GIMS.Production.Report.IE_Manpower_Costing.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>

    <script src="../JS/CommnUserControl/jspdf.debug.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/igCombo/modernizr-2.8.3.js" type="text/javascript"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.core.js" type="text/javascript"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.lob.js" type="text/javascript"></script>

    <link href="/css/jquery.dataTables.min.css" rel="stylesheet" />

    <script src="/JS/CommnUserControl/jquery.dataTables.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.dataTables.rowGrouping.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/CommonClass.css" rel="stylesheet" />

    <style type="text/css">
        #Tblmain_filter {
            margin-top: -40px;
        }

        table.dataTable tbody td {
            word-break: break-word;
        }

        .G_FixedTableCol {
            position: sticky;
            left: 0.05%;
            background-color: white;
            backface-visibility: hidden;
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

        .ui-igcombo-list {
            max-height: 300px !important;
        }

        .Heading {
            font-family: Calibri;
            font-size: 12px;
            font-weight: bold;
            padding-left: 5px;
        }

        .txtDate {
            font-family: Calibri;
            font-size: 14px;
            border: 1px solid #dfeffc;
            width: 136px;
            height: 23px;
            text-align: center;
            border-radius: 2px;
        }

        #lblPageHead {
            font-family: Calibri;
            padding-left: 10px;
            color: #071b22;
            font-size: 17px;
            font-weight: bold;
        }

        table.dataTable tfoot th, table.dataTable tfoot td {
            padding: 5px 5px 5px 5px;
            border-top: 1px solid #111;
        }
    </style>

    <style type="text/css">
        #myImg {
            border-radius: 5px;
            cursor: pointer;
            transition: 0.3s;
        }

            #myImg:hover {
                opacity: 0.7;
            }

        /* The Modal (background) */
        .modal {
            display: none; /* Hidden by default */
            position: fixed; /* Stay in place */
            z-index: 1; /* Sit on top */
            padding-top: 100px; /* Location of the box */
            left: 0;
            top: 0;
            width: 100%; /* Full width */
            height: 100%; /* Full height */
            overflow: auto; /* Enable scroll if needed */
            background-color: rgb(0,0,0); /* Fallback color */
            background-color: rgba(0,0,0,0.9); /* Black w/ opacity */
        }

        /* Modal Content (image) */
        .modal-content {
            margin: auto;
            display: block;
            width: 80%;
            max-width: 700px;
        }

        /* Caption of Modal Image */
        #caption {
            margin: auto;
            display: block;
            width: 80%;
            max-width: 700px;
            text-align: center;
            color: #ccc;
            padding: 10px 0;
            height: 150px;
        }

        /* Add Animation */
        .modal-content, #caption {
            -webkit-animation-name: zoom;
            -webkit-animation-duration: 0.6s;
            animation-name: zoom;
            animation-duration: 0.6s;
        }

        @-webkit-keyframes zoom {
            from {
                -webkit-transform: scale(0)
            }

            to {
                -webkit-transform: scale(1)
            }
        }

        @keyframes zoom {
            from {
                transform: scale(0)
            }

            to {
                transform: scale(1)
            }
        }

        /* The Close Button */
        .close {
            position: absolute;
            top: 15px;
            right: 35px;
            color: #f1f1f1;
            font-size: 40px;
            font-weight: bold;
            transition: 0.3s;
        }

            .close:hover,
            .close:focus {
                color: #bbb;
                text-decoration: none;
                cursor: pointer;
            }

        /* 100% Image Width on Smaller Screens */
        @media only screen and (max-width: 700px) {
            .modal-content {
                width: 100%;
            }
        }
    </style>

    <script type="text/javascript">
        var URL = "Default.aspx";
        $(document).ready(function () {
            $('#txtdate').datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "-1");

            $('#txtTodate').datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "-1");

            var Data = [
                //  { DataID: "All", DataValue: "All" },
                { DataID: "Cutting", DataValue: "Cutting" },
                { DataID: "Sewing", DataValue: "Sewing" },
                { DataID: "Embroidery", DataValue: "Embroidery" },
                { DataID: "Finishing", DataValue: "Finishing" },
                { DataID: "Washing", DataValue: "Washing" },
                { DataID: "Packing", DataValue: "Packing" },
            ];

            $("#ddl_Department").igCombo({
                dataSource: Data,
                textKey: "DataValue",
                valueKey: "DataID",
                headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;display:block'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"ddl_Department\");' /> Select All</label></div>",
                multiSelection: {
                    enabled: true,
                    showCheckboxes: true
                }
            });
            $("#ddl_ReportType").igCombo();

            $("#BtnShow").click(function () {
                BindData();
            });

            $("#BtnExport").click(function () {
                  var panel = $("#dv_Report").html().toString().replace('cellpadding="0"', 'cellpadding="2"');
                window.open('data:application/vnd.ms-excel,' + encodeURIComponent(panel));
            });

            $("#BtnPrint").click(function () {
                var panel = document.getElementById("dv_Report");
                var body = panel.innerHTML;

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
                printWindow.document.write('</style><title>Production Report</title>');
                printWindow.document.write('</head><body>');
                printWindow.document.write('<br/><br/>' + body);
                printWindow.document.write('</body></html>');
                printWindow.document.close();

                printWindow.print();
                setTimeout(function () {
                    printWindow.close();
                }, 500);
            });
            BindPremises(1);
        });

        function BindPremises(MultiPremises) {

            $.ajax(
                {
                    type: "GET",
                    url: URL + "/BindPremises",
                    contentType: "application/json; charset=utf-8",
                    data: {
                    },
                    dataType: "json",
                    async: false,
                    success: function (response) {
                        var sou = response.d;
                        var Ctrl = 'DDLPremises';

                        $("#" + Ctrl).igCombo({
                            dataSource: sou,
                            width: 142,
                            height: 28,
                            dropDownWidth: 250,
                            dropDownHeight: 300,
                            textKey: "DataValue",
                            valueKey: "DataID",
                            filteringType: "local",
                            filteringCondition: "contains",
                            highlightMatchesMode: "contains",
                            placeHolder: "Please select a Item",
                            dropDownOrientation: "bottom",
                            headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;display:" + (MultiPremises == 1 ? 'block' : 'none') + " '><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                            footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                            multiSelection: {
                                enabled: (MultiPremises == 1 ? true : false),
                                showCheckboxes: (MultiPremises == 1 ? true : false),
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
                    checkedItems += Dropdown == "DDLFabric" ? items[index].data.DataId : items[index].data.DataID + ",";
                    checkedText += items[index].data.DataValue.trim() + ",";
                });
                $("#" + Dropdown).attr('title', checkedText);
            }
            return checkedItems;
        }

        function BindData() {
            var Premises = GetSelectedItemfromDropDown("DDLPremises");
            var fromdate = $("#txtdate").val();
            var Todate = $("#txtTodate").val();
            var Department = GetSelectedItemfromDropDown("ddl_Department");
            var ReportType = $("#ddl_ReportType").igCombo("value");
            //FromDate, string ToDate, string Premises, string Department, string ReportType
            $.ajax({
                type: "GET",
                url: URL + "/BindReport",
                contentType: "application/json; charset=utf-8",
                data: {
                    FromDate: JSON.stringify(fromdate), ToDate: JSON.stringify(Todate), Premises: JSON.stringify(Premises)
                    , Department: JSON.stringify(Department), ReportType: JSON.stringify(ReportType)
                },
                dataType: "json",
                async: false,
                success: function (response) {
                    var sou = response.d;

                    $('#dv_Report').html('');
                    $('#dv_Report').append(response.d);


                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <table style="width: 1400px;">
        <tr id="TRDateFillter">
            <td class="Heading tr1" style="width: 60px;">Premises</td>
            <td style="width: 150px;" class="tr1">
                <select id="DDLPremises"></select>
            </td>
            <td class="Heading tr1" style="width: 40px;">Date</td>
            <td class="tr1">
                <input type="text" id="txtdate" style="width: 80px;" class="txtDate" />
            </td>
            <td id="Td1" class="Heading tr1">To Date</td>
            <td id="Td2">
                <input type="text" id="txtTodate" style="text-align: left; width: 80px;" class="txtDate" />
            </td>
            <td>
                <select id="ddl_Department">
                    <%--  <option value="All">All</option>
                    <option value="Cutting">Cutting</option>
                    <option value="Sewing">Sewing</option>
                    <option value="Embroidery">Embroidery</option>
                    <option value="Finishing">Finishing</option>
                    <option value="Washing">Washing</option>
                    <option value="Packing">Packing</option>--%>
                </select>
            </td>
            <td>
                <select id="ddl_ReportType">
                    <option value="1">Detail</option>
                    <option value="2">Summary</option>
                </select>
            </td>
            <td id="Td4" colspan="4" style="width: 325px;">
                <input type="button" id="BtnExport" class="btnNew" value="Export" style="float: right;" />
                <input type="button" id="BtnPrint" class="btnNew" value="Print" style="float: right;" onclick="PrintReport()" />
                <input type="button" id="BtnShow" class="btnNew" value="Show" style="float: right;" />
            </td>
        </tr>
        <tr>
            <td colspan="9">
                <div id="dv_Report">
                </div>
            </td>
        </tr>

    </table>

</asp:Content>
