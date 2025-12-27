<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Entry_Thread_Calculation_ThreadCal_Copy" Codebehind="ThreadCal_Copy.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>

    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js"></script>

    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js" type="text/javascript"></script>

    <script>
        var URL = "ThreadCal_Copy.aspx";
        $(document).ready(function () {
            //var Check = CheckSession();
            //var number = Check.replace(/[^0-9]/g, '')
            //if (number == 0)
            //    return;
            var SR_SampleStage = [
          { DataID: "INITIAL SAMPLE", DataValue: "INITIAL SAMPLE" },
          { DataID: "1st Fit", DataValue: "1st Fit" },
          { DataID: "2nd Fit", DataValue: "2nd Fit" },
          { DataID: "P.P. Sample", DataValue: "P.P. Sample" },
          { DataID: "Geen Tag", DataValue: "Geen Tag" },
            ];
            //  BindMultiPartyApi("DDLCopyBuyer", 0, { width: 150, height: 28, dropDownHeight: 500, placeHolder: "Select Buyer" });

            var ThreadType = [
                     { DataID: "STITCHING ", DataValue: "STITCHING" },
                     { DataID: "EMBROIDERY", DataValue: "EMBROIDERY" },
            ];
            $("#DDLCopyThreadType").igCombo({ dataSource: ThreadType, textKey: "DataValue", valueKey: "DataID", width: 150, height: 28, dropDownWidth: 200, locale: { placeHolder: "Select Thread Type" } });

            $("#DivCopyStyle").igCombo({ width: 150, height: 28, locale: { placeHolder: "Select Style" } });
            $("#DDLCopyKeyNo").igCombo({ width: 150, height: 28, locale: { placeHolder: "Select KeyNumber" } });
            $("#DDLCopySampleStage").igCombo({ dataSource: SR_SampleStage, textKey: "DataValue", valueKey: "DataID", width: 150, height: 28, dropDownWidth: 200, locale: { placeHolder: "Select Sample Stage" } });
            $("#DDLCopySize").igCombo({ width: 150, height: 28, locale: { placeHolder: "Select Size" } });

            $(document).delegate("#DDLCopyBuyer", "igcomboselectionchanged", function (evt, ui) {
                var Buyer = "0";
                Buyer = GetSelectedValue("DDLCopyBuyer");
                BindApiMultiStyle("DivCopyStyle", '', Buyer, 0, 0, { StyleType: 0, width: 150, height: 28, dropDownHeight: 500, placeHolder: "Select Style", checkboxes: false });
            });

            $(document).delegate("#DivCopyStyle", "igcomboselectionchanged", function (evt, ui) {
                var Style = GetSelectedValue("DivCopyStyle");
                BindFromStyleKey(0, Style, 2, "DDLCopyKeyNo")
                // BindMultiKeyNoApi('DDLCopyKeyNo', Style, 0, 0, { OrderType: 1, width: 150, height: 28, dropDownHeight: 500, placeHolder: "Select KeyNumber", checkboxes: false });
            });

            $(document).delegate("#DDLCopyKeyNo", "igcomboselectionchanged", function (evt, ui) {
                var KeyNo = GetSelectedValue("DDLCopyKeyNo");
                var Style = GetSelectedValue("DivCopyStyle");
                BindSampleSize(KeyNo, Style, "DDLCopySize");
            });

            $(document).delegate("#DDLCopyThreadType", "igcomboselectionchanged", function (evt, ui) {
                BindData(1);
            });

            $("#btnCopyItems").click(function () {
                var Style = GetSelectedValue("DivCopyStyle");
                var KeyNumber = GetSelectedValue("DDLCopyKeyNo");
                var SampleStage = GetSelectedValue("DDLCopySampleStage");
                var Size = GetSelectedValue("DDLCopySize");

                var ThreadType = GetSelectedValue("DDLCopyThreadType");
                var ToStyle = GetSelectedValue("DivCopyToStyle");
                var ToKeyNo = $("#hdToKeyNo").val();

                CopyThread(KeyNumber, Style, SampleStage, Size, ToStyle, ThreadType, ToKeyNo);
            });

        });

        function Onload(KeyNo, Buyer, cntThread) {

            if (cntThread != "0") {
                alert("Thread Calculation already exists.");
            }

            $("#hdToKeyNo").val(KeyNo);
            BindFromStyleKey(Buyer, 0, 1, "DivCopyStyle")

            BindToStyle(KeyNo, "DivCopyToStyle");
        }

        function CopyThread(KeyNumber, Style, SampleStage, Size, ToStyle, ThreadType, ToKeyNo) {
            $.ajax(
            {
                type: "GET",
                url: URL + "/CopyThread",
                contentType: "application/json; charset=utf-8",
                data: {
                    KeyNumber: JSON.stringify(KeyNumber), Style: JSON.stringify(Style), SampleStage: JSON.stringify(SampleStage), Size: JSON.stringify(Size),
                    ToStyle: JSON.stringify(ToStyle), ThreadType: JSON.stringify(ThreadType), ToKeyNo: JSON.stringify(ToKeyNo),
                },
                dataType: "json",
                success: function (response) {
                    if (response.d != -1)
                        alert("Thread Calculation Inserted.");
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }


        function BindToStyle(KeyNo, Ctrl) {
            $.ajax(
            {
                type: "GET",
                url: URL + "/BindToStyle",
                contentType: "application/json; charset=utf-8",
                data: {
                    KeyNo: JSON.stringify(KeyNo)
                },
                dataType: "json",
                success: function (response) {
                    var sou = response.d;
                    ComboBind(sou, "#" + Ctrl, 150);
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }


        function BindFromStyleKey(Buyer, Style, type, Ctrl) {
            $.ajax(
            {
                type: "GET",
                url: URL + "/BindFromStyleKeyNo",
                contentType: "application/json; charset=utf-8",
                data: {
                    Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), type: JSON.stringify(type)
                },
                dataType: "json",
                success: function (response) {
                    var sou = response.d;
                    ComboBind(sou, "#" + Ctrl, 150);
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }

        function ComboBind(sou, Name, width) {
            var options = {
                dataSource: sou,
                width: width,
                height: 24,
                dropDownWidth: 150,
                dropDownHeight: 150,
                textKey: "DataValue",
                valueKey: "DataID",
                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "contains",
                locale: { placeHolder: "" },
                dropDownOrientation: "bottom",
                headerTemplate: " ",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}"
            };

            $(Name).igCombo(options);
        }


        function BindSampleSize(KeyNo, StyleID, Ctrl) {


            $.ajax(
            {
                type: "GET",
                url: URL + "/BindSampleSize",
                contentType: "application/json; charset=utf-8",
                data: {
                    KeyNo: JSON.stringify(KeyNo), StyleID: JSON.stringify(StyleID)
                },
                dataType: "json",
                success: function (response) {
                    var sou = response.d;
                    ComboBind(sou, "#" + Ctrl, 150);
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }
        function GetSelectedValue(Dropdown) {

            var SelectedValue = '0';

            var items = $("#" + Dropdown).igCombo('selectedItems');

            if (items != null) {
                $.each(items, function (index) {
                    SelectedValue = items[index].data.DataID;
                });
            }

            // if ($("#" + Dropdown).hasClass('ui-igcombo-wrapper')) {
            // if ($("#" + Dropdown).igCombo('value').length > 0)
            //    SelectedValue = $("#" + Dropdown).igCombo('value');
            //  }
            return SelectedValue;
        }

        function GetSelectedValueType(Dropdown) {

            var SelectedValue = '0';

            //var items = $("#" + Dropdown).igCombo('selectedItems');

            //if (items != null) {
            //    $.each(items, function (index) {
            //        SelectedValue = items[index].data.DataValue;
            //    });
            //}

            // if ($("#" + Dropdown).hasClass('ui-igcombo-wrapper')) {
            // if ($("#" + Dropdown).igCombo('value').length > 0)
            //    SelectedValue = $("#" + Dropdown).igCombo('value');
            //  }
            SelectedValue = $("#" + Dropdown).igCombo('text');
            return SelectedValue;
        }
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input id="hdToKeyNo" type="hidden" />
    <div id="DailogCopy">
        <table style="width: 275px;">
            <tr style="display: none;">
                <td style="font-family: Calibri; font-weight: bold; font-size: 12px;">Buyer</td>
                <td>
                    <div id="DDLCopyBuyer"></div>
                </td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-weight: bold; font-size: 12px;">From Style</td>
                <td>
                    <div id="DivCopyStyle"></div>
                </td>
            </tr>

            <tr>
                <td style="font-family: Calibri; font-weight: bold; font-size: 12px;">Key#</td>
                <td>
                    <div id="DDLCopyKeyNo"></div>
                </td>
            </tr>

            <tr>
                <td style="font-family: Calibri; font-weight: bold; font-size: 12px;">Sample Stage</td>
                <td>
                    <div id="DDLCopySampleStage"></div>
                </td>
            </tr>


            <tr>
                <td style="font-family: Calibri; font-weight: bold; font-size: 12px;">Size </td>
                <td>
                    <div id="DDLCopySize"></div>
                </td>
            </tr>

            <tr>
                <td style="font-family: Calibri; font-weight: bold; font-size: 12px;">Thread Type </td>
                <td>
                    <div id="DDLCopyThreadType"></div>
                </td>
            </tr>

            <tr>
                <td style="font-family: Calibri; font-weight: bold; font-size: 12px;" colspan="2" align="center">&nbsp;</td>
            </tr>

            <tr>
                <td style="font-family: Calibri; font-weight: bold; font-size: 12px;">To Style
                </td>
                <td>
                    <div id="DivCopyToStyle"></div>
                </td>
            </tr>

            <tr>
                <td style="font-family: Calibri; font-weight: bold; font-size: 12px;" colspan="2" align="center">
                    <input type="button" id="btnCopyItems" value="Copy" class="ButtonNormal" />
                </td>
            </tr>

        </table>
    </div>
</asp:Content>

