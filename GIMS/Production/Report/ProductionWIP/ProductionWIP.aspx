<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Report_ProductionWIP" Codebehind="ProductionWIP.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="../../../JS/CommnUserControl/jquery-1.12.4.js" type="text/javascript"></script>
    <script type="text/javascript">
        var Jk = $.noConflict(true);
    </script>

    <script src="/JS/ProductionWIP_JS/ProductionWIP-2.3.js"  type="text/javascript"></script>

    <link href="/css/LeftOver/LeftOver.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery.dataTables.min.js" type="text/javascript"></script>
    <link href="../../../css/jquery.dataTables.min.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>

    <script type="text/javascript">
        var J = $.noConflict(true);
    </script>


    <script type="text/javascript">
        function printDiv(elementId) {
            var a = document.getElementById('printing-css').value;
            var b = document.getElementById(elementId).innerHTML;
            window.frames["print_frame"].document.write('<html moznomarginboxes mozdisallowselectionprint><head><style>@media print {div { page-break-inside: avoid;} @page{margin:.9cm;} body{margin:0;}}</style></head><body><center>');
            window.frames["print_frame"].document.write('</body></html>');
            window.frames["print_frame"].document.body.innerHTML = b;
            window.frames["print_frame"].window.focus();
            window.frames["print_frame"].window.print();
        }
    </script>

    <style type="text/css">
        #TblMain td {
            word-wrap: break-word;
        }

        .txtgrid {
            border: 1px solid #808080;
            width: 50px;
            text-align: center;
        }

        .headerGrid {
            float: left;
            font-size: 10px;
        }

        .headerGridtxt {
            font-size: 10px;
        }

        .auto-style1 {
            width: 268435456px;
        }

        .HighLightBtn {
            font-family: Arial;
            font-weight: bold;
            /*color: #ff0000;*/
            text-align: center;
            width: 70px;
            height: 30px;
            cursor: pointer;
            background: red;
            color: white;
        }

        ::-moz-placeholder { /* Firefox 19+ */
            color: black;
            opacity: 1;
        }

        :-moz-placeholder { /* Firefox 4 - 18 */
            color: black;
            opacity: 1;
        }

        input {
            color: black;
            opacity: 1;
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
    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HGroupCompcode" />
    <input type="hidden" id="HUserProfile" />
    <input type="hidden" id="HLoginName" />
    <input type="hidden" id="HAllStyle" value="0" />
    <input type="hidden" id="HReportType" value="0" />

    <label class="header"></label>
    <table style="">
        <tr>
            <td colspan="11" style="font-family: Calibri; font-size: 21px; font-weight: bold"><label id="lblRptHead"> Production WIP Report</label></td>
        </tr>
        <tr>

            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;">Premises</td>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;">
                <label class="RptType">Status</label>
            </td>
            <td style="text-align: center; font-family: Calibri; font-weight: bold; font-size: 13px; text-align: left">

                <input type="radio" id="RdDelDate" name="DelExfactory" value="0" checked="checked" style="display: none;" />
                <label id="LblDelDate">From Date </label>

                <input type="radio" id="RdEx-factDate" name="DelExfactory" style="display: none;" value="1" />
                <label id="LblExDate">&nbsp;&nbsp;&nbsp; To Date  </label>
                <label id="LblasOn" style="display: none;">as on </label>

            </td>
            <%--   <td style="text-align: center; font-family: Calibri; font-weight: bold; font-size: 13px; text-align: left"></td>--%>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;">
                <label class="RptType">Buyer</label>
            </td>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;">
                <label class="RptType">Merchant</label>
            </td>

            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;">
                <label class="RptType">Brand</label>
            </td>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;">
                <label class="RptType">Style</label>
            </td>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;">
                <label class="RptType">Key Number</label>
            </td>
            <td></td>
            <td>&nbsp;</td>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;"></td>
        </tr>
        <tr>
            <td style="text-align: left; font-family: Calibri;">
                <%--   <select id="DDLPremises" style="width: 137px; height: 22px; border: 1px solid #D1C7AC; font-size: 12px; font-size: 12px;">
                    <option></option>
                </select>
                <input type="text" id="TxtPremises" style="display: none" readonly="readonly" />--%>
                <div id="DivPremises">
                    <div class="select-editable" style="width: 136px; border-radius: 3px;">
                        <select id="DDLpcom" style="width: 137px; border: 1px solid #D1C7AC; font-size: 12px; font-size: 12px;">
                            <option style="display: none"></option>
                        </select>
                        <input type="text" id="TxtPremises" style="position: absolute; width: 116px; height: 18px;" readonly="readonly" />
                    </div>
                    <div id="DDL_Premise" class="Typemultiselect" style="background-color: white; width: auto; height: 250px; margin-top: 0px; z-index: 9990; position: absolute; display: none; border: 1px solid #C5C5E3;">
                        <div id="DDLPremises" style="width: 150px; max-width: 200px; height: 250px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px; background-color: white;">
                            <input type="checkbox" id="PremisesSelAll" class="txtPremises" />
                            Select All<br />
                        </div>
                    </div>
                </div>
            </td>
            <td align="left">
                <label class="RptType">
                    <select id="DDLShippedStatus" class="DropDown" style="width: 80px; height: 22px;">                        
                        <option value="0" selected="selected">UnShipped(Style)</option>                       
                        <option value="4" >UnShipped(Ex-Fact)</option>
                        <option value="6" >UnShipped</option>
                        <option value="1">Shipped </option>
                        <option value="5">Both </option>
                    </select>
                </label>
            </td>
            <td style="text-align: left;">
                <input type="text" id="Txt_DateFrom" class="DateTextBox" style="width: 65px; height: 19px" />
                <input type="text" id="Txt_DateTo" class="DateTextBox" style="width: 65px; height: 19px;" />
            </td>
            <%--    <td style="text-align: left;">
               
            </td>--%>
            <td style="text-align: left;">
                <label class="RptType">
                    <div id="DivBuyer">
                        <div class="select-editable" style="width: 135px; border-radius: 3px;">
                            <select id="DDLBuy" style="width: 136px; border: 1px solid #D1C7AC; font-size: 12px; font-size: 12px;">
                                <option style="display: none"></option>
                            </select>
                            <input type="text" id="TxtBuyer" style="position: absolute; width: 116px; height: 20px;" readonly="readonly" placeholder="-Select-" />
                        </div>
                        <div id="DDL_Buyer" class="Typemultiselect" style="background-color: white; width: auto; height: auto; margin-top: 0px; z-index: 9990; position: absolute; display: none; border: 1px solid #C5C5E3;">
                            <div id="DDLBuyer" style="min-width: 150px; max-width: 200px; max-height: 250px; min-height: 200px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px; background-color: white;">
                                <input type="checkbox" id="BuyerSelAll" class="txtPremises" />
                                Select All
                            </div>
                        </div>
                    </div>
                </label>
            </td>
            <td style="text-align: left;">
                <label class="RptType">
                    <select id="DDLMerchant" class="DropDown" style="height: 23px">
                        <option value="0">-Select-</option>
                    </select>
                </label>
            </td>
            <td style="text-align: left;">
                <label class="RptType">
                    <select id="DDLBrand" class="DropDown" style="height: 23px">
                        <option value="0">-Select-</option>
                    </select>
                </label>
            </td>
            <td style="text-align: left;">
                <label class="RptType">
                    <div id="DivStyle">
                        <div class="select-editable" style="width: 135px; border-radius: 3px;">
                            <select id="DDLSt" style="width: 136px; border: 1px solid #D1C7AC; font-size: 12px; font-size: 12px;">
                                <option style="display: none"></option>
                            </select>
                            <input type="text" id="TxtStyle" style="position: absolute; width: 116px; height: 20px;" readonly="readonly" placeholder="-Select-" />
                        </div>
                        <div id="DDL_Style" class="Typemultiselect" style="background-color: white; width: auto; height: auto; margin-top: 0px; z-index: 9990; position: absolute; display: none; border: 1px solid #C5C5E3;">
                            <div id="DDLStyle" style="min-width: 150px; max-width: 200px; max-height: 250px; min-height: 200px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px; background-color: white;">
                                <input type="checkbox" id="StyleSelAll" class="txtPremises" />
                                Select All
                            </div>
                        </div>
                    </div>
                </label>
                <%-- <input type="text" id="TxtStyleNo" class="TextBoxStyle" title="Enter or select  Style" placeholder="-Select-" />
                <select id="DDLStyle" class="selectstyle" style="width: 124px; height: 23px; border: 1px solid #D1C7AC" onchange="Stylechange(this)" name="DDLStyle">
                    <option value="0">-Select-</option>
                </select>--%>
            </td>
            <td style="text-align: left;">
                <label class="RptType">
                    <input type="text" id="TxtKeyNo" style="width: 84px" class="TextBoxKey" title="Enter or select  keyNumber" placeholder="-Select-" />
                    <select id="DDLKey_Number" class="selectstyle" style="width: 106px; height: 23px; border: 1px solid #D1C7AC" onchange="KeyChange(this)" name="DDLKeyNumber">
                        <option value="0">-Select-</option>
                    </select>
                </label>
            </td>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;">
                <label class="RptType" id="lblPO" >
                    <span style="display: none">
                        <input type="radio" value="1" id="RdSummery" name="OrderReport" checked="checked" onclick="CheckOrderReport(this)" />
                        Summary<input type="radio" value="2" id="RdDetails" name="OrderReport" onclick="CheckOrderReport(this)" />
                        Details
                    </span>
                  
                </label>
            </td>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;">
                <select id="ddlRportType" >
                    <option value="A" >Part A</option>
                    <option value="B" >Part B</option>
                    <option value="All" selected  >Both</option>
                </select>

            </td>
            <td>
                <input type="button" value="Execute" id="BtnExecute" class="btn" />
                <input type="button" value="Export" id="BtnExport" class="btn" />
                <input type="button" value="Print" id="btnPrint" class="btn" /><%--onclick="printDiv('print-area-2')" --%>
                <%--         <input type="button" value="Edit" id="BtnEdit" class="btn" style="display: none" />--%>
            </td>
        </tr>
        <tr>
            <td style="text-align: left; font-family: Calibri;">
                &nbsp;</td>
            <td align="left">
                &nbsp;</td>
            <td style="text-align: left;">
                &nbsp;</td>
            <td style="text-align: left;">
                &nbsp;</td>
            <td style="text-align: left;">
                &nbsp;</td>
            <td style="text-align: left;">
                &nbsp;</td>
       
            <td style="text-align: left;" colspan="5">
                
                <input id="ChkpoWise" type="checkbox" />
                 PO Wise
                
                <input id="ChkRateAvgWise" type="checkbox" />
                 With Rate/Avg

                <input id="ChkpoSummary" type="checkbox" />
                 PO Summary

                <input id="ChkProductionSummary" type="checkbox" />
                 Production Summary

            </td>
       
        </tr>
        <tr>

            <td style="width: 1200px;" align="center" colspan="11">


                <div id="print-area-2" style="width: 1200px; height: 400px; border: none;">
                </div>
                <div id="DvPrint" style="display: none">
                </div>

            </td>

        </tr>
    </table>

    <div id="DivEditOrderReport" style="display: none">
        <div style="height: 33px">
            <input type="button" value="Save" id="BtnSave" class="btn" style="float: right" />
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

