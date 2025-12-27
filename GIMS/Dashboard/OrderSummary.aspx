<%@ Page Language="C#" AutoEventWireup="true" Inherits="Dashboard_OrderSummary" CodeFile="OrderSummary.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="stylesheet" href="assets/css/bootstrap.css" />

    <%--    <link rel="stylesheet" href="/Content/css/bootstrap.css" />
    <link rel="stylesheet" href="/Content/css/site.css" />
    <script src="/Scripts/jquery-3.6.0.js"></script>--%>
    
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <script src="assets/js/pages/OrderSummary-2.1.js"></script>
    <link href="assets/css/app.css" rel="stylesheet" />
    
    <style>
        .table > :not(caption) > * > * {
            padding: 0.5rem 0.5rem;
        }
    </style>

</head>
<body>
    <form id="form1" runat="server">
        <input type="hidden" id="HCompcode" value="" />

        <section class="section">
            <div class="row mb-2">
                <div class="col-12 col-md-6">
                    <div class="card-header" style="padding-top: 0.5rem; padding-bottom: 0rem; padding-left: 0.5rem;">
                        <div class="col-md-12">
                            <div class="col-md-12 col-12">
                                <h4 id="ReportHeader">Buyer Order Report</h4>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-12 col-md-6">
                    <div class="col-md-12">
                        <div class="form-group">
                            <input type="button" id="BtnReportExecute" class="btn icon icon-left btn-primary" value="Execute" style="float: right; margin-left: 10px;" />

                            <input type="button" id="BtnExport" class="btn icon icon-left btn-primary" value="Export" style="float: right; margin-left: 10px;display:none;" />

                            <select id="ddlExportData" class="btn btn-primary " style="float: right; margin-left: 10px; width: 125px;">
                                <option value="2" selected="selected">Export</option>
                                <option value="0">Summary</option>
                                <option value="1">Detail</option>
                            </select>



                            <input type="button" id="BtnPrintCrystal" class="btn icon icon-left btn-primary" value="Print" style="float: right; margin-left: 10px;" title="Print Report.." />

                            <input type="button" id="BtnPrint" class="btn icon icon-left btn-primary" value="Preview" title="Print Report.." style="width: 80px; display: none" />

                        </div>
                    </div>

                </div>
                <div class="col-12 col-md-12">
                    <div class="col-md-12 left_col" style="min-height: 700px; max-height: 700px; overflow-y: auto;">

                        <table style="width: 100%">
                            <tr>
                                <td style="width: 120px;">
                                    <select id="ddlReportType" class="form-select">
                                        <option value="0" selected="selected">Summary</option>
                                        <option value="1">Detail</option>
                                    </select>
                                </td>
                                <td style="width: 120px;" id="TDShow1">
                                    <select id="ddlGroupDate" class="form-select">
                                        <option value="3">Weekly</option>
                                        <option value="1" selected="selected">Monthly</option>
                                        <option value="5">Quarterly</option>
                                        <option value="6">Half-yearly</option>
                                    </select>
                                </td>
                                <td style="width: 200px;" id="TDShow2">
                                    <select id="ddlReportGroup" class="form-select">
                                        <option value="Premises">Premises</option>
                                        <option value="Status">Status</option>
                                        <option value="Premises C">Premises C&P</option>
                                        <option value="BuyingHouse">Buying House</option>
                                        <option value="BuyingHouse Buyer">Buying House + Buyer</option>
                                        <option value="Buyer">Buyer</option>
                                        <option value="Buyer Segment">Buyer Segment</option>
                                        <option value="Buyer C">Buyer C&P</option>
                                        <option value="Buyer (Style Count)">Buyer (Style Count)</option>
                                        <option value="Buyer (Style Count)  C">Buyer (Style Count)  C&P</option>
                                        <option value="PD Merchant">Sample Merchant</option>
                                        <option value="Prod Merchant">Prod Merchant</option>
                                        <option value="BuyerBrand" selected="selected">Buyer + Brand</option>
                                        <option value="PremisesWashProcess">Premises + Wash Process</option>
                                        <option value="BuyerWashProcess">Buyer + Wash Process</option>
                                        <option value="BuyerSegment">Buyer + Segment</option>
                                        <option value="WashProcess">Wash Process</option> 
                                        <option value="DatePremisesWise">Date + PremisesWise</option>
                                    </select>

                                </td>
                                <td style="width: 120px;">
                                    <select id="ddlStatus" class="form-select">
                                        <option value="0">Un Shipped</option>
                                        <option value="2" selected="selected">Un Shipped with Projected</option>
                                        <option value="1">Shipped</option>
                                        <option value="7">Projected</option>
                                        <option value="9">Cancelled1</option>
                                        <option value="10">Hold</option>
                                    </select>
                                </td>
                                <td style="width: 120px;">
                                    <select id="ddlSegment" class="form-select" multiple="multiple">
                                        <option value="Accessories" selected="selected">Accessories</option>
                                        <option value="Home Furnishing" selected="selected">Home Furnishing</option>
                                        <option value="Knitted" selected="selected">Knitted</option>
                                        <option value="Woven" selected="selected">Woven</option>
                                        <option value="Sweater" selected="selected">Sweater</option>
                                    </select>
                                </td>
                                <td style="width: 120px;">
                                    <select id="ddlDelDateType" class="form-select">
                                        <option value="1" selected="selected">Ex-Factory</option>
                                        <option value="2">Ex-Country</option>
                                        <option value="6">PCD</option>
                                        <option value="7">Wash Date</option>
                                        <option value="0">Ship Date</option>
                                        <option value="4">Order Entry Date</option>
                                    </select>

                                </td>
                                <td></td>
                            </tr>
                            <tr>
                                <td colspan="10">
                                    <div class="table-responsive">
                                        <div id="DvReport"></div>
                                        <div id="DvReportPrint" style="display: none"></div>
                                    </div>
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
            </div>
        </section>
        <div id="DvReportTypeSelecor" style="display: none">
            <table style="font-family: Calibri; font-size: 12px;">
                <tr>
                    <td>
                        <fieldset>
                            <legend>Print Type</legend>

                            <label>
                                <input type="radio" id="ChkStyleWise" name="ReportTypeSelector" value="0" checked="checked" />
                                Style Wise
                            </label>
                            <label>
                                <input type="radio" id="ChkPOWise" name="ReportTypeSelector" value="1" />
                                Po Wise</label>
                            <label>
                                <input type="radio" id="ChkPrintColour" name="ReportTypeSelector" value="2" />
                                Print + Colour Wise</label>
                        </fieldset>

                    </td>
                </tr>
            </table>

        </div>

        <%--  <script src="assets/js/jquery-2.2.4.min.js"></script>--%>

        <script src="../JS/CommnUserControl/jquery-1.12.4.js"></script>
        <script src="../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
        <link href="../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />

        <script src="assets/js/bootstrap.bundle-4.5.2.min.js"></script>
        <link href="assets/js/bootstrap-4.5.2.min.css" rel="stylesheet" />
        <link href="assets/js/bootstrap-multiselect.css" rel="stylesheet" />
        <script src="Multiselect/bootstrap-multiselect.js"></script>
        <script src="/JS/CommnUserControl/Merge.js"></script>
        <%--  <link href="/css/jquery.dataTables.min.css" rel="stylesheet" />--%>

        <script src="/JS/CommnUserControl/jquery.dataTables.min.js" type="text/javascript"></script>

    </form>
</body>
</html>
