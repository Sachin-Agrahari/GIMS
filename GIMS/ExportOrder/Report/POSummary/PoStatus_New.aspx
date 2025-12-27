<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_Report_POSummary_PoStatus_New" Codebehind="PoStatus_New.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="../../../JS/POSummary/PO_Status_New.js"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.lob.js"></script>
<%--    <script src="../../../JS/API/Party_Js_IGCombo.js"></script>
    <script src="../../../JS/API/Style_Js_IGCombo.js"></script>
    <script src="../../../JS/API/ExportOrder_IGCombo.js"></script>--%>


    <script src="../../../JS/CommnUserControl/jquery.dataTables.min.js"></script>
    <script src="../../../JS/CommnUserControl/jquery.dataTables.min.js"></script>
    <style>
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
            border: 1px solid gray;
            width: 136px;
            height: 23px;
            text-align: center;
            border-radius: 5px;
        }

        .CTable {
            width: 135px;
            height: 100%;
            font: normal 11px Arial, Helvetica, sans-serif;
            border-collapse: collapse;
            border: thin;
        }

            .CTable td:nth-child(1) {
                text-align: right;
                width: 50px;
                padding-right: 5px;
                border-bottom: 1px solid black;
                border-top: 1px solid white;
                border-left: 1px solid white;
                border-right: 1px solid black;
            }

            .CTable td:nth-child(2) {
                padding-left: 5px;
                text-align: right;
                border-bottom: 1px solid black;
                border-top: 1px solid white;
                border-left: none;
                border-right: 1px solid white;
            }

    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <table style="width: 1150px;">
        <tr>
            <td>
                <table style="width: 90%;">


                    <tr id="TRStyleDetail">
                        <td class="Heading">Buyer</td>
                        <td>
                            <%--    <select id="DDLBuyer"></select>--%>
                            <div id="DDLBuyer"></div>
                        </td>
                        <td class="Heading">Style</td>
                        <td>
                            <input type="text" id="DDLStyle" />
                            <%--     <div id="DDLStyle"></div>--%>

                            <%--  <select id="DDLStyle" style="display:none"></select>--%>
                        </td>
                        <td class="Heading">Key Number</td>
                        <td>
                            <div id="DDLKeyNumber"></div>
                            <%--   <select id="DDLKeyNumber"></select>--%>
                        </td>
                        <td>
                            <input type="button" id="BtnShow" class="btnNew" value="Show" />
                            <input type="button" id="BtnPrint" class="btnNew" value="Print" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>

        <tr>
            <td>
                <div id="DvReqSummary" style="height: 600px; min-width: 850px; max-width: 1200px; width: 100%;"></div>
                  <div id="DvReqSummaryPrint" style="height: 600px; min-width: 850px; max-width: 1200px; width: 100%;display:none"></div>
            </td>
        </tr>
    </table>




</asp:Content>

