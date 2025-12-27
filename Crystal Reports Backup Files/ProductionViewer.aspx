<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="Reports_Production_Viewer" CodeFile="ProductionViewer.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>

    <script src="../JS/CommonProduEntry/ProductionViewer-6.4.js" type="text/javascript" ></script>
    <script src="../JS/CommnUserControl/jspdf.debug.js" type="text/javascript" ></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/igCombo/modernizr-2.8.3.js" type="text/javascript" ></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.core.js" type="text/javascript" ></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.lob.js" type="text/javascript" ></script>

    <link href="/css/jquery.dataTables.min.css" rel="stylesheet" />

    <script src="/JS/CommnUserControl/jquery.dataTables.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.dataTables.rowGrouping.js" type="text/javascript"></script>

    <%--    <script src="https://cdn.datatables.net/1.10.21/js/jquery.dataTables.min.js" type="text/javascript"></script>

    <script src="https://cdn.datatables.net/buttons/1.6.2/js/dataTables.buttons.min.js" type="text/javascript"></script>
    <script src="https://cdn.datatables.net/buttons/1.6.2/js/buttons.flash.min.js" type="text/javascript"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jszip/3.1.3/jszip.min.js" type="text/javascript"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/pdfmake.min.js" type="text/javascript"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/vfs_fonts.js" type="text/javascript"></script>
    <script src="https://cdn.datatables.net/buttons/1.6.2/js/buttons.html5.min.js" type="text/javascript"></script>
    <script src="https://cdn.datatables.net/buttons/1.6.2/js/buttons.print.min.js " type="text/javascript"></script>
    --%>

    <style>
        #Tblmain_filter {
            margin-top: -40px;
        }

        table.dataTable tbody td {
            word-break: break-word;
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

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

  <input type="hidden" id="HDirectkeyNo" value="" />
    <input type="hidden" id="HReportType" value="0" />
    <input type="hidden" id="HMultiPremies" value="0" />
    <input type="hidden" id="HMailFlag" value="0" />
    <input type="hidden" id="HADMINRight" value="0" />

    <table style="width: 1200px;">
        <tr>
            <td>
                <label id="lblPageHead"></label>
            </td>
        </tr>
        <tr>

            <td>
                <table style="width: 100%; margin-top: -5px;">
                    <tr>
                        <td>
                            <table style="width: 100%;">
                                <tr id="TRDateFillter">
                                    <td class="Heading tr1" style="width: 60px;">Premises</td>
                                    <td style="width: 150px;" class="tr1">
                                        <select id="DDLPremises"></select>
                                    </td>
                                    <td class="Heading tr1" style="width: 40px;">Date</td>
                                    <td  class="tr1">
                                        <input type="text" id="txtdate" style="width: 80px;" class="txtDate" />
                                    </td>
                                    <td id="Td1" class="Heading tr1" style="display: none">To Date</td>
                                    <td id="Td2" style="display: none">
                                        <input type="text" id="txtTodate" style="text-align: left; width: 80px;" class="txtDate" />
                                    </td>
                                    <td>
                                        <div id="dv_Desc">
                                            <select id="ddl_Desc" style="display: none;"></select>
                                        </div>
                                        <select id="DDLStatus">
                                            <option value="0">All</option>
                                            <option value="1">Not Achieved</option>
                                            <option value="2">Achieved</option>
                                        </select>
                                        <div id="TRCutToShip" style="margin-left: 45px;">
                                            <select id="DDLCutToShip" style="display: none;">
                                                <option value="2">BO To Ship</option>
                                                <option value="1">Cut To Ship</option>

                                            </select>
                                            <span id="spnRemark">
                                                <input id="ChkShowRemark" type="checkbox" />
                                                Show Remark
                                                <input id="ChkShortShippedRemark" type="checkbox" />
                                                Remark
                                            </span>
                                        </div>
                                    </td>
                                    <td></td>
                                    <td class="Heading"></td>
                                    <td></td>
                                </tr>

                                <tr id="TRStyleDetail" style="display: none">
                                    <td class="Heading">Buyer</td>
                                    <td>
                                        <select id="DDLBuyer"></select>
                                    </td>
                                    <td class="Heading">Style</td>
                                    <td>
                                        <select id="DDLStyle"></select>
                                    </td>
                                    <td class="Heading" style="width: 80px;">Key Number</td>
                                    <td>
                                        <select id="DDLKeyNumber"></select>
                                    </td>
                                    <td id="TDShortShipped">
                                        <input id="ChkShortShipped" type="checkbox" checked="checked" />
                                        <label id="lblShortShipped">Short Shipped</label>
                                        <select id="ddlBalQty" style="display: none;">
                                            <option value=">=">>= </option>
                                            <option value="<="><= </option>
                                            <option value="=">== </option>
                                        </select>
                                        <input id="txtShortShipped" type="text" style='width: 30px; margin-left: 5px;' value="10" />
                                    </td>
                                    <td class="Heading ProdPremises">Prod Premises
                                    </td>
                                    <td class="ProdPremises">
                                        <select id="DDLProdPremises"></select>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="Heading">
                                        <label class="TRReportType">ReportType</label></td>
                                    <td>
                                        <span class="TRReportType">
                                            <select id="ddl_ReportPattern">
                                                <option value="1">Monthly</option>
                                                <option value="3">Quarterly</option>
                                                <option value="6">Half yearly</option>
                                                <option value="12">Yearly</option>
                                            </select>
                                        </span>
                                    </td>
                                    <td class="Heading"></td>
                                    <td></td>
                                    <td class="Heading">
                                        <label class="TRSegment">Segment</label></td>
                                    <td>

                                        <select id="ddl_Segment" style="display: none;">
                                            <option value="">All</option>
                                            <option value="Accessories">Accessories</option>
                                            <option value="Home Furnishing">Home Furnishing</option>
                                            <option value="Knitted">Knitted</option>
                                            <option value="Woven">Woven</option>
                                        </select>
                                    </td>
                                    <td class="Heading">
                                        <span id="spnReportType">
                                            <input name="DetailReport" type="radio" value="1" />
                                            Summary
                                                <input name="DetailReport" type="radio" value="0" checked="checked" />
                                            Detail
                                        </span>
                                    </td>
                                    <td></td>
                                </tr>
                            </table>
                        </td>
                        <td id="Td4" colspan="4">
                            <div id="DvRecordType" style="display: none">
                                <label>
                                    <input type="radio" name="RdRecordType" value="Y" checked="checked" />
                                    <b>All Ballance</b>
                                </label>
                                <label>
                                    <input type="radio" name="RdRecordType" value="N" />
                                    <b>Greater Than 0</b>
                                </label>
                            </div>
                            <input type="button" id="BtnAdvancefilter" value="Advance Filter" class="btnNew" style="width: 90px; float: right;" />

                            <select id="ddlDownload" style="width: 85px; float: right; height: 25px;">
                                <option value="0">Download</option>
                                <option value="1">Buyer Wise</option>
                                <option value="2">Premises Wise</option>
                            </select>
                            <input type="button" id="BtnExport" class="btnNew" value="Export" style="float: right;" />
                            <input type="button" id="BtnPrint" class="btnNew" value="Print" style="float: right;" onclick="PrintReport()" />
                            <input type="button" id="BtnShow" class="btnNew" value="Show" style="float: right;" />
                            <input type="button" value="Edit" id="BtnEdit" class="btnNew" style="display: none; float: right;" />
                        </td>
                    </tr>
                </table>
                <%--  <table style="width: 100%;">
                    <tr id="TRDateFillter">
                        <td class="Heading tr1" style="width: 60px;">Premises</td>
                        <td style="width: 150px;">
                            <select id="DDLPremises"></select>
                        </td>
                        <td class="Heading tr1" style="width: 40px;">Date</td>
                        <td>
                            <input type="text" id="txtdate" style="width: 80px;" class="txtDate" />
                        </td>
                        <td id="Td1" class="Heading tr1" style="display: none">To Date</td>
                        <td id="Td2" style="display: none" >
                            <input type="text" id="txtTodate" style="text-align: left; width: 80px;" class="txtDate" />
                        </td>
                        <td id="Td4" colspan="4">
                            <input type="button" id="BtnAdvancefilter" value="Advance Filter" class="btnNew" style="width: 90px; float: right;" />
                            <input type="button" id="BtnExport" class="btnNew" value="Export" style="float: right;" />
                            <input type="button" id="BtnShow" class="btnNew" value="Show" style="float: right;" />
                        </td>

                    </tr>

                    <tr id="TRStyleDetail" style="display: none">
                        <td class="Heading">Buyer</td>
                        <td>
                            <select id="DDLBuyer"></select>
                        </td>
                        <td class="Heading">Style</td>
                        <td>
                            <select id="DDLStyle"></select>
                        </td>
                        <td class="Heading" style="width: 80px;">Key Number</td>
                        <td>
                            <select id="DDLKeyNumber"></select>
                        </td>
                        <td class="Heading ProdPremises">Prod Premises
                        </td>
                        <td class="ProdPremises">
                            <select id="DDLProdPremises"></select>
                        </td>
                    </tr>
                    <tr id="TRReportType">
                        <td class="Heading">ReportType</td>
                        <td>
                            <select id="ddl_ReportPattern">
                                <option value="1">Monthly</option>
                                <option value="3">Quarterly</option>
                                <option value="6">Half yearly</option>
                                <option value="12">Yearly</option>
                            </select>
                        </td>
                        <td class="Heading"></td>
                        <td></td>
                        <td class="Heading"></td>
                        <td></td>
                        <td class="Heading"></td>
                        <td></td>
                    </tr>
                </table>--%>

                <div id="TrAdvanceFilter" style="width: 760px; z-index: 215; margin-left: 20%; position: absolute; background-color: #c3edfb; border: 1px solid gray; display: none;" align="right">
                    <%--<img src="../../../images/Row_Delete.png" alt="Close it.." title="Click to close advance filter" id="closeAdvanceFilter" />--%>
                        <input type="button" id="closeAdvanceFilter" class="btnNew" value="Close" />

                    <table width="100%">
                        <tr>
                            <td>
                                <fieldset style="height: 130px">
                                    <legend id="Legend1">Fillter</legend>
                                    <table style="width: 100%">
                                        <tr id="trMerchant">
                                            <td class="HeadTd">Sampling Mer.</td>
                                            <td>
                                                <div id="dvSamplingMerchant" style="float: left;"></div>
                                            </td>
                                            <td class="HeadTd">Prod. Mer.</td>
                                            <td>
                                                <div id="dvProdMerchant" style="float: left;"></div>
                                            </td>
                                        </tr>
                                        <tr id="trBudVsAct">
                                            <td class="HeadTd">
                                                <select id="ddlBudFillterType">
                                                    <option value="All">All</option>
                                                    <option value="Fabric">Fabric</option>
                                                    <option value="Accessory">Accessory</option>
                                                    <option value="Production">Production</option>
                                                    <option value="Other">Other</option>
                                                </select>
                                            </td>
                                            <td class="HeadTd" colspan="3">Budget
                                                    <select id="ddlBudVsActPer">
                                                        <option value=""></option>
                                                        <option value=">=">>= </option>
                                                        <option value="<="><= </option>
                                                    </select>
                                               
                                                <input id="txtBudVsActPer" value="0" style="width: 40px;" onkeypress="return restrictInput(this, event,  integerOnly,5);" />
                                                 <b>%</b>
                                                Actual
                                                
                                            </td>
                                        </tr>

                                        <tr id="trMOQ">
                                            <td class="HeadTd" colspan="4">
                                                <div style="text-align: right; padding-right: 150px;">
                                                    <input type="radio" name="R_MOQ" value="1" />
                                                    MOQ
                                                <input type="radio" name="R_MOQ" value="2" checked />
                                                    With Out MOQ
                                                <input type="radio" name="R_MOQ" value="0"  />
                                                    All
                                                </div>
                                            </td>
                                        </tr>
                                        <tr id="trQty">
                                            <td class="HeadTd">
                                                <label id="lblQty">Qty</label>
                                            </td>
                                            <td>
                                                <select id="ddlQty">
                                                    <option value=">=">>= </option>
                                                    <option value="<="><= </option>
                                                </select>
                                                <input id="txtQty" value="0" style="width: 60px;" onkeypress="return restrictInput(this, event,  integerOnly,5);" />
                                            </td>
                                            <td class="HeadTd TrStatus">Status
                                            </td>
                                            <td class="TrStatus">
                                                <select id="ddlStatus">
                                                    <option value="1" selected="selected">Shipped</option>
                                                    <option value="0">UnShipped</option>
                                                </select>
                                            </td>
                                        </tr>

                                        <tr id="trAccessory">
                                            <td>Accessory</td>
                                            <td>
                                                <div id="DDLAccessory" />
                                            </td>

                                            <td>Type</td>
                                            <td>
                                                <div id="DDLType" />

                                            </td>
                                        </tr>
                                    </table>
                                </fieldset>
                            </td>
                        </tr>
                        <tr id="trGroup">
                            <td>
                                <fieldset>
                                    <legend id="Legend8">Group</legend>
                                    <table width="100%" id="trGroupProd">
                                        <tr>
                                            <td class="HeadTd" colspan="3" align="center">
                                                <label>
                                                    <input type="checkbox" name="cbField" id="cbCutting" checked="checked" value="Cutting" />Cutting
                                                </label>
                                                <label>
                                                    <input type="checkbox" name="cbField" id="cbSewing" checked="checked" value="Sewing" />Sewing
                                                </label>
                                                <label>
                                                    <input type="checkbox" name="cbField" id="cbWashing" checked="checked" value="Washing" />Washing
                                                </label>
                                                <label>
                                                    <input type="checkbox" name="cbField" id="cbPacking" checked="checked" value="Packing" />Packing
                                                </label>
                                                <label>
                                                    <input type="checkbox" name="cbField" id="cbFinishing" checked="checked" value="Finishing" />Finishing
                                                </label>
                                            </td>
                                        </tr>
                                    </table>
                                    <table width="100%" id="trGroupSupplier">
                                        <tr>
                                            <td class="HeadTd" colspan="3" align="center">
                                                <label>
                                                    <input type="checkbox" name="cbField" id="cbSupplier" value="Supplier" />SUPPLIER
                                                </label>
                                            </td>
                                        </tr>
                                    </table>
                                </fieldset>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <%--      <fieldset>
                                    <legend id="Legend8">Sorting</legend>
                                    <table width="100%">
                                        <tr>
                                            <td class="HeadTd" colspan="3" align="center">
                                                <label>
                                                    <input type="radio" id="RdReqNO" name="rdSorting" value="1" />Order Qty
                                                </label>
                                                <label>
                                                    <input type="radio" id="RdReqDate" name="rdSorting" checked="checked" value="2" />Shipped Qty
                                                </label>
                                                <label>
                                                    <input type="radio" id="RdBuyer" name="rdSorting" value="3" />Buyer
                                                </label>
                                                <label>
                                                    <input type="radio" id="RdStyle" name="rdSorting" value="4" />Style
                                                </label>
                                                <label>
                                                    <input type="radio" id="RdItem" name="rdSorting" value="5" />Item
                                                </label>


                                            </td>

                                        </tr>
                                    </table>
                                </fieldset>--%>
                            </td>
                        </tr>
                    </table>
                </div>

            </td>
        </tr>
        <tr>
            <td>
                <iframe id="iframe" style="height: 600px; min-width: 850px; max-width: 1200px; width: 100%;"></iframe>

                <div style="height: 550px; min-width: 850px; max-width: 1200px; width: 100%;overflow-x:auto">
                    <div id="dv_Report">
                    </div>
                    <div id="dv_ReportPrint" style="display: none;">
                    </div>
                </div>
            </td>
        </tr>
    </table>

    <div id="DivEditOrderReport" style="display: none; max-width: 1250px;">
        <div style="height: 33px">
            <input type="button" value="Save" id="BtnSave" class="btnNew" style="float: right" />
        </div>
        <table id="OrderReportSummery"></table>
        <div id="Pagging"></div>
    </div>


    <div id="wait">
        <div>
            <br />
            <br />

            <img src='/images/updateProgress.gif' alt="Wait" />
            <br />
            Please Wait While Loading Data ...
        </div>
    </div>
</asp:Content>

