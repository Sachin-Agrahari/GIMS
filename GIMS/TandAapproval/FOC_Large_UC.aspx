<%@ Page Language="C#" AutoEventWireup="true" Inherits="TandAapproval_FOC_Large_UC" Codebehind="FOC_Large_UC.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <style type="text/css">
        .ui-jqgrid tr.jqgrow {
            outline-style: none;
            height: 50px !important;
        }

        .ui-jqgrid .ui-jqgrid-htable th div {
            overflow: hidden;
            position: relative;
            height: 30px !important;
            text-align: left;
        }

        .ui-widget-content {
            border: 1px solid black !important;
        }

            .ui-state-default, .ui-widget-content .ui-state-default, .ui-widget-header .ui-state-default {
                border: 1px solid black;
                color: black;
            }

        #jqgh_tblDebit_Qty, #jqgh_tblDebit_Dbt_Note_Amt {
            text-align: right;
        }
    </style>
    <script type="text/javascript">
        var MainJsonData;
        var URL = "FOC_Large_UC.aspx";
        var digitsOnly = /[1234567890]/g;
        var integerOnly = /[0-9\.]/g;
        var alphaOnly = /[A-Za-z]/g;
        var usernameOnly = /[0-9A-Za-z\._-]/g;
        var NumberWithMinus = /[0-9\._-]/g;
        $(document).ready(function () {
            var Style = 0, Key_Number = "", MaterialID = 0, Print = 0, ColorID = 0, Quality = 0, MaterialType = "F", Size = 0, AccType = 0, Filter = "",
                Process = "", Import = 2, Units = "", EntryType = "", CompCode = "", Buyer = 0;

            Style = getUrlParameter('Style');
            Key_Number = getUrlParameter('Key_Number');
            MaterialID = getUrlParameter('MaterialID');
            Print = getUrlParameter('Print');
            ColorID = getUrlParameter('ColorID');
            Quality = getUrlParameter('Quality');
            MaterialType = getUrlParameter('MaterialType');
            Size = getUrlParameter('Size');
            AccType = getUrlParameter('AccType');
            Filter = getUrlParameter('Filter');
            Process = getUrlParameter('Process');
            Import = getUrlParameter('Import');
            Units = getUrlParameter('Units');
            EntryType = getUrlParameter('EntryType');

            $('#HStyle').val(Style);
            $('#HKey_Number').val(Key_Number);
            $('#HMaterialID').val(MaterialID);
            $('#HPrint').val(Print);
            $('#HColorID').val(ColorID);
            $('#HQuality').val(Quality);
            $('#HMaterialType').val(MaterialType);
            $('#HSize').val(Size);
            $('#HAccType').val(AccType);
            $('#HFilter').val(Filter);
            $('#HProcess').val(Process);
            $('#HImport').val(Import);
            $('#HUnits').val(Units);
            $('#HEntryType').val(EntryType);
            $('#HCompCode').val(CompCode);
            $('#HBuyer').val(Buyer);
            $(window).resize(function () {
                BindGgridBYJSON(MainJsonData);
            });

            GetGridData();
        });
        function GetGridData() {

            var Style = $('#HStyle').val();
            var Key_Number = $('#HKey_Number').val();
            var MaterialID = $('#HMaterialID').val();
            var Print = $('#HPrint').val();
            var ColorID = $('#HColorID').val();
            var Quality = $('#HQuality').val();
            var MaterialType = $('#HMaterialType').val();
            var Size = $('#HSize').val();
            var AccType = $('#HAccType').val();
            var Filter = $('#HFilter').val();
            var Process = $('#HProcess').val();
            var Import = $('#HImport').val();
            var Units = $('#HUnits').val();
            var EntryType = $('#HEntryType').val();
            var CompCode = $('#HCompCode').val();
            var Buyer = $('#HBuyer').val();

            var JsonData = {
                MaterialType: MaterialType, EntryType: EntryType, CompCode: CompCode, Style: Style,
                Key_Number: Key_Number, MaterialID: MaterialID, Print: Print, Quality: Quality, AccType: AccType,
                ColorID: ColorID, Process: Process, Buyer: Buyer
            };

            $.ajax({
                type: "POST",
                url: URL + "/BindGrid",
                data: JSON.stringify(JsonData),
                contentType: "application/json;",
                dataType: "json",
                success: function (response) {
                    var GRdData = response.d;
                    MainJsonData = GRdData;
                    var Company = GRdData[0]["Company"];
                    var Address = GRdData[0]["Address"];
                    var ReportType = GRdData[0]["Header"];


                    $('#LblCompany').text(Company);
                    $('#LblAddress').text(Address);
                    $('#LblReportType').text(ReportType);


                    //  CreateTable(GRdData);
                    BindGgridBYJSON(GRdData);
                }
            });
        }
        function BindGgridBYJSON(GRdData) {
            var WinWidth = $(window).width() - 50;

            $('#tblDebit').jqGrid('GridUnload')
            $("#tblDebit").jqGrid({
                data: GRdData,
                datatype: "local",

                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                loadonce: true,
                ajaxGridOptions: { contentType: "application/json" },
                postData: {},
                colNames: ['Challan No', 'Challan Date', 'Qty', 'Dbt_Note_No', 'Dbt_Note_Dt', 'Dbt_Note_Amt', '', '', ''
                ],
                colModel: [
                        { name: 'Challanno', index: 'Challanno', align: 'Left', width: 120, search: false },
                        { name: 'ChallanDt', index: 'ChallanDt', align: 'Left', width: 120, search: false },
                        { name: 'Qty', index: 'Qty', align: 'right', width: 50, search: false },
                        { name: 'Dbt_Note_No', index: 'Dbt_Note_No', align: 'Left', width: 120, search: false },
                        { name: 'Dbt_Note_Dt', index: 'Dbt_Note_Dt', align: 'Left', width: 120, search: false },
                        { name: 'Dbt_Note_Amt', index: 'Dbt_Note_Amt', align: 'right', width: 120, search: false },
                        { name: 'Company', index: 'Company', align: 'right', width: 0, hidden: true },
                        { name: 'Address', index: 'Address', align: 'right', width: 0, hidden: true },
                        { name: 'Header', index: 'Header', align: 'right', width: 0, hidden: true },

                ],
                height: 'auto',
                width: WinWidth,
                rowNum: 1000,
                rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
                sortorder: 'desc',
                emptyrecords: 'Record Not Found',
                shrinkToFit: true,
                viewrecords: true,
                gridview: true,
                footerrow: true,
                cmTemplate: { sortable: false },
                onSelectRow: function (ids) {

                },
                gridComplete: function () {

                    var $grid = $('#tblDebit');

                    var QtySum = $grid.jqGrid('getCol', 'Qty', false, 'sum');
                    var Dbt_Note_AmtSum = $grid.jqGrid('getCol', 'Dbt_Note_Amt', false, 'sum');


                    $grid.jqGrid('footerData', 'set', {
                        ChallanDt: '<span style="padding-left: 130px;">Total:</span>', Qty: QtySum, Dbt_Note_Amt: Dbt_Note_AmtSum,
                    });
                },
                jsonReader: {
                    page: function (obj) { return 1; },
                    total: function (obj) { return 1; },
                    records: function (obj) { return obj.d.length; },
                    root: function (obj) { return obj.d; },
                    repeatitems: false,
                },
                afterEditCell: function (id, name, val, IRow, ICol) {
                    saverow = IRow;
                    savecol = ICol;

                }
            });


        }
        function getUrlParameter(name) {
            name = name.replace(/[\[]/, '\\[').replace(/[\]]/, '\\]');
            var regex = new RegExp('[\\?&]' + name + '=([^&#]*)');
            var results = regex.exec(location.search);
            return results === null ? '' : decodeURIComponent(results[1].replace(/\+/g, ' '));
        };
    </script>

</head>
<body>
    <form id="form1" runat="server">
        <input type="hidden" id="HStyle" value="0" />
        <input type="hidden" id="HKey_Number" value="0" />
        <input type="hidden" id="HMaterialID" value="0" />
        <input type="hidden" id="HPrint" value="0" />
        <input type="hidden" id="HColorID" value="0" />
        <input type="hidden" id="HQuality" value="0" />
        <input type="hidden" id="HMaterialType" value="0" />
        <input type="hidden" id="HSize" value="0" />
        <input type="hidden" id="HAccType" value="0" />
        <input type="hidden" id="HFilter" value="0" />
        <input type="hidden" id="HProcess" value="0" />
        <input type="hidden" id="HImport" value="0" />
        <input type="hidden" id="HUnits" value="0" />
        <input type="hidden" id="HEntryType" value="0" />
        <input type="hidden" id="HCompCode" value="0" />
        <input type="hidden" id="HBuyer" value="0" />
        <div>
            <table>
                <tr>

                    <td colspan="3" style="text-align: center; font-weight: bold; font-size: 17px; font-family: Calibri">
                        <label id="LblCompany"></label>
                    </td>

                </tr>
                <tr>
                    <td colspan="3" style="text-align: center; font-weight: bold; font-size: 13px; font-family: Calibri">
                        <label id="LblAddress"></label>
                    </td>

                </tr>
                <tr>
                    <td colspan="3" style="text-align: center; font-weight: bold; font-size: 15px; font-family: Calibri">
                        <label id="LblReportType"></label>
                    </td>

                </tr>
                <tr>
                    <td colspan="3">
                        <table id="tblDebit"></table>
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
