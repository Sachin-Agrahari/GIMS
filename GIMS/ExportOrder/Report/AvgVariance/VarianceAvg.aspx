<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Report_AvgVariance_VarianceAvg" Codebehind="VarianceAvg.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js"></script>

    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <script type="text/javascript">
        var URL = "VarianceAvg.aspx";

        $(document).ready(function () {

            $('#txtFromdate').datepicker({
                dateFormat: 'dd-M-yy',
                autoOpen: false,
            }).datepicker("setDate", "-30");

            $('#txtTodate').datepicker({
                dateFormat: 'dd-M-yy',
                autoOpen: false,
            }).datepicker("setDate", "0");

            $(document).delegate("#Dv_Buyer", "igcomboselectionchanged", function (evt, ui) {
                var Buyer = "0";
                Buyer = GetSelectedValue("Dv_Buyer");
                BindStyle(Buyer);
            });

            $(document).delegate("#Dv_Style", "igcomboselectionchanged", function (evt, ui) {
                var Style = GetSelectedValue("Dv_Style");
                BindMultiKeyNoApi('Dv_KeyNo', Style, 0, 0, { checkboxes: false, OrderType: 1, width: 193, height: 28, dropDownHeight: 500, placeHolder: "Select Key Number" });
            });

            $(document).delegate("#Dv_KeyNo", "igcomboselectionchanged", function (evt, ui) {
                var KeyNo = GetSelectedValue("Dv_KeyNo");
                /// BindOrderDetail(KeyNo);
            });

            BindBuyer('');

            $("#Dv_Style").igCombo({
                dataSource: null,
                textKey: "DataValue",
                valueKey: "DataID",
                width: 193,
                height: 28,
                allowCustomValue: true,
                locale: { placeHolder: "Select Style" }
            });
            $("#Dv_KeyNo").igCombo({ width: 193, height: 28, dataSource: null });

            $(document).delegate("#dvFabric", "igcomboselectionchanged", function (evt, ui) {
                BindColour();
                BindPrint();
                BindQuality();
            });

            $("#dvColour").igCombo({ width: 193, height: 28, dataSource: null });
            $("#dvPrint").igCombo({ width: 193, height: 28, dataSource: null });
            $("#dvQuality").igCombo({ width: 193, height: 28, dataSource: null });

            BindFabric();
            BindColour();
            BindPrint();

        });

        function GetSelectedValue(Dropdown) {

            var SelectedValue = '0';

            var value = $("#" + Dropdown).igCombo('value');

            if (value.length != 0) {
                var items = $("#" + Dropdown).igCombo('selectedItems');

                if (items != null) {
                    $.each(items, function (index) {
                        SelectedValue = items[index].data.DataID;
                    });
                }
            }
            return SelectedValue;
        }

        function GetSelectedMultiValue(Dropdown) {

            var SelectedValue = '';
            var items = $("#" + Dropdown).igCombo('selectedItems');

            if (items != null) {
                $.each(items, function (index) {
                    SelectedValue += items[index].data.DataID + ",";
                });
            }
            return SelectedValue;
        }

        function BindBuyer(ReportType) {

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindBuyer",
                contentType: "application/json; charset=utf-8",
                data: {
                    BindType: JSON.stringify(ReportType)
                },
                dataType: "json",
                async: false, // Back Space problem load error page when false it
                success: function (response) {

                    var sou = response.d;

                    var options = {
                        dataSource: sou,
                        width: 193,
                        height: 28,
                        dropDownWidth: 250,
                        dropDownHeight: 400,
                        textKey: "DataValue",
                        valueKey: "DataID",
                        filteringType: "local",
                        visibleItemsCount: 15,
                        filteringCondition: "startsWith",
                        autoSelectFirstMatch: false,
                        footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                        multiSelection: {
                            enabled: false,
                            showCheckboxes: false,
                        },
                        locale: { placeHolder: "Select Buyer" }
                    };

                    $("#Dv_Buyer").igCombo(options);

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }

        function BindColour() {
            

            var Buyer = GetSelectedValue("Dv_Buyer");
            var Style = GetSelectedValue("Dv_Style");
            var KeyNo = GetSelectedValue("Dv_KeyNo");
            var Fabric = GetSelectedValue("dvFabric");

            var FromDate = $("#txtFromdate").val();
            var ToDate = $("#txtTodate").val();

            $.ajax({
                type: "GET",
                url: URL + "/BindColour",
                contentType: "application/json; charset=utf-8",
                data: {
                    FDate: JSON.stringify(FromDate), TDate: JSON.stringify(ToDate),
                    Buyer: JSON.stringify(Buyer), StyleID: JSON.stringify(Style), KeyNo: JSON.stringify(KeyNo), Fabric: JSON.stringify(Fabric)
                },
                dataType: "json",
                async: true, // Back Space problem load error page when false it
                success: function (response) {

                    var sou = response.d;
                    var options = {
                        dataSource: sou,
                        textKey: "DataValue",
                        valueKey: "DataID",
                        width: 193,
                        height: 28,
                        allowCustomValue: true,
                        locale: { placeHolder: "Select Colour" }
                    }
                    $("#dvColour").igCombo(options);

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }

        function BindPrint() {
            
            var Buyer = GetSelectedValue("Dv_Buyer");
            var Style = GetSelectedValue("Dv_Style");
            var KeyNo = GetSelectedValue("Dv_KeyNo");
            var Fabric = GetSelectedValue("dvFabric");

            var FromDate = $("#txtFromdate").val();
            var ToDate = $("#txtTodate").val();

            $.ajax({
                type: "GET",
                url: URL + "/BindPrint",
                contentType: "application/json; charset=utf-8",
                data: {
                    FDate: JSON.stringify(FromDate), TDate: JSON.stringify(ToDate),
                    Buyer: JSON.stringify(Buyer), StyleID: JSON.stringify(Style), KeyNo: JSON.stringify(KeyNo), Fabric: JSON.stringify(Fabric)
                },
                dataType: "json",
                async: true, // Back Space problem load error page when false it
                success: function (response) {

                    var sou = response.d;
                    var options = {
                        dataSource: sou,
                        textKey: "DataValue",
                        valueKey: "DataID",
                        width: 193,
                        height: 28,
                        allowCustomValue: true,
                        locale: { placeHolder: "Select Print" }
                    }
                    $("#dvPrint").igCombo(options);

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }

        function BindFabric() {

            var Buyer = GetSelectedValue("Dv_Buyer");
            var Style = GetSelectedValue("Dv_Style");
            var KeyNo = GetSelectedValue("Dv_KeyNo");

            var FromDate = $("#txtFromdate").val();
            var ToDate = $("#txtTodate").val();

            $.ajax({
                type: "GET",
                url: URL + "/BindFabric",
                contentType: "application/json; charset=utf-8",
                data: {
                    FDate: JSON.stringify(FromDate), TDate: JSON.stringify(ToDate),
                    Buyer: JSON.stringify(Buyer), StyleID: JSON.stringify(Style), KeyNo: JSON.stringify(KeyNo)
                },
                dataType: "json",
                async: true, // Back Space problem load error page when false it
                success: function (response) {

                    var sou = response.d;
                    var options = {
                        dataSource: sou,
                        textKey: "DataValue",
                        valueKey: "DataID",
                        width: 193,
                        height: 28,
                        allowCustomValue: true,
                        locale: { placeHolder: "Select Fabric" },
                        dropDownWidth: 300,
                    }
                    $("#dvFabric").igCombo(options);

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }

        function BindQuality() {

            var Buyer = GetSelectedValue("Dv_Buyer");
            var Style = GetSelectedValue("Dv_Style");
            var KeyNo = GetSelectedValue("Dv_KeyNo");
            var Fabric = GetSelectedValue("dvFabric");

            var FromDate = $("#txtFromdate").val();
            var ToDate = $("#txtTodate").val();

            $.ajax({
                type: "GET",
                url: URL + "/BindQuality",
                contentType: "application/json; charset=utf-8",
                data: {
                    FDate: JSON.stringify(FromDate), TDate: JSON.stringify(ToDate),
                    Buyer: JSON.stringify(Buyer), StyleID: JSON.stringify(Style), KeyNo: JSON.stringify(KeyNo), Fabric: JSON.stringify(Fabric)
                },
                dataType: "json",
                async: true, // Back Space problem load error page when false it
                success: function (response) {

                    var sou = response.d;
                    var options = {
                        dataSource: sou,
                        textKey: "DataValue",
                        valueKey: "DataID",
                        width: 193,
                        height: 28,
                        allowCustomValue: true,
                        locale: { placeHolder: "Select Quality" }
                    }
                    $("#dvQuality").igCombo(options);

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }

        function BindStyle(Buyer) {

            $.ajax(
          {
              type: "GET",
              url: URL + "/BindStyle",
              contentType: "application/json; charset=utf-8",
              data: {
                  Buyer: JSON.stringify(Buyer)
              },
              dataType: "json",
              async: true, // Back Space problem load error page when false it
              success: function (response) {

                  var sou = response.d;

                  var options = {
                      dataSource: sou,
                      textKey: "DataValue",
                      valueKey: "DataID",
                      width: 193,
                      height: 28,
                      allowCustomValue: true,
                      locale: { placeHolder: "Select Style" }
                  }

                  //var options = {
                  //    dataSource: sou,
                  //    width: 193,
                  //    height: 28,
                  //    dropDownWidth: 250,
                  //    dropDownHeight: 400,
                  //    textKey: "DataValue",
                  //    valueKey: "DataID",
                  //    filteringType: "local",
                  //    visibleItemsCount: 15,
                  //    filteringCondition: "startsWith",
                  //    autoSelectFirstMatch: false,

                  //    footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                  //    multiSelection: {
                  //        enabled: false,
                  //        showCheckboxes: false,
                  //    },
                  //    locale: { placeHolder: "Select Style" }
                  //};

                  $("#Dv_Style").igCombo(options);



              },
              failure: function (errMsg) {
                  $('#errorMessage').text(errMsg);
              }
          });

            //  BindApiMultiStyle("Dv_Style", '', Buyer,0, 3, { checkboxes: false, autoComplete: true, width: 193, height: 28, dropDownHeight: 500, placeHolder: "Select Style", selectionMode: "dropDownList" });
        }


    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <table style="width: 100%;max-width: 1100px;" >
        <tr>
            <td>From</td>
            <td>
                <input id="txtFromdate" type="text" />
            </td>
            <td>To</td>
            <td>
                <input id="txtTodate" type="text" />
            </td>
            <td></td>
            <td></td>
            <td></td>
            <td></td>
        </tr>
        <tr>
            <td>Buyer</td>
            <td>
                <div id="Dv_Buyer"></div>
            </td>
            <td>Style</td>
            <td>
                <div id="Dv_Style"></div>
            </td>
            <td>Key Number</td>
            <td>
                <div id="Dv_KeyNo"></div>
            </td>
            <td></td>
            <td></td>

        </tr>
        <tr>
            <td>Fabric</td>
            <td>
                <div id="dvFabric"></div>
            </td>
            <td>Print</td>
            <td>
                <div id="dvPrint"></div>
            </td>
            <td>Colour</td>
            <td>
                <div id="dvColour"></div>
            </td>
            <td>Quality</td>
            <td>
                <div id="dvQuality"></div>
            </td>
        </tr>
        <tr>
            <td colspan="8"></td>
        </tr>
        <tr>
            <td colspan="8">
                <div id="dvReport">
                </div>
            </td>
        </tr>
    </table>
</asp:Content>

