<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_Reports__BuyerOrder_Report_MerchantStatus" CodeBehind="MerchantStatus.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>
    <script src="/JS/BuyerOrder_report/MerchantStatus-1.8.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js" type="text/javascript"></script>

    <style type="text/css">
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
            left: 40%;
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
            width: 80px;
            height: 23px;
            text-align: center;
            border-radius: 5px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <input type="hidden" id="HCompcode" value="0" />
    <table style="width: 1150px;">
        <tr>
            <td>
                <label style="font-family: Calibri; font-size: 18px; font-weight: bold">Merchant Status Report</label>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 100%;">

                    <tr>
                        <td colspan="2" class="Heading">
                            <label>
                                <input type="radio" name="RdGroup" value="Y" />Group Style</label>
                            <label>
                                <input type="radio" name="RdGroup" checked="checked" value="N" />Style Wise</label>
                        </td>
                        <td>
                            <input id="ddl_Status" type="text" />
                        </td>
                        <td>
                            <input id="ddl_Type" type="text" />
                        </td>
                        <td class="Heading">
                            <label>
                                Ex-Factory Date
                                        <input id="ChkData" type="checkbox" /></label>
                        </td>
                        <td colspan="2">
                            <input type="text" id="txtFromDate" class="txtDate" readonly="readonly" />
                            <span style="padding-left: 5px; padding-right: 5px; font-weight: bold">To </span>
                            <input type="text" id="txtToDate" class="txtDate" readonly="readonly" />
                        </td>

                        <td id="Td4" colspan="2">
                            <%-- <input type="button" id="BtnExport" class="btnNew" value="Export" style="float: right;" />--%>
                            
                        </td>
                    </tr>
                    <tr>
                        <td class="Heading">Buyer</td>
                        <td>
                            <input type="text" id="ddl_Buyer" />
                        </td>
                        <td class="Heading">Brand</td>
                        <td>
                            <input type="text" id="ddl_Brand" />
                        </td>
                        <td class="Heading">Prod. Premises</td>
                        <td>
                            <input type="text" id="ddl_ProdPremises" />
                        </td>

                        <td class="Heading">Style</td>
                        <td>
                            <input type="text" id="ddl_Style" />
                        </td>

                    </tr>

                    <tr>

                        <td class="Heading" colspan="2">
                            <label>
                                <input type="checkbox" id="CheckPageEJect" />Page Eject</label>
                            <label>
                                <input type="checkbox" id="CheckPrintColour" />Print Colour</label>
                        </td>
                        <td class="Heading" colspan="2">
                            <label>
                                <input type="radio" name="CheckStyleStatus" checked="checked" value="0" />All</label>
                            <label>
                                <input type="radio" name="CheckStyleStatus" value="1" />Un Shipped</label>
                        </td>
                        <td class="Heading" colspan="2">
                            <label style="display: none">
                                <label>
                                    <input type="radio" name="RdProductionSummary" value="N" checked="checked" />Summary</label>
                                <label>
                                    <input type="radio" name="RdProductionSummary" value="Y" />PO# Wise</label>
                            </label>
                           
                        </td>
                        <td class="Heading" colspan="2" >
                             <input type="button" id="BtnShow" class="btnNew" value="Show" style="float: right;" />
                            <input type="button" id="BtnFabricStatus" class="btnNew" value="Fabric Status" style="float: right; width: 100px;" />
                     
                            <input type="button" id="BtnAccessoryStatus" class="btnNew" value="Accessory Status" style="float: right; width: 110px;" />
                        </td>
                    </tr>

                </table>


            </td>
        </tr>
        <tr>
            <td>
                <iframe id="FrmCrystalReport" style="height: 600px; min-width: 850px; max-width: 1200px; width: 100%;" onload="onMyFrameLoad(this)"></iframe>

            </td>
        </tr>
    </table>



    <div id="wait" style="display: none">
        <div>
            <%-- <img src='/images/Loading.gif' alt="Wait" style="height:90px;width:180px" />      --%>
            <img src="../../../images/updateProgress.gif" />
        </div>
    </div>
</asp:Content>

