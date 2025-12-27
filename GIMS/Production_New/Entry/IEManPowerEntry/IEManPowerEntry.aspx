<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_New_Entry_IEManPowerEntry_IEManPowerEntry" CodeBehind="IEManPowerEntry.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link href="/css/IEManPower/IEManPower.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>

    <script src="/JS/IEManPower/IEManPower-11.9.js" type="text/javascript"></script>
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

    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/scripts/jquery-1.11.1.min.js"></script>

    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>


 

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <input id="ApprovePermission" type="hidden" />
    <input id="HCompCode" type="hidden" />
    <input id="HStyle" type="hidden" />
    <input id="HStyleCol" type="hidden" />
    <input id="HQty" type="hidden" />
    <input id="HIE_Hour" type="hidden" />
    <input id="HPads_Hour" type="hidden" />

    <table style="height: 100%;" class="tableshadow">
        <tr>
            <td colspan="2" style="vertical-align: top">
                <table style="float: right; width: 100%" cellspacing="0" cellpadding="0">
                    <tr>
                        <td>
                            <label class="lblmanpower" style="font-size: 16px">Line Wise Manpower Entry..</label></td>
                        <td style="width: 30px"></td>
                        <td>
                            <label class="lblmanpower">Date</label></td>
                        <td>
                            <input type="text" id="txtdate" style="border: 1px solid #949f94; width: 98px; cursor: pointer" readonly="readonly" />

                        </td>
                        <td>
                            <label class="lblmanpower">Shift</label></td>
                        <td>
                            <select id="DDLSHifr" style="border: 1px solid #949f94; width: 146px">
                                <option value="Day">Day</option>
                                <option value="Night">Night</option>
                                <option value="1st Floor">1st Floor</option>
                                <option value="2nd Floor">2nd Floor</option>
                            </select>
                        </td>
                        <td>
                            <label class="lblmanpower">Unit</label></td>
                        <td>
                            <select id="DDLUnit" style="border: 1px solid #949f94; width: 184px">
                            </select></td>
                        <td>
                            <label class="lblmanpower">Department</label></td>
                        <td>
                            <select id="DDLDept" style="border: 1px solid #949f94; width: 231px">
                                <option value="0">-Select-</option>
                            </select>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>

            <td style="vertical-align: top">
                <table id="IEManPower"></table>
                <div id="IEManPowerPagging"></div>
            </td>
            <td style="vertical-align: top">
                <table id="IEManPower2"></table>
                <div id="IEManPowerPagging2"></div>
            </td>
        </tr>
        <tr>
            <td colspan="2" style="vertical-align: top">
                <table style="width: 100%">
                    <tr>
                        <td>
                            <label class="lblmanpower">Remarks</label></td>
                        <td colspan="9">
                            <input type="text" id="Remark" style="border: 1px solid #949f94; width: 100%" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <label class="lblmanpower">Total No. Of Line Including Ideal lines</label></td>
                        <td>
                            <input id="TotalNoLine" type="text" style="border: 1px solid #949f94; width: 60px; text-align: right" />
                        </td>
                        <td colspan="8">
                            <input id="btprodincentive" style="width: 175px; display: none" class="ButtonNormal" value="Prod. Incentive Tagging" type="button" />
                            <input id="btnTFr" style="width: 122px; display: none" class="ButtonNormal" value="Transfer To(FR)" type="button" />
                            <input id="btnPrint" class="ButtonNormal" value="Print" type="button" />
                            <input id="btnApproved" class="ButtonNormal" value="Approved" type="button" style="display: none" />
                            <input id="btnDelete" class="ButtonNormal" value="Delete" type="button" style="display: none" />
                            <input id="btnAddSave" class="ButtonNormal" value="Save" type="button" />
                            <input id="btnRefresh" class="ButtonNormal" value="Refresh" type="button" />

                            <input id="btnAddLineSetting" class="ButtonNormal" value="Add L/S" type="button" />
                            <input id="btnProductionTRF" class="ButtonNormal" value="Production TRF" style="display: none;" type="button" />
                            <input id="btnProduction" class="ButtonNormal" value="Production" style="display: none;" type="button" />
                        </td>

                    </tr>
                </table>
            </td>
        </tr>
    </table>

    <div id="DivMerchant" style="display: none">
        <table>
            <tr>
                <td align="right">


                    <input type="button" id="BtnSaveMerchantCost" value="Save" class="ButtonNormal" />
                    <%--        <input type="button" id="BtnOk" value="Done" style="display:none;" class="ButtonNormal" />
                <input type="button" id="BtnAddnewrow" value="Add New Row" class="ButtonNormal" />--%>
                </td>
            </tr>
            <tr>
                <td>
                    <table id="gv_MerchantCost"></table>
                </td>
            </tr>
        </table>

    </div>

    <div id="DivPlanEntry" style="display: none">
        <table>
            <tr>
                <td align="right">
                    <input type="button" id="BtnSavePlanEntry" value="Save" class="ButtonNormal" />
                    <%--        <input type="button" id="BtnOk" value="Done" style="display:none;" class="ButtonNormal" />
                <input type="button" id="BtnAddnewrow" value="Add New Row" class="ButtonNormal" />--%>
                </td>
            </tr>
            <tr>
                <td>
                    <table id="gv_PlanEntry"></table>
                </td>
            </tr>
        </table>

    </div>

    <div id="DivIEdetails" style="display: none">
        <table>
            <tr>
                <td align="right">
                    <input id="btnSaveLineSetting" class="ButtonNormal" value="Save" style="display: none;" type="button" />
                    <input type="button" id="BtnOk" value="Done" style="display: none;" class="ButtonNormal" /><input type="button" id="BtnAddnewrow" value="Add New Row" class="ButtonNormal" />
                </td>
            </tr>
            <tr>
                <td>
                    <table id="StyleProd"></table>
                </td>
            </tr>
        </table>

    </div>


    <div id="wait">
        <div style="height: 100px; position: absolute; display: none;">
            <br />
            <br />
            <img src="../../../../images/updateProgress.gif" />

            <br />
            Loading...
        </div>
    </div>
      <style type="text/css">
        #jqgh_StyleProd_TarCostGivmerchent {
            height: 44px !important;
        }

        .ui-jqgrid .ui-jqgrid-htable th div {
            height: 38px !important;
            text-align: center;
        }
    </style>
</asp:Content>

