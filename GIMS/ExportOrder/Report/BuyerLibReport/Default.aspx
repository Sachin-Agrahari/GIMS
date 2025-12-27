<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Report_BuyerLibReport_Default" Codebehind="Default.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="/JS/BuyerLIB/BuyerLIB-1.4.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js" type="text/javascript"></script>
    <link href="/css/jquery.dataTables.min.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery.dataTables.min.js" type="text/javascript"></script>

    <style type="text/css">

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
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input id="hdMatType" type="hidden" />
    <input id="hdReportType" type="hidden" />
    <input id="hdLib_Type" type="hidden" />
    <input id="hdKeyno" type="hidden" />
    <div style="width: 1250px;">
        <table>
            <tr>
                <td>
                    <table style="width: 100%;">
                        <tr>
                            <td class="Heading" style="width: 60px;">Premises</td>
                            <td style="width: 150px;">
                                <select id="DDLPremises"></select>
                            </td>
                            <td class="Heading" style="width: 40px;">Date</td>
                            <td>
                                <input type="text" id="txtdate" style="width: 80px;" class="txtDate" />
                            </td>
                            <td id="Td1" class="Heading">To Date</td>
                            <td id="Td2">
                                <input type="text" id="txtTodate" style="text-align: left; width: 80px;" class="txtDate" />
                            </td>
                            <td id="Td3" class="Heading"></td>
                            <td id="Td4"></td>
                            <td colspan="2">
                                <input type="button" id="BtnPrint" class="btnNew" value="Print" style="float: right;" />
                                <input type="button" id="BtnExport" class="btnNew" value="Export" style="float: right; display: none;" />
                                <input type="button" id="BtnShow" class="btnNew" value="Show" style="float: right;" />
                            </td>
                        </tr>
                        <tr id="TRStyleDetail">
                            <td class="Heading">Buyer</td>
                            <td>
                                <select id="DDLBuyer"></select>
                            </td>
                            <td class="Heading">Style</td>
                            <td>
                                <select id="DDLStyle"></select>
                            </td>
                            <td class="Heading">Key Number</td>
                            <td>
                                <select id="DDLKeyNumber"></select>
                            </td>
                            <td class="Heading" colspan="2">Req. Wise
                                <input id="RDReqWise" name="ReportType" value="1" checked="checked" type="radio" />
                                GRN wise
                                <input id="RDGRNWise" name="ReportType" value="2" type="radio" />
                            </td>

                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    <div id="Dv_Report" style="max-width: 1150px;">
                    </div>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>

