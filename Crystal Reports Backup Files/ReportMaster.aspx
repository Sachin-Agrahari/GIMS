<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Reports_ReportMaster" Codebehind="ReportMaster.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/Merge.js"></script>

    <link href="/css/jquery.dataTables.min.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery.dataTables.min.js" type="text/javascript"></script>

    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js"></script>

    <script>
        var URL = "ReportMaster.aspx";

        $(document).ready(function () {

            $('#txtFromDt').datepicker({
                dateFormat: 'dd-M-yy',
                maxDate: 0,
                changeMonth: true,
                changeYear: true,
                onSelect: function (dateText) {
                    // BindCINO();
                }
            }).datepicker("setDate", "-20");

            $('#txtToDt').datepicker({
                dateFormat: 'dd-M-yy',
                maxDate: 0,
                changeMonth: true,
                changeYear: true,
                onSelect: function (dateText) {
                    // BindCINO();
                }
            }).datepicker("setDate", "0");


            var DataReportType = [
               { DataID: "1", DataValue: "Buyer Order Report" },
               { DataID: "2", DataValue: "Production Data" },
               { DataID: "3", DataValue: "Shipment Data" }
            ];

            $("#DvReportType").igCombo({
                dataSource: DataReportType,
                width: 142,
                height: 28,
                dropDownWidth: 250,
                dropDownHeight: 300,
                textKey: "DataValue",
                valueKey: "DataID",
                filteringType: "local",
                filteringCondition: "contains",
                placeHolder: "Please select a Item",
                dropDownOrientation: "bottom"
            });


            var DataDateType = [
             { DataID: "1", DataValue: "Order Date" },
             { DataID: "2", DataValue: "Ex-Factory Date" },
             { DataID: "3", DataValue: "Ex-Country Date" },
             { DataID: "4", DataValue: "Shipment Date" }
            ];

            $("#DvDateType").igCombo({
                dataSource: DataDateType,
                width: 142,
                height: 28,
                dropDownWidth: 250,
                dropDownHeight: 300,
                textKey: "DataValue",
                valueKey: "DataID",
                filteringType: "local",
                filteringCondition: "contains",
                placeHolder: "Please select a Item",
                dropDownOrientation: "bottom"
            });

            var DataDateType = [
                { DataID: "1", DataValue: "Order Date" },
                { DataID: "2", DataValue: "Ex-Factory Date" },
                { DataID: "3", DataValue: "Ex-Country Date" },
                { DataID: "4", DataValue: "Shipment Date" }
            ];

            $("#DvDateType").igCombo({
                dataSource: DataDateType,
                width: 142,
                height: 28,
                dropDownWidth: 250,
                dropDownHeight: 300,
                textKey: "DataValue",
                valueKey: "DataID",
                filteringType: "local",
                filteringCondition: "contains",
                placeHolder: "Please select a Item",
                dropDownOrientation: "bottom"
            });

            BindPremises();

        });



        function BindPremises() {
            var Compcode = $("#HCompcode").val();

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindPremises",
                contentType: "application/json; charset=utf-8",
                data: {},
                dataType: "json",
                success: function (response) {
                    // var DataSource = response.d;
                    // $("#DvPremises").jqxComboBox({ selectedIndex: -1, source: DataSource, displayMember: "DataValue", valueMember: "DataId", dropDownHeight: 230, dropDownWidth: 230, width: 150, placeHolder: 'Premises..' });

                    var sou = response.d;

                    BindCtrl("dvPremises", sou, 1, 'Premises');

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }

        function BindCtrl(Ctrl, sou, MultiPremises, placeHolder) {

            $("#" + Ctrl).igCombo({
                dataSource: sou,
                width: 150,
                height: 28,
                dropDownWidth: 250,
                dropDownHeight: 300,
                textKey: "DataValue",
                valueKey: "DataID",
                filteringType: "local",
                filteringCondition: "contains",
                //highlightMatchesMode: "contains",
                locale: {
                    placeHolder: placeHolder
                },
                dropDownOrientation: "bottom",
                headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;display:" + (MultiPremises == 1 ? 'block' : 'none') + " '><input type='checkbox' id='ChkDDlProdCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                multiSelection: {
                    enabled: (MultiPremises == 1 ? true : false),
                    showCheckboxes: (MultiPremises == 1 ? true : false),
                },

            });

        }

        function BindDivision(Buyers) {
            //var Buyers = GetMultipleValue('DvBuyer');

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindDivision",
                contentType: "application/json; charset=utf-8",
                data: { Buyers: JSON.stringify(Buyers) },
                dataType: "json",
                success: function (response) {
                    //var DataSource = response.d;
                    //$("#DvDivision").jqxComboBox({ source: DataSource, displayMember: "DataValue", valueMember: "DataId", dropDownHeight: 230, dropDownWidth: 230, width: 150, placeHolder: 'Division..' });


                    var sou = response.d;

                    BindCtrl("DvDivision", sou, 0, 'Division');

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }

        function BindSeason() {

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindSeason",
                contentType: "application/json; charset=utf-8",
                data: {},
                dataType: "json",
                success: function (response) {
                    //  var DataSource = response.d;
                    //   $("#DvSeason").jqxComboBox({ source: DataSource, displayMember: "DataValue", valueMember: "DataId", dropDownHeight: 230, dropDownWidth: 230, width: 150, placeHolder: 'Season..' });

                    var sou = response.d;

                    BindCtrl("DvSeason", sou, 1, 'Season');


                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }
        function BindSampleMerchant() {
            BindUserApi("DvSMerchandiser", 1, { dropDownWidth: 250, dropDownHeight: 200, width: 150, height: 25, placeHolder: 'Sample Mer ...', searchMode: 'containsignorecase', autoComplete: true });
        }
        function BindProdMerchant() {
            BindUserApi("DvProdMerchandiser", 2, { dropDownWidth: 250, dropDownHeight: 200, width: 150, height: 25, placeHolder: 'Prod. Mer ...', searchMode: 'containsignorecase', autoComplete: true });
        }

    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <table>
        <tr>
            <td>
                <h2>Report Data
                </h2>
            </td>
            <td></td>
            <td></td>
            <td></td>
            <td></td>
        </tr>
        <tr>
            <td>
                
                <label>
                    Report
                </label>
            </td>
            <td>
                <div id="DvReportType"></div>
            </td>
            <td>
                <div id="DvDateType"></div>
            </td>
            <td>
                <input id="txtFromDt" type="text" />
            </td>
            <td>
                <input id="txtToDt" type="text" />
            </td>
        </tr>
        <tr>
            <td>
                <div id="dvPremises"></div>
            </td>
            <td>
                <div id="dvBuyer"></div>
            </td>
            <td>
                <div id="dvStyle"></div>
            </td>
            <td>
                <div id="dvKeyNo"></div>
            </td>
            <td>
                <div id="dvProdPremises"></div>
            </td>
        </tr>
        <tr>
            <td>
                <div id="dvSegment"></div>
            </td>
            <td>
                <div id="dvSeason"></div>
            </td>
            <td>
                <div id="dvSampleMerchant"></div>
            </td>
            <td>
                <div id="dvProdMerchant"></div>
            </td>
            <td></td>
        </tr>
    </table>
</asp:Content>

