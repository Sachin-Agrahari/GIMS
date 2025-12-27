<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="Production_New_Entry_Order_PCS_Rate_Default" Codebehind="Default.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script type="text/javascript" src="/JS/scripts/jquery-1.11.1.min.js"></script>
    <script src="/JS/PCS_Rate/PCS_Rate-2.1.js"></script>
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

    <style type="text/css">
        .Chead {
            font-family: Calibri;
            font-size: 14px;
            font-weight: bold;
            width: 100px;
            padding-left: 10px;
        }

        .Cdate {
            font-family: Calibri;
            font-size: 16px;
            height: 25px;
            width: 146px;
            border: 1px solid gray;
            border-radius: 5px;
            text-align: center;
        }

        .TxtNumeric {
            font-family: Calibri;
            font-size: 12px;
            height: 25px;
            width: 142px;
            border: 1px solid gray;
            border-radius: 5px;
            text-align: right;
            padding-right: 5px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HCompcode" value="" />
    <input type="hidden" id="HTotalStyleQty" value="0" />
    <input type="hidden" id="HMode" value="0" />
    <input type="hidden" id="HUserName" value="" />
    <input type="hidden" id="HEditPer" value="" />

    <input type="hidden" id="HOldOperator_Code" value="0" />
    <input type="hidden" id="HMCHead" value="0" />
    <input type="hidden" id="HOldOperation_Name" value="0" />

    <div>
        <table>
            <tr>
                <td colspan="6" style="text-align: left; font-weight: Bold; font-size: 20px;">
                    <span>Master File for PCS Rate</span>
                </td>
                <td colspan="2" align="right">
                    <input type="button" value="New" class="btnNew" id="BtnNew" />
                    <input type="button" value="Save" class="btnNew" id="BtnSave" />
                    <input type="button" value="Print" class="btnNew" id="BtnPrint" />

                </td>
            </tr>
            <tr>
                <td colspan="8">
                    <hr style="height: 1px; border: none; background-color: gray;" />
                </td>

            </tr>
            <tr>
                <td class="Chead">Date</td>
                <td>
                    <input type="text" id="txtdate" placeholder="Date" class="Cdate" />
                </td>

                <td class="Chead">Line No.</td>
                <td>
                    <div id="DvLineNo"></div>
                </td>

                
                <td class="Chead">Buyer</td>
                <td>
                    <div id="DvBuyer"></div>
                </td>
                <td class="Chead">Style</td>
                <td>
                    <div id="DvStyle"></div>
                </td>
            </tr>
            <tr>
                   <td class="Chead">Operation Name </td>
                <td>
                    <div id="DvOperationName"></div>
                </td>
                <td class="Chead">M/c Head</td>
                <td>
                    <div id="DvMCHead"></div>
                </td>
                <td class="Chead">Operator</td>
                <td>
                    <div id="DvOpCodes"></div>
                </td>            

                <td class="Chead"></td>
                <td></td>
            </tr>

            <tr>
                <td class="Chead">Qty. (
                    <label id="LblQty">0</label>
                    )</td>
                <td>
                    <input type="text" id="TxtQty" value="0" class="TxtNumeric" onkeypress="return restrictInput(this, event, integerOnly);" onkeyup="CheckValidate(this.value);" onclick="select();" />
                </td>

                <td class="Chead">Price </td>
                <td>
                    <input type="text" id="TxtPrice" value="0" class="TxtNumeric" onkeypress="return restrictInput(this, event, integerOnly);" onclick="select();" />
                </td>
                <td class="Chead">Total Amt.</td>
                <td>
                    <input type="text" id="TxtTotalAmt" value="0" class="TxtNumeric" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled" />
                </td>

                <td class="Chead"></td>
                <td></td>
            </tr>

            <tr>
                <td colspan="8">
                    <table id="TblGrid"></table>
                    <div id="DVReport" style="display: none"></div>
                </td>

            </tr>
        </table>

        <div id="DvPrintDialog" style="display: none">
            <table style="width: 100%; font-family: Calibri;">
                <tr>
                    <td>

                        <label style="font-size: 12px; font-weight: bold">
                            <input type="radio" id="RDDetailPrint" value="0" name="ReportType" checked="checked" />
                            Detail</label>
                        <label style="font-size: 12px; font-weight: bold">
                            <input type="radio" id="RDSummaryPrint" value="1" name="ReportType" />Summary
                        </label>
                    </td>
                </tr>
                <tr id="TrMonth" style="display: none">
                    <td align="center">
                        <label style="font-size: 12px; font-weight: bold">From Date:  </label>
                        <input type="text" id="TxtFromDate" class="Cdate" style="width: 80px" />
                        <label style="font-size: 12px; font-weight: bold;">To Date:  </label>
                        <input type="text" id="TxtToDate" class="Cdate" style="width: 80px" />

                    </td>
                </tr>
            </table>
        </div>
    </div>
    <div id="DvConfirm">
        <label id="LblMsg"></label>
    </div>
</asp:Content>

