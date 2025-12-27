<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Entry_ThreadCalculation_Default" Codebehind="Default.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="/css/OperationBreak_css/OperationBreak.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>

    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js" type="text/javascript"></script>

    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js" type="text/javascript"></script>


    <script src="/JS/Thread_Calculation_js/ThreadCalculation-3.4.js" type="text/javascript"></script>
        

    <style type="text/css" >
        .ui-jqgrid .ui-jqgrid-htable th div {
            height: 37px !important;
        }

        .jqx-listitem-state-normal {
            font-size: 11px;
            font-family: Times New Roman;
        }

        .jqx-combobox-input {
            font-size: 11px;
            font-family: Times New Roman;
        }

        /*.jqx-combobox-input:focus {
            text-align: left;
            resize: none;
            text-transform: uppercase;
            border: 1px solid gray;
            border-radius: 5px;
            height: 200px !important;
            width: 400px !important;
            position: absolute;
            z-index: 110;
            margin-left: calc(5% - 410px);
            -webkit-animation: fadeIn 1s;
            animation: fadeIn 1s;
            font-size: 11px;
            padding-left: 0px;
        }*/
        .auto-style1 {
            height: 238px;
        }

        .auto-style8 {
            height: 24px;
        }

        .auto-style13 {
            height: 35px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <input type="hidden" id="HOPID" value="0" />

    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HType" />
    <input type="hidden" id="HTASrno" />
    <input type="hidden" id="HUName" />
    <input type="hidden" id="HDelete" />
    <input type="hidden" id="HBuyer" value="0" />
    <input type="hidden" id="HStyle" />
    <input type="hidden" id="HKey_Number" />
    <input type="hidden" id="HGarment" />
    <input type="hidden" id="HCopyFlag" value="0" />
    <input type="hidden" id="HOBStage" />

    <input type="hidden" id="HSelectedStyle" />

    <div id="jqxComboBox" class="jqxOperation"></div>
    <div id="jqxComboBox1" class="jqxOperation"></div>

    <table style="box-shadow: 1px 1px 5px #CCC; border-radius: 2px; border: 1px solid #CCC; width: 1150px;" class="auto-style1">
        <tr>
            <td colspan="2" class="auto-style13">
                <div>
                    <label class="lblOprtionBreak" style="font-size: 18px">THREAD CALCULATION</label>
                </div>
            </td>
            <td colspan="8" align="right" class="auto-style13">
                <input type="button" id="btnCopy" style="height: 30px" class="ButtonNormal" value="Copy" />
                <input type="button" id="btnRefresh" style="height: 30px" class="ButtonNormal" value="Refresh" />
                <input type="button" id="btnSave" class="ButtonNormal" value="Save" style="height: 30px" />
                <input type="button" id="btnUpdate" style="display: none; height: 30px" class="ButtonNormal" value="Update" />
                <input type="button" id="btnDel" style="display: none; height: 30px" class="ButtonNormal" value="Delete" />
                <input type="button" id="btnPrint" style="height: 30px" class="ButtonNormal" value="Print" />

            </td>
        </tr>
        <tr>
            <td class="auto-style13">
                <label class="lblOprtionBreak">Buyer</label></td>
            <td class="auto-style13">
                <label class="custom-select"></label>
                <%--      <select id="DDLBuyer" disabled="disabled" style="width: 129px;"></select>--%>
                <div id="DDLBuyer"></div>

            </td>
            <td class="auto-style13">
                <label class="lblOprtionBreak">Style No.</label></td>
            <td class="auto-style13">
                <div id="DDLStyle"></div>

            </td>

            <td class="auto-style13">
                <label class="lblOprtionBreak">Key Number</label></td>
            <td class="auto-style13">
                <div id="DDLKeyNo"></div>
            </td>

            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td></td>

        </tr>

        <tr>

            <td class="auto-style13">
                <label class="lblOprtionBreak">Sample Stage</label></td>
            <td class="auto-style13">
                <div id="DDLSampleStage"></div>
                <%--         <select id="DDLSampleStage" class="DDLOp" disabled="disabled" name="D1" style="width: 129px;">
                        <option value=" "> </option>
                        <option value="INITIAL SAMPLE">INITIAL SAMPLE</option>
                        <option value="1st Fit">1st Fit</option>
                        <option value="2nd Fit">2nd Fit</option>
                        <option value="P.P .Sample">P.P .Sample</option>
                        <option value="Geen Tag">Geen Tag</option>
                    </select>--%>
               
            </td>
            <td class="auto-style13">
                <label class="lblOprtionBreak">Sample Size</label></td>
            <td class="auto-style13">

                <div id="DDLSampleSize" class="DDLOp" name="D1" style="width: 50px;">
                </div>

            </td>
            <td class="auto-style13">

                <label class="lblOprtionBreak">Thread Type</label>

                <label class="lblOprtionBreak" style="display: none;">Prepared By</label>
            </td>
            <td class="auto-style13">

                <div id="DDLThreadType">
                </div>

                <input type="text" disabled="disabled" class="txtOp" id="txtPreparedBy" readonly="readonly" style="width: 90px; display: none;" />
            </td>

            <td>
                <label class="lblOprtionBreak">For Style</label></td>
            <td>
                <div id="DDLForStyle"></div>
            </td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td></td>

        </tr>

        <tr>
            <%-- <td>
                <label class="lblOprtionBreak"></label>
            </td>--%>
            <td>&nbsp;</td>
            <td></td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td></td>
            <td>
                <input type="button" id="btnAddnewRow" style="width: 94px; display: none" class="ButtonNormal" value="Add New Row" /></td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td colspan="10" class="auto-style8">
                <div style="width: 100%; background-color: aliceblue;">
                    <table id="GThreadCal"></table>
                    <div id="Pagging"></div>
                </div>
            </td>
        </tr>
    </table>
    <div id="DivDite" style="display: none;">
        <table align="center">
            <tr>
                <td colspan="3">Are You Sure Delete ! </td>
            </tr>
            <tr>
                <td>

                    <input id="btnYES" style="float: right; display: none" class="ButtonNormal" onclick="BtnYES()" value="YES" type="button">
                    <input id="btnPerYES" style="float: right; display: none" class="ButtonNormal" onclick="BtnPerYES()" value="YES" type="button">
                </td>
                <td></td>
                <td>
                    <input id="btnNo" style="float: right" class="ButtonNormal" onclick="BtnNo()" value="No" type="button">
                </td>
            </tr>
        </table>
    </div>
    <div id="Dvconfirmdialog">
        <label id="Lblmsg"></label>
    </div>

    <div id="DailogCopy" style="display: none;">
        <table style="width: 275px;">
            <tr>
                <td style="font-family: Calibri; font-weight: bold; font-size: 12px;">Buyer</td>
                <td>
                    <div id="DDLCopyBuyer"></div>
                </td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-weight: bold; font-size: 12px;">Style</td>
                <td>
                    <div id="DivCopyStyle"></div>
                </td>
            </tr>

            <tr>
                <td style="font-family: Calibri; font-weight: bold; font-size: 12px;">Key#</td>
                <td>
                    <div id="DDLCopyKeyNo"></div>
                </td>
            </tr>

            <tr>
                <td style="font-family: Calibri; font-weight: bold; font-size: 12px;">Sample Stage</td>
                <td>
                    <div id="DDLCopySampleStage"></div>
                </td>
            </tr>


            <tr>
                <td style="font-family: Calibri; font-weight: bold; font-size: 12px;">Size </td>
                <td>
                    <div id="DDLCopySize"></div>
                </td>
            </tr>

            <tr>
                <td style="font-family: Calibri; font-weight: bold; font-size: 12px;">Thread Type </td>
                <td>
                    <div id="DDLCopyThreadType"></div>
                </td>
            </tr>

            <tr>
                <td style="font-family: Calibri; font-weight: bold; font-size: 12px;" colspan="2" align="center">
                    <input type="button" id="btnCopyItems" value="Copy" class="ButtonNormal" />
                </td>
            </tr>

        </table>
    </div>

</asp:Content>

