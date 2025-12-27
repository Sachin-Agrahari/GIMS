<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Report_BuyerOrder_Report_ExportMasterData" Codebehind="ExportMasterData.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Report</title>
    <meta name="viewport" content="width=device-width, initial-scale=1">

    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js"></script>


    <script type="text/javascript">
        var URL = 'ExportMasterData.aspx';
        function OnLoadCallEditMethod(Compcode, FDate, TDate, Buyer, Style, KeyNo, Qty, QtyType, Download, Desc, Row, DirectKeyNo, Segment, DetailReport) {

            $('#HKeyNo').val(KeyNo);
            $('#HCompcode').val(Compcode);
            $('#HFDate').val(FDate);
            $('#HTDate').val(TDate);
            $('#HBuyer').val(Buyer);
            $('#HStyle').val(Style);
            $('#HQty').val(Qty);
            $('#HQtyType').val(QtyType);
            $('#HDesc').val(Desc);
            $('#HRow').val(Row);
            $('#HDownload').val(Download);
            $('#HDirectKeyNo').val(DirectKeyNo);
            $('#HSegment').val(Segment);
            $('#HDetailReport').val(DetailReport);

        }
        $(document).ready(function () {

            $(document).ajaxStart(function () {
                $("#wait").css("display", "block");
            });
            $(document).ajaxComplete(function () {
                $("#wait").css("display", "none");
            });

            $("input[name='RdExportType']").change(function () {
                var ExportType = $("input[name='RdExportType']:checked").val();
                if (ExportType == 1) {
                    //  window.parent.callFromChild();

                    $('#TrStyleData').show();

                }
                else {
                    $('#TrStyleData').hide();
                }
            });


            $('#BtnExport').click(function () {
                // $('.loader').show();
                var ExportType = $("input[name='RdExportType']:checked").val();
                if (ExportType == 0) {
                    window.parent.callFromChild();
                }
                else {
                    BindReport();
                }
            });

        });
        function BindReport() {
            var ExportType = $("input[name='RdExportType']:checked").val();

            var AllShip = '';
            $("input:checkbox[name=ChkShip]:checked").each(function () {
                AllShip += $(this).val() + ',';
            });

            var AllProduction = '';
            $("input:checkbox[name=chkProduction]:checked").each(function () {
                AllProduction += $(this).val() + ',';
            });


            var SelAccessory = '0';
            SelAccessory = ($("#ChkAccessoryType").prop('checked') == true ? 1 : 0);

            if (typeof SelAccessory === 'undefined') {
                SelAccessory = '0';
            }
            var SelFabric = '0';
            SelFabric = ($("#ChkFabricType").prop('checked') == true ? 1 : 0);
            if (typeof SelFabric === 'undefined') {
                SelFabric = '0';
            }
            var SelRemark = ($("#ChkRemark").prop('checked') == true ? 1 : 0);
            var SelSurPlus = ($("#ChkSurPlus").prop('checked') == true ? 1 : 0);

            var KeyNo = $('#HKeyNo').val();
            var Compcode = $('#HCompcode').val();
            var FDate = $('#HFDate').val();
            var TDate = $('#HTDate').val();
            var Buyer = $('#HBuyer').val();
            var Style = $('#HStyle').val();
            var Qty = $('#HQty').val();
            var QtyType = $('#HQtyType').val();
            var Desc = $('#HDesc').val();
            var Row = $('#HRow').val();
            var Download = $('#HDownload').val();
            var DirectKeyNo = $('#HDirectKeyNo').val();
            var Segment = $('#HSegment').val();
            var DetailReport = $('#HDetailReport').val();



            var data = {
                Compcode: Compcode, FDate: FDate, TDate: TDate, Buyer: Buyer, Style: Style, KeyNo: KeyNo, Qty: Qty, QtyType: QtyType, Download: Download, Desc: Desc, Row: Row,
                DirectKeyNo: DirectKeyNo, Segment: Segment, DetailReport: DetailReport, ExportType: ExportType, AllShip: AllShip,
                AllProduction: AllProduction, SelAccessory: SelAccessory, SelFabric: SelFabric, SelRemark: SelRemark, SelSurPlus: SelSurPlus
            };
            var json_data = JSON.stringify(data);

            $.ajax({
                type: "POST",
                url: URL + "/BindReport",
                data: json_data,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    var HtmlData = response.d;
                    //$('#DvReport').html('');
                    window.open('data:application/vnd.ms-excel,' + escape(HtmlData));
                    //$('#DvReport').append(HtmlData);
                    //$('.loader').hide();

                },
                error: function () {
                    alert("Failed to load Item");
                    //$('.loader').hide();
                }
            });
        }

    </script>
    <style type="text/css">
        .loader {
            border: 16px solid #f3f3f3;
            border-radius: 50%;
            border-top: 16px solid blue;
            border-right: 16px solid green;
            border-bottom: 16px solid red;
            width: 40px;
            height: 40px;
            -webkit-animation: spin 2s linear infinite;
            animation: spin 2s linear infinite;
            position: absolute;
            margin-top: -15px;
        }

        @-webkit-keyframes spin {
            0% {
                -webkit-transform: rotate(0deg);
            }

            100% {
                -webkit-transform: rotate(360deg);
            }
        }

        @keyframes spin {
            0% {
                transform: rotate(0deg);
            }

            100% {
                transform: rotate(360deg);
            }
        }

        #wait {
            text-align: center;
            display: none;
            width: 200px;
            height: 89px;
            border: 0px solid black;
            position: absolute;
            top: 4%;
            /*left: 50%;*/
            padding: 2px;
        }
    </style>

</head>
<body>
    <form id="form1" runat="server">
        <input type="hidden" id="HKeyNo" value="" />
        <input type="hidden" id="HCompcode" value="" />
        <input type="hidden" id="HFDate" value="" />
        <input type="hidden" id="HTDate" value="" />
        <input type="hidden" id="HBuyer" value="" />
        <input type="hidden" id="HStyle" value="" />
        <input type="hidden" id="HQty" value="0" />
        <input type="hidden" id="HQtyType" value="" />
        <input type="hidden" id="HDesc" value="" />
        <input type="hidden" id="HRow" value="" />
        <input type="hidden" id="HDownload" value="" />
        <input type="hidden" id="HDirectKeyNo" value="" />
        <input type="hidden" id="HSegment" value="" />
        <input type="hidden" id="HDetailReport" value="0" />

        <div>
            <table style="font-family: Calibri; font-size: 13px;width:100%">
                <tr>
                    <td colspan="2">
                        <label>

                            <input type="radio" value="0" name="RdExportType" checked="checked" />
                            Default Data</label>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <label>
                            <input type="radio" value="1" name="RdExportType" />
                            Style Data</label>

                    </td>
                </tr>
                <tr id="TrStyleData" style="display: none">
                    <td colspan="2">
                        <table style="padding-left: 15px;width: 100%;">
                            <tr>
                                <td>
                                    <label>
                                        <input type="checkbox" value="0" name="ChkShip" />
                                        Ship Detail</label>

                                    <label>
                                        <input type="checkbox" value="1" id="ChkRemark" />Remark</label>
                                    <label>
                                        <input type="checkbox" value="1" id="ChkSurPlus" />Sur Plus</label>

                                    <label style="display: none">
                                        <input type="checkbox" value="1" name="ChkShip" />Sketch</label>
                                </td>
                            </tr>
                            <tr>
                                <td>

                                    <fieldset>
                                        <legend>Production</legend>
                                        <label>
                                            <input type="checkbox" value="1" name="chkProduction" />Cutting</label>

                                        <label>
                                            <input type="checkbox" value="2" name="chkProduction" />Sewing</label>

                                        <label>
                                            <input type="checkbox" value="3" name="chkProduction" />Finishing</label>
                                        <label>
                                            <input type="checkbox" value="4" name="chkProduction" />Packing</label>

                                    </fieldset>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <label>
                                        <input type="checkbox" id="ChkAccessoryType" />Accessory</label>
                                    <%--  <fieldset>
                            <legend>
                                <label>
                                    <input type="checkbox" id="ChkAccessoryType" />Accessory</label></legend>
                            <label>
                                <input type="radio" value="0" name="RdAccessory" disabled="disabled" />Detail</label>
                            <label>
                                <input type="radio" value="1" name="RdAccessory" disabled="disabled" />Summary</label>

                        </fieldset>--%>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <label>
                                        <input type="checkbox" id="ChkFabricType" />Fabric</label>


                                    <%--  <fieldset>
                            <legend>
                                <label>
                                    <input type="checkbox" id="ChkFabricType" />Fabric</label></legend>
                            <label>
                                <input type="radio" value="0" name="RdFabric" disabled="disabled" />Detail</label>
                            <label>
                                <input type="radio" value="1" name="RdFabric" disabled="disabled" />Summary</label>

                        </fieldset>--%>

                                </td>
                            </tr>

                        </table>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="center">

                        <%-- <div class="loader" style="display: none"></div>--%>
                        <input type="button" id="BtnExport" value="Export" class="btnNew" />
                    </td>
                </tr>

            </table>
            <div id="DvReport"></div>

            <div id="wait">
                <div>
                    <br />
                    <br />

                    <img src='/images/updateProgress.gif' alt="Wait" />
                    <br />
                    Please Wait While Loading Data ...
                </div>
            </div>

        </div>
    </form>
</body>
</html>
