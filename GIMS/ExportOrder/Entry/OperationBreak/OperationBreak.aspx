<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Entry_OperationBreak_OperationBreak" Codebehind="OperationBreak.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="/css/OperationBreak_css/OperationBreak.css" rel="stylesheet" />
    <script type="text/javascript" src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script type="text/javascript" src="/JS/OperationBreak_js/OperationBreak-3.5.js"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script type="text/javascript" src="/JS/CommnUserControl/jquery.jqGrid.src.js"></script>

    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script> 
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxmenu.js"></script>

    <style>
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

            .hoveredLi:hover {
                background-color: rgb(0, 0, 0);
                color: white;
                list-style: none;
              
                border-radius: 4px;
                font-weight: 600;
            }


               .active {
                background-color: rgb(0, 0, 0);
                color: white;
                list-style: none;
                padding: 2px 4px;
                border-radius: 4px;
                font-weight: 600;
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

    <div id="jqxComboBox" class="jqxOperation"></div>
    <div id="jqxComboBox1" class="jqxOperation"></div>

    <table style="box-shadow: 1px 1px 5px #CCC; border-radius: 2px; border: 1px solid #CCC; height: 100%">
        <tr>
            <td colspan="3">
                <div>
                    <label class="lblOprtionBreak" style="font-size: 18px">Operation Break Down</label>
                </div>
            </td>
            <td colspan="5" align="right">

                <input type="button" id="btnADD" class="ButtonNormal" value="Add" style="height: 30px" />
                <input type="button" id="BtnCopy" class="ButtonNormal" value="Copy" style="height: 30px" />
                <input type="button" id="btnEDIT" class="ButtonNormal" value="Modify" style="height: 30px" />
                <input type="button" id="btnSave" class="ButtonNormal" value="Save" style="height: 30px" />
                <input type="button" id="btnUpdate" style="display: none; height: 30px" class="ButtonNormal" value="Update" />
                <input type="button" id="btnDel" style="display: none; height: 30px" class="ButtonNormal" value="Delete" />
                <input type="button" id="btnPrint" style="display: none; height: 30px" class="ButtonNormal" value="Print" />
                <input type="button" id="btnRepresh" style="height: 30px" class="ButtonNormal" value="Refresh" />

            </td>
            <td rowspan="5" style="width: 243px; vertical-align: top">
                <div style="width: 100%; height: 142px; background-color: aliceblue;">
                    <table id="GridPrintColor">
                    </table>
                    <div id="GridPrintColorPaggi"></div>
                </div>
            </td>
        </tr>
        <tr>
            <td>
                <label class="lblOprtionBreak">Buyer</label>
            </td>
            <td>
                <label class="custom-select">
                    <select id="DDLBuyer" disabled="disabled" style="width: 129px;"></select>
                </label>
            </td>
            <td>
                <label class="lblOprtionBreak">SMV</label></td>
            <td>
                <input type="text" disabled="disabled" class="txtOp" id="txtsmv" readonly="readonly" style="width: 90px; text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" />
            </td>
            <td>
                <label class="lblOprtionBreak">Daily Target</label></td>
            <td>
                <input type="text" disabled="disabled" class="txtOp" id="txtDailyTarget" readonly="readonly" style="width: 110px; text-align: right" /></td>
            <td>
                <label class="lblOprtionBreak">Per Min Cost</label></td>
            <td>
                <input type="text" disabled="disabled" class="txtOp" maxlength="4" id="txtPerMinCost" style="width: 90px; text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" /></td>

        </tr>
        <tr>
            <td>
                <label class="lblOprtionBreak">Style NO</label>
            </td>
            <td>
                <label class="custom-select">
                    <select id="DDLStyle" disabled="disabled" style="width: 129px;"></select>
                </label>
                `                  
            </td>
            <td>
                <label class="lblOprtionBreak">Eff.%</label></td>
            <td>
                <input type="text" disabled="disabled" maxlength="3" class="txtOp" id="txtEff" style="width: 90px; text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" />
            </td>
            <td>
                <label class="lblOprtionBreak">Target /HR</label></td>
            <td>
                <input type="text" disabled="disabled" class="txtOp" id="txtTargethr" readonly="readonly" style="width: 110px; text-align: right" /></td>
            <td>
                <label class="lblOprtionBreak">Target Eff %</label></td>
            <td>
                <input type="text" disabled="disabled" class="txtOp" id="txtTargetEff" maxlength="4" style="width: 90px; text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" /></td>

        </tr>
        <tr>
            <td>
                <label class="lblOprtionBreak">Garment</label>
            </td>
            <td>
                <label class="custom-select">
                    <select id="DDLGarment" disabled="disabled" style="width: 129px;"></select>
                </label>

            </td>
            <td>
                <label class="lblOprtionBreak">Factory</label></td>
            <td>
                <input type="text" disabled="disabled" class="txtOp" id="txtFactory" readonly="readonly" style="width: 90px;" />
            </td>
            <td>
                <label class="lblOprtionBreak">No Of M/C</label></td>
            <td>
                <input type="text" disabled="disabled" class="txtOp" maxlength="2" id="txtNoOfMC" style="width: 110px; text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" /></td>
            <td>
                <label class="lblOprtionBreak">Target Cost</label></td>
            <td>
                <input type="text" disabled="disabled" class="txtOp" id="txtTargetCost" readonly="readonly" style="width: 90px; text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" /></td>

        </tr>
        <tr>
            <td>
                <label class="lblOprtionBreak">OB Stage</label></td>
            <td>
                <label class="custom-select">
                    <select disabled="disabled" id="DDLOBStage" style="width: 129px;" class="DDLOp" name="D1">
                        <option value=""></option>
                        <option value="FIT SAMPLE">FIT SAMPLE</option>
                        <option value="INITIAL SAMPLE">INITIAL SAMPLE</option>
                        <option value="PP SAMPLE">PP SAMPLE</option>
                        <option value="TECK PACK">TECK PACK</option>
                    </select>
                </label>

            </td>
            <td>
                <label class="lblOprtionBreak">Prepared By</label></td>
            <td>
                <input type="text" disabled="disabled" class="txtOp" id="txtPreparedBy" readonly="readonly" style="width: 90px;" />
            </td>
            <td>
                <label class="lblOprtionBreak">No. OF Helper</label></td>
            <td>
                <input type="text" disabled="disabled" class="txtOp" id="txtNOHelper" readonly="readonly" style="width: 110px; text-align: right" /></td>
            <td>
                <label class="lblOprtionBreak">Target Cost Given To Merchant  </label>
            </td>
            <td>
                <input type="text" disabled="disabled" maxlength="5" class="txtOp" id="txtTargetCostToMer" style="width: 90px; text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" /></td>

        </tr>
        <tr>
            <td>
                <label class="lblOprtionBreak">Entry Date </label>
            </td>
            <td>
                <input type="text" disabled="disabled" class="txtOp" id="txtEntryDate" readonly="readonly" style="width: 125px;" /></td>
            <td>
                <label class="lblOprtionBreak">No. Of Hours</label></td>
            <td>
                <input type="text" disabled="disabled" class="txtOp" id="txtNOofhrs" onkeypress="return restrictInput(this, event, integerOnly);" style="width: 90px; text-align: right" />
            </td>
            <td>
                <label class="lblOprtionBreak">Planned Minutes</label></td>
            <td>
                <input type="text" disabled="disabled" class="txtOp" id="txtPlannedMinutes" readonly="readonly" style="width: 110px; text-align: right" /></td>
            <td></td>
            <td></td>
            <td>
                <input type="text" disabled="disabled" id="txtTotal" readonly="readonly" style="width: 100px; border: 1px solid #dfeffc; float: right; text-align: right" /><label class="lblOprtionBreak" style="float: right; padding-right: 9px;">Total</label></td>
        </tr>
        <tr>
            <%-- <td>
                <label class="lblOprtionBreak"></label>
            </td>--%>
            <td colspan="2">
                <input type="button" id="btnProcesflow" style="width: 128px" class="ButtonNormal" value="Process Flow" />
                <div id="DivProcessflow" style="display: none;" align="center">
                    <table>
                        <tr>
                            <td>
                                <label class="lblOprtionBreak">Buyer:</label></td>
                            <td colspan="2">
                                <label class="lblOprtionBreak" id="lblBuyer"></label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <label class="lblOprtionBreak">Style No:</label></td>
                            <td style="width: 164px;">
                                <label class="lblOprtionBreak" id="lblStyleno"></label>
                            </td>
                            <td>
                                <label>
                                    <input type="checkbox" id="ProcessFinal" />
                                    Process Final</label>
                                <input type="button" id="btnprocddnew" style="float: right; width: 102px;" class="ButtonNormal" value="Add New Row" /></td>
                        </tr>
                        <tr>
                            <td colspan="3" style="color: red">Note: Enter Target Cost For Prodcution (Don't Enter Actual taken From Buyer)</td>
                        </tr>
                        <tr>
                            <td colspan="3">
                                <table id="ProcessFlow"></table>
                                <div id="DivProcess"></div>
                            </td>
                        </tr>
                    </table>

                </div>
            </td>
            <td>
                <label class="lblOprtionBreak"></label>
            </td>
            <td>

                <label class="lblOprtionBreak">
                    <input type="checkbox" id="chkobcompleted" value="Y" />
                    OB Complete</label>
            </td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td></td>
            <td>
                <input type="button" id="btnAddnewRow" style="width: 94px; display: none" class="ButtonNormal" value="Add New Row" /></td>
            <td>
                <input type="button" id="btnViewSktch" style="width: 242px" class="ButtonNormal" value="View Sktch / Garments Pic" /></td>
        </tr>
        <tr>
            <td colspan="9">
                <div style="width: 100%; background-color: aliceblue;">
                    <table id="OparationBreak"></table>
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
        <table>
            <tr>
                <td style="font-family: Calibri; font-weight: bold; font-size: 12px;">Buyer</td>
                <td>
                    <div id="DivBuyer"></div>
                </td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-weight: bold; font-size: 12px;">Style</td>
                <td>
                    <div id="DivStyle"></div>
                </td>
            </tr>

            <tr>
                <td style="font-family: Calibri; font-weight: bold; font-size: 12px;">Garment</td>
                <td>
                    <div id="DivGarment"></div>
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

