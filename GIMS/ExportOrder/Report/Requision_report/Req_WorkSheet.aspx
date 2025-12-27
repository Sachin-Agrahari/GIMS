<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Report_Requision_report_Req_WorkSheet" Codebehind="Req_WorkSheet.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="../../../JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="../../../JS/CommnUserControl/igCombo/infragistics.lob.js"></script>
    <script src="../../../JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <link href="../../../JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="../../../JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />

    <script type="text/javascript">
        var URL = "Req_WorkSheet.aspx";

        $(document).ready(function () {
            $("#TxtglobalSearch").show();

            var WinHeight = $(window).height();
            var RepHeight = '550px';
            if (WinHeight > 767) {
                RepHeight = '700px';
            }

            $('#FRMReport').css('height', RepHeight);
            $("#DvStyle").igCombo({
                dataSource: null,
                textKey: "DataValue",
                valueKey: "DataID",
                width: 250,
                height: 28,
                locale: { placeHolder: "Style" }
            });

            $("#DvKeyNo").igCombo({
                dataSource: null,
                textKey: "DataValue",
                valueKey: "DataID",
                width: 250,
                height: 28,
                allowCustomValue: true,
                locale: { placeHolder: "Key Number" }
            });

            BindBuyer();
            $(document).delegate("#DvBuyer", "igcomboselectionchanged", function (evt, ui) {
                var Buyer = "0";
                Buyer = GetSelectedValue("DvBuyer");
                BindStyle(Buyer);
            });
            $(document).delegate("#DvStyle", "igcomboselectionchanged", function (evt, ui) {

                var Style = GetSelectedValue("DvStyle");
                BindMultiKeyNoApi('DvKeyNo', Style, 0, 0, { dropDownWidth: 350, checkboxes: false, OrderType: 1, width: 250, height: 28, dropDownHeight: 200, placeHolder: "Key Number" });
            });

            $('#BtnShow').click(function () {
                var Key_Number = $('#DvKeyNo').igCombo('text');
                BindReport(Key_Number);
            });


        });
        function BindBuyer() {
            BindMultiPartyApi("DvBuyer", 1, { dropDownWidth: 350, dropDownHeight: 200, width: 250, height: 25, placeHolder: 'Buyer ...', searchMode: 'contains', autoComplete: true });
        }
        function BindStyle(BuyerId) {

            BindApiMultiStyle("DvStyle", 'DvStyle', BuyerId, 0, 0, {
                dropDownWidth: 350, autoComplete: false, width: 250, height: 25,
                placeHolder: 'Style ...', searchMode: 'containsignorecase'
            });

        }
        function GetSelectedValue(Dropdown) {

            var items = $("#" + Dropdown).igCombo('selectedItems');

            var checkedItems = "";
            var checkedText = "";
            if (items != null) {
                $.each(items, function (index) {
                    checkedItems += items[index].data.DataID + ",";
                    checkedText += items[index].data.DataValue.trim() + ",";
                });

                $("#" + Dropdown).attr('title', checkedText);
            }
            return checkedItems.replace(/,\s*$/, "");;

        }
        function BindReport(Key_Number) {
            var URL = "../../../Reports/ReportGetData.aspx?ReportName=REQWORKSHEET&Key_Number=" + Key_Number + "";

            $('#FRMReport').attr('src', URL);

            //$.ajax({
            //    type: 'POST',
            //    url: URL + "/BindReport",
            //    data: "{}",
            //    contentType: 'application/json; charset=utf-8',
            //    dataType: 'json',
            //    success: function (response) {

            //    }
            //});
        }
        function GlobalMasterSearchByStyle(StyleIds, Key_NUmbers) {

            var idDetails = jQuery("#JqGridStyleWise_Master").getDataIDs();

            var Arrindex = 0;

            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow = idDetails[j];
                var ch = $('#checkboxFormatterStyleMaster-' + CurrRow).prop('checked');
                if (ch == true) {

                    var style = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'StyleID');
                    var Key_NUmber = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'Key_NUmber');
                   // $('#DvKeyNo').igCombo('text', Key_NUmber);
                    BindReport(Key_NUmber);
                    break;
                }
            }
        }
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <table style="width: 80%; margin-top: 10px;">
        <tr>
            <td colspan="7">
                <label id="LblmainHeader" style="font-size: 20px; font-family: Calibri; font-weight: bold; text-align: left;">Requisition WorkSheet</label>
            </td>
        </tr>

        <tr>
            <td style="font-family: Calibri; font-weight: bold; font-size: 12px;">Buyer</td>
            <td>
                <div id="DvBuyer"></div>
            </td>

            <td style="font-family: Calibri; font-weight: bold; font-size: 12px;">Style</td>
            <td>
                <div id="DvStyle"></div>
            </td>
            <td style="font-family: Calibri; font-weight: bold; font-size: 12px;">Key Number</td>
            <td>
                <div id="DvKeyNo"></div>
            </td>
            <td>
                <input type="button" id="BtnShow" value="Execute" class="btnNew" />
            </td>
        </tr>
        <tr>
            <td colspan="7" align="center">
                <iframe id="FRMReport" style="width: 100%; height: 550px;"></iframe>
            </td>
        </tr>


    </table>


</asp:Content>

