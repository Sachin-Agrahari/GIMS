<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_Report_OrderSummarySheet_OrderWise_Rec_Issue" Codebehind="OrderWise_Rec_Issue.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js"></script>


    <style type="text/css">
        #LblMainheader {
            font-family: Calibri;
            font-size: 20px;
            font-weight: bold;
        }

        .Heading {
            font-family: Calibri;
            font-size: 15px;
            font-weight: bold;
            width: 100px;
        }

        .Heading1 {
            font-family: Calibri;
            font-size: 12px;
            font-weight: bold;
            text-align: center;
            border: 1px solid gray;
            border-radius: 5px;
        }

            .Heading1 label {
                padding-left: 10px;
                padding-right: 10px;
            }

        .Button {
            background: #3498DB linear-gradient(to bottom, #3498DB, #2980B9) repeat scroll 0% 0%;
            border-radius: 6px;
            font-family: Arial;
            color: #FFF;
            font-size: 12px;
            padding: 5px 5px 5px 5px;
            text-decoration: none;
            vertical-align: middle;
            width: 80px;
            border: 1px solid white;
        }
    </style>

    <script type="text/javascript">
        var URL = 'OrderWise_Rec_Issue.aspx';
        $(document).ready(function () {
            //  $("#DDLOrderNo").igCombo({ width: 450, dropDownWidth: 450, dropDownHeight: 150 });
            BindAllPO();

            $(document).delegate("#DDLOrderNo", "igcomboselectionchanged", function (evt, ui) {
                var OrderNo = $("#DDLOrderNo").igCombo("value");
                GetSupplierName(OrderNo);
            });
            $('#BtnPrint').click(function () {
                BindCrystalReport();
            });

            $('#ChkSeprate').change(function () {
                if ($(this).prop('checked')) {
                    $('#rdFabricType1').hide();
                    $("input[name=rdReportType][value='1']").prop("checked", true);
                }
                else {
                    $('#rdFabricType1').show();
                    $("input[name=rdReportType][value='0']").prop("checked", true);

                }
            });
        });
        function OnLoadCallEditMethod(CompCode, UserId, Mattype) {
            $('#HCompcode').val(CompCode);
            $('#HUserId').val(UserId);
            $('#HMattype').val(Mattype);

            //  $("#DDLOrderNo").igCombo({ width: 150, height: 28, enableClearButton: false, mode: "dropdown" });

            // $("#DDLOrderNo").igCombo({ width: 450, dropDownWidth: 450, dropDownHeight: 150});
        }
        function BindAllPO() {
            var CompCode = $('#HCompcode').val();
            var Mattype = $('#HMattype').val();

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindAllPONO",
                contentType: "application/json; charset=utf-8",
                data: {
                    CompCode: JSON.stringify(CompCode), Mattype: JSON.stringify(Mattype)
                },
                dataType: "json",
                async: false,
                success: function (response) {

                    var sou = response.d;

                    $("#DDLOrderNo").igCombo({
                        dataSource: sou,
                        width: 450,
                        //height: 28,
                        dropDownWidth: 450,
                        dropDownHeight: 150,
                        textKey: "DataValue",
                        valueKey: "DataId",
                        virtualization: true,
                        footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                        filteringType: "local",
                        filteringCondition: "contains",
                        highlightMatchesMode: "contains",
                        placeHolder: "Focus me...",
                        dropDownOrientation: "bottom",
                        multiSelection: {
                            enabled: false,
                            showCheckboxes: false,
                        },

                    });

                }
            });
        }
        function GetSupplierName(OrderNo) {
            var CompCode = $('#HCompcode').val();
            var Mattype = $('#HMattype').val();

            $.ajax(
            {
                type: "GET",
                url: URL + "/GetSupplierName",
                contentType: "application/json; charset=utf-8",
                data: {
                    CompCode: JSON.stringify(CompCode), Mattype: JSON.stringify(Mattype), OrderNo: JSON.stringify(OrderNo)
                },
                dataType: "json",
                async: false,
                success: function (response) {
                    var sou = response.d;

                    $('#LblSupplierName').text(sou[0].DataValue);

                }
            });
        }
        function BindCrystalReport() {
            var Compcode = $("#HCompcode").val();
            var Mattype = $('#HMattype').val();
            var OrderNo = $("#DDLOrderNo").igCombo("value");
            var FabricType = $('input[name="rdFabricType"]:checked').val();
            var ReportType = $('input[name="rdReportType"]:checked').val();
            var RepDetailSummary = $('input[name="rdDetail"]:checked').val();
            var Seprate = ($('#ChkSeprate').prop('checked') == true ? 1 : 0);

            $('#ChkSeprate')

            if (OrderNo == "") {
                alert('Please select order NO from List');
                return;
            }
            var Param = '';
            Param = "Mattype=" + Mattype + "&OrderNo=" + OrderNo + "&Compcode=" + Compcode + "&ReportNo=3"
            Param += "&FabricType=" + FabricType + "&ReportType=" + ReportType + "&RepDetailSummary=" + RepDetailSummary + "";
            Param += "&Seprate=" + Seprate + "";

            var URL = "";
            URL = "/Reports/Inventory_Report.aspx?" + Param + "";
            window.open(URL, "popUpWindow", 'width=800,height=600, top=200, Left=200');

            //$('#FrmCrystalReport').show();
            // $('#FrmCrystalReport').attr('src', URL);         

        }
        function openWin() {
            var divContent = document.getElementById("FrmCrystalReport").outerHTML;
            var myWindow = window.open('', '', 'width=600,height=400');
            var doc = myWindow.document;
            doc.open();
            doc.write(divContent);
            doc.close();
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HCompcode" value="" />
    <input type="hidden" id="HUserId" value="" />
    <input type="hidden" id="HMattype" value="F" />
    <table style="width: 600px; padding-top: 20px;">
        <tr>
            <td colspan="2">
                <label id="LblMainheader">Order Wise Issue Receiving</label>
            </td>
            <td align="right">
                <input type="button" id="BtnPrint" value="Print" class="Button" />
            </td>
        </tr>
        <tr>
            <td colspan="3">
                <hr style="border: none; height: 1px; background-color: gray" />
            </td>
        </tr>
        <tr>
            <td colspan="3">
                <br />
            </td>
        </tr>
        <tr>
            <td colspan="3">
                <fieldset>
                    <table>
                        <tr>
                            <td class="Heading">Order No.</td>
                            <td colspan="2">
                                <select id="DDLOrderNo"></select>
                            </td>
                        </tr>
                        <tr>
                            <td class="Heading">Supplier Name</td>
                            <td colspan="2">
                                <label id="LblSupplierName"></label>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="3">
                                <fieldset class="Heading1">
                                    <legend>Fabric Type</legend>
                                    <label>
                                        <input type="radio" name="rdFabricType" value="0" checked="checked" />Both</label>
                                    <label>
                                        <input type="radio" name="rdFabricType" value="1" />Grey</label>
                                    <label>
                                        <input type="radio" name="rdFabricType" value="2" />Process</label>
                                </fieldset>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="3">
                                <fieldset class="Heading1">
                                    <legend>Report Type</legend>
                                    <table style="width: 100%">
                                        <tr>
                                            <td align="center">

                                                <label>
                                                    <input type="checkbox" id="ChkSeprate" />Separate Report</label>

                                                <label>
                                                    <input type="radio" name="rdDetail" value="0" checked="checked" />Summary</label>
                                                <label>
                                                    <input type="radio" name="rdDetail" value="1" />Detail</label>

                                            </td>
                                        </tr>

                                        <tr>
                                            <td align="center">

                                                <label id="rdFabricType1">
                                                    <input type="radio" name="rdReportType" value="0" checked="checked" />Both</label>
                                                <label id="rdFabricType2">
                                                    <input type="radio" name="rdReportType" value="1" />Receiving</label>
                                                <label id="rdFabricType3">
                                                    <input type="radio" name="rdReportType" value="2" />Issue</label>
                                            </td>
                                        </tr>


                                    </table>
                                </fieldset>
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>

    </table>

    <div id="DVDialog" style="display: none">
        <%-- <iframe id="FrmCrystalReport" style="width: 100%; height: 100%"></iframe>--%>
    </div>
</asp:Content>

