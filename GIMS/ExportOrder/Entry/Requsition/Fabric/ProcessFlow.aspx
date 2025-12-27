<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_Entry_Requsition_Fabric_ProcessFlow" Codebehind="ProcessFlow.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/scripts/jquery-1.11.1.min.js"></script>

    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>

    <script src="/JS/Requision_Js/Fabric_Js/ProcessFlow-1.6.js" type="text/javascript"></script>
    <%--    <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>--%>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <style type="text/css">
        .PnlCss {
            border: 3px #becbcb solid;
            -webkit-border-radius: 10px;
            -moz-border-radius: 10px;
            border-radius: 10px;
            -moz-box-shadow: 0px -6px 11px 2px #888888;
            -webkit-box-shadow: 0px -6px 11px 2px #888888;
            box-shadow: 0px -4px 7px 1px #888888;
            display: normal;
        }

        ::-moz-placeholder { /* Firefox 19+ */
            width: 150px;
            font-size: 11px;
            font-weight: bold;
            font-family: Calibri;
            text-align: left;
            padding-left: 2px;
            height: 20px;
            border-radius: 4px;
            box-shadow: 1px 1px 5px #CCC;
            border: 1px solid #CCC;
            color: #908b8b;
            font-style: italic;
        }
        /*.ui-th-column, .ui-jqgrid .ui-jqgrid-htable th.ui-th-column {
                overflow: hidden;
                white-space: nowrap;
                text-align: center;
                border-top: 0px none;
                border-bottom: 0px none;
                height: 36px;
            }*/
        #tblReqGrid_PREMISES, #tblReqGrid_Req_no, #tblReqGrid_Req_date, #tblReqGrid_Buyer, #tblReqGrid_STYLENO, #tblReqGrid_Item {
            text-align: left;
        }

        #tblReqGrid_Ordered_Qty, #tblReqGrid_Fin_Width, #tblReqGrid_Acp_Width, #jqgh_tblProcessFlow_Total_Qty, #jqgh_tblProcessFlow_requisitionAlready, #jqgh_tblProcessFlow_CurrentReq, #jqgh_tblProcessFlow_Rate, #jqgh_tblYarnComposition_Yarn_per, #jqgh_tblYarnComposition_Cost, #jqgh_tblReqGrid_Ordered_Qty {
            text-align: right !important;
        }

        .txtCss {
            width: 78%;
            font-size: 13px;
            font-family: Calibri;
            text-align: left;
            padding-left: 2px;
            height: 20px;
            border-radius: 4px;
            box-shadow: 1px 1px 5px #CCC;
            border: 1px solid #CCC;
        }

        hr {
            border: none;
            height: 1px;
            background-color: black;
        }

        .ActiveButton {
            display: inline-block;
            position: relative;
            line-height: normal;
            margin-right: .1em;
            cursor: pointer;
            vertical-align: middle;
            text-align: center;
            overflow: visible;
            background-color: red;
            padding: .4em 1em;
            padding-top: 0.4em;
            padding-right: 1em;
            padding-bottom: 0.4em;
            padding-left: 1em;
        }

        .select-editable {
            position: relative;
            background-color: white;
            border: 1px solid gray;
            width: 120px;
            height: 18px;
            height: 21px;
        }

            .select-editable select {
                position: absolute;
                top: 0px;
                left: 0px;
                font-size: 12px;
                border: none;
                width: 120px;
                font-family: Calibri;
                margin: 0;
                height: 21px;
            }

            .select-editable input {
                position: absolute;
                top: 0px;
                left: 0px;
                width: 107px;
                padding: 1px;
                font-size: 12px;
                border: none;
                height: 19px;
            }

                .select-editable select:focus, .select-editable input:focus {
                    outline: none;
                }

        .HeadStyle {
            font: 11px Arial,Helvetica,sans-serif;
            height: 25px;
            padding-left: 3px;
            font-weight: bold;
        }

        .HeadTDStyle {
            font: 11px Arial,Helvetica,sans-serif;
            height: 25px;
            padding-left: 3px;
        }


        .GrdText {
            font: 11px Arial,Helvetica,sans-serif;
            height: 18px;
            text-align: right;
        }

        .ui-jqgrid .ui-jqgrid-htable th div {
            overflow: hidden;
            position: relative;
            height: auto !important;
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

        .popup {
            position: absolute;
            /*background: #FFFFFF;*/
            z-index: 100000;
        }

        .PopupFlter {
            position: fixed;
            background: white;
            z-index: 100000;
        }

        .Classlabel {
            background-color: #00A2E8;
            border-radius: 5px;
            padding: 3px;
            padding-left: 25px;
            color: white;
        }

        .XpandCheck {
            display: none;
        }


        input[type=checkbox] + .Classlabel:before {
            transform-origin: 25% 50%;
            border: 8px solid transparent;
            border-width: 8px 12px;
            border-left-color: white;
            margin-left: -20px;
            width: 0;
            height: 0;
            display: inline-block;
            text-align: center;
            content: '';
            color: #AAAFAB;
            -webkit-transition: all .5s ease;
            -moz-transition: all .5s ease;
            -o-transition: all .5s ease;
            transition: all .5s ease;
            position: relative;
            margin-top: 1px;
        }

        input[type=checkbox]:checked + .Classlabel:before {
            transform: rotate(90deg) !important;
        }

        .maxl {
            margin: 25px;
        }

        .inline {
            display: inline-block;
        }

            .inline + .inline {
                margin-left: 10px;
            }

        .radio {
            color: #999;
            font-size: 15px;
            position: relative;
        }

            .radio span {
                position: relative;
                padding-left: 20px;
            }

                .radio span:after {
                    content: '';
                    width: 15px;
                    height: 15px;
                    border: 3px solid;
                    position: absolute;
                    left: 0;
                    top: 1px;
                    border-radius: 100%;
                    -ms-border-radius: 100%;
                    -moz-border-radius: 100%;
                    -webkit-border-radius: 100%;
                    box-sizing: border-box;
                    -ms-box-sizing: border-box;
                    -moz-box-sizing: border-box;
                    -webkit-box-sizing: border-box;
                }

            .radio input[type="radio"] {
                cursor: pointer;
                /*position: absolute;*/
                width: 100%;
                height: 100%;
                z-index: 1;
                opacity: 0;
                filter: alpha(opacity=0);
                -ms-filter: "progid:DXImageTransform.Microsoft.Alpha(Opacity=0)";
            }

                .radio input[type="radio"]:checked {
                    color: #0B8;
                    content: '\2713';
                }

                    .radio input[type="radio"]:checked + span {
                        color: #0B8;
                    }

                        .radio input[type="radio"]:checked + span:before {
                            content: '';
                            width: 5px;
                            height: 5px;
                            /*position:absolute;*/
                            background: #0B8;
                            left: 5px;
                            top: 6px;
                            border-radius: 100%;
                            -ms-border-radius: 100%;
                            -moz-border-radius: 100%;
                            -webkit-border-radius: 100%;
                        }

        .anchertag {
            text-decoration: none;
            color: black;
        }

        @media print {
            a[href] {
                text-decoration: none;
                color: black;
            }
        }

        input[type="button"]:disabled {
            font: bold 11px Arial, Helvetica, sans-serif;
            color: #FFFFFF;
            text-align: center;
            width: 75px;
            height: 25px;
            cursor: pointer;
            background: #dddddd;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HCompName" />
    <input type="hidden" id="HUserName" />
    <input type="hidden" id="HFactory" />
    <input type="hidden" id="HCompany" />
    <input type="hidden" id="HSoftUser" />
    <input type="hidden" id="HUserId" />
    <input type="hidden" id="HCompanyName" />
    <input type="hidden" id="HCompanyUnit" />

    <select id="DDLHideTemp" style="display: none"></select>
    <div style="min-width: 1000px; max-width: 1100px;">
        <table style="min-width: 1100px;">
            <tr>
                <td style="font-size: 15px; font-family: Calibri; font-weight: bold; min-width: 1000px;">
                    <label id="LblMainheader">Process Flow</label>

                    <span style="float: right">
                        <%-- <input type="button" id="BtnPI" value="PI" class="btnNew" style="display: none" />
                        <input type="button" id="BtnFabricContent" value="Fabric-Content" class="btnNew" style="width: 100px; display: none" />--%>

                        <input type="button" id="BtnAddMode" value="New" class="btnNew" />
                        <%--     <span id="SpnFIlter" style="display: none">
                            <input type="button" id="BtnChangeFilter2" value="Filter" class="btnNew BtnFilter" />
                            <input type="button" id="BtnExecute2" value="Execute" class="btnNew BtnExecute" />
                        </span>--%>

                        <%--        <input type="button" id="BtnModify" value="Modify" class="btnNew" />--%>
                        <input type="button" id="BtnPrint" value="Print" class="btnNew" style="display: none" />
                        <input type="button" id="BTnFinalSave" value="Save" class="btnNew" />
                    </span>
                    <hr />
                </td>
            </tr>
            <tr>
                <td>
                    <input type="checkbox" id="cb1" checked="checked" class="XpandCheck" /><label for="cb1" class="Classlabel" style="display: block; width: 97%;" id="CollapseExpad1"> Filter  </label>
                </td>
            </tr>
            <tr>
                <td>
                    <div id="FilterArea">
                        <table>
                            <tr>

                                <td colspan="2">
                                    <label style="float: left; font-weight: bold; width: 100px;">Buyer</label>
                                    <div id="dvBuyer" style="float: left;"></div>
                                </td>

                                <td colspan="2">
                                    <label style="float: left; font-weight: bold; width: 100px;">Style</label>
                                    <div id="dvStyle" style="float: left;"></div>
                                </td>

                                <td colspan="2">
                                    <label style="float: left; font-weight: bold; width: 100px;">KeyNo</label>
                                    <div id="dvKeyNo" style="float: left;"></div>
                                </td>

                                <td colspan="2">
                                    <label style="float: left; font-weight: bold; width: 100px; height: 21px;">Requisition No.</label>
                                    <div id="dvReqNo" style="float: left;"></div>
                                </td>

                            </tr>
                        </table>
                    </div>
                </td>

            </tr>
            <tr>
                <td>
                    <input type="checkbox" id="cb2" class="XpandCheck" />
                    <label for="cb2" class="Classlabel" style="display: block; width: 97%; cursor: pointer" id="CollapseExpad2">
                        Requisition Summary
                    </label>

                    <img src="../../../../images/Print.png" alt="Print" id="ImgPrint"
                        style="width: 25px; height: 29px; margin-left: 98%; margin-top: -30px; display: none" title="Print Requisition Summary" />

                </td>
            </tr>
            <tr id="GridSummary" style="display: none">
                <td align="center">
                    <div id="DvReqSummary" style="max-height: 300px; width: 1080px; overflow-y: auto"></div>
                </td>
            </tr>
            <tr>
                <td colspan="7">
                    <input type="checkbox" id="cb3" class="XpandCheck" /><label for="cb3" class="Classlabel" style="display: block; width: 97%;" id="CollapseExpad3">
                        Requisition Detail 
                    </label>
                </td>
            </tr>
            <tr id="GridDetail" style="display: none">
                <td colspan="7">

                    <table id="tblReqGrid"></table>
                    <div style="display: none">
                        <table id="tblReqGridDetail"></table>
                    </div>
                </td>
            </tr>

        </table>
    </div>
    <div id="dv_FabricProcessFlow" style="display: none">
        <table>
            <tr>
                <td style="font-weight: bold; font-size: 12px;">Key Number</td>
                <td>
                    <select id="DDlProcessFlowKey_number" class="DropDown">
                        <option value="0">-Select-</option>
                    </select>
                </td>

                <td style="font-weight: bold; font-size: 12px;">Process Template Name</td>
                <td>
                    <select id="DDlProcessTemplateName" class="DropDown">
                        <option value="0">-Select-</option>
                    </select>
                </td>
                <td style="width: 500px;" align="right">
                    <input type="button" id="BtnAddMore" value="Add More" class="btnNew" />
                </td>
            </tr>
            <tr>
                <td colspan="5">
                    <table id="tblProcessFlow"></table>
                </td>
            </tr>
            <tr>
                <td colspan="5" align="right">
                    <input type="button" id="BtnProcessFlowPrint" value="Print" class="btnNew" />
                    <input type="button" id="BtnProcessFlowSave" value="Save" class="btnNew" />
                    <input type="button" id="BtnProcessFlowClose" value="Exit" class="btnNew" />
                </td>
            </tr>
        </table>
    </div>

    <div id="dv_YarnComposition" style="display: none">
        <table>
            <tr>
                <td>
                    <label id="LblItemdet" style="font-weight: bold; font-size: 12px;"></label>

                </td>
                <td align="right">
                    <input type="button" id="BtnAddYarnMore" value="Add More" class="btnNew" /></td>
            </tr>
            <tr>
                <td colspan="2">
                    <table id="tblYarnComposition"></table>
                </td>
            </tr>

            <tr>
                <td colspan="2" align="right">
                    <input type="button" id="BtnYarnSave" value="Save" class="btnNew" />
                    <input type="button" id="BtnYarnExit" value="Exit" class="btnNew" />
                </td>
            </tr>

        </table>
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

    <div id="DvReportDialog" style="display: none">
        <table>
            <tr id="TrFabric">
                <td class="HeadStyle" style="width: 100%">

                    <div class="maxl">
                        <table>
                            <tr>
                                <td>
                                    <label class="radio inline">
                                        <input type="radio" id="RdFabNormal" value="0" name="Prinradio" checked="checked" />
                                        <span>Normal </span>
                                    </label>
                                </td>
                                <td>
                                    <label class="radio inline">
                                        <input type="radio" id="RdColourWise" value="1" name="Prinradio" />
                                        <span>Colour Wise </span>
                                    </label>
                                </td>

                                <td>
                                    <label class="radio inline">
                                        <input type="radio" id="RdPrintWise" value="2" name="Prinradio" />
                                        <span>Print Wise</span>
                                    </label>
                                </td>

                            </tr>
                        </table>
                    </div>
                </td>
            </tr>


            <tr>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="HeadStyle" align="center">
                    <input type="button" id="BtnPrintReport" value="Print" class="btnNew" />
                </td>
            </tr>


        </table>

    </div>

    <div id="DvConfirm" style="display: none">
        <label id="LblConfirmMsg"></label>
    </div>

    <div id="DVReqRemarks" style="display: none">
        <table>
            <tr>
                <td>
                    <textarea id="TxtReqRemarks" cols="120" rows="22" style="resize: none"></textarea>
                </td>
            </tr>
            <tr>
                <td align="right">
                    <input type="button" id="BtnReqRemarkSave" class="btnNew" value="Save" />
                    <input type="button" id="BtnReqRemarkQuit" class="btnNew" value="Exit" />
                </td>
            </tr>
        </table>

    </div>




</asp:Content>

