<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_Entry_Requsition_Accessory_Default" CodeBehind="Default.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script type="text/javascript" src="/JS/scripts/jquery-1.11.1.min.js"></script>
    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>

    <script src="/JS/Requision_Js/Fabric_Js/Req_Fab_JS-15.3.js" type="text/javascript"></script>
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

        .DisableBtn {
            font: bold 11px Arial, Helvetica, sans-serif;
            color: #CCC;
            text-align: center;
            width: 75px;
            height: 25px;
            cursor: pointer;
        }

        #jqgh_TblRequisition_BOQty, #jqgh_TblRequisition_cutting_avg, #jqgh_TblRequisition_BalQty, #jqgh_TblRequisition_ExtraPer, #jqgh_TblRequisition_BalQtyWithExtra, #jqgh_TblRequisition_CurrQty {
            text-align: right;
        }


        body {
            margin: 0;
            padding: 0;
        }

        #DvLiabilityFlash {
            width: 200px;
            height: 100px;
            position: absolute;
            top: 50%;
            display: block;
            z-index: 1;
            overflow: hidden;
            background: #eee;
            right: -200px;
            background-color: #b0e5f5;
            border-radius: 10px;
        }

        #LibContainer {
            width: 100%;
            float: right;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <input type="hidden" id="HPurchaseType" />
    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HSelAllBuyer" />
    <input type="hidden" id="HSelAllStyle" />
    <input type="hidden" id="HSelAllKey_Number" />
    <input type="hidden" id="HSelAllEdp_number" />
    <input type="hidden" id="HSelAllProcess" />
    <input type="hidden" id="HSelAllColours" />
    <input type="hidden" id="HSelAllFabric" />
    <input type="hidden" id="HSelAllPrint" />
    <input type="hidden" id="HSelAllQuality" />
    <input type="hidden" id="HCompName" />
    <input type="hidden" id="HUserName" />
    <input type="hidden" id="HFactory" />
    <input type="hidden" id="HCompany" />
    <input type="hidden" id="HSoftUser" />
    <input type="hidden" id="HUserId" />
    <input type="hidden" id="HMatType" />
    <input type="hidden" id="HCompanyName" />
    <input type="hidden" id="HCompanyUnit" />
    <input type="hidden" id="HMode" value="0" />
    <input type="hidden" id="HLastExtraRowId" value="0" />
    <input type="hidden" id="HActualPODate" />

        <input type="hidden" id="HReqMerge" value="0" />

    <div style="min-width: 1000px; max-width: 1100px;">
        <table style="width: 100%">
            <tr>
                <td colspan="6" style="font-size: 15px; font-family: Calibri; font-weight: bold; width: 100%">
                    <label id="LblMainheader">Fabric Requisition</label>

                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Req. No. : &nbsp;
                    <input type="checkbox" id="ChkEditReq" />
                    <label id="LblReqno" style="display: none"></label>
                    <input type="text" id="TxtReq_No" class="textNormal" disabled="disabled" style="width: 85px;" />

                    <%-- <label id="LblReqno">XXXXXXXXXX</label>--%>
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; 
                     Req Date :
                    <input type="text" id="TxtReqDate" class="txtCss" style="width: 70px;" readonly="readonly" disabled="disabled" />
                    <label id="lblMode" style="font-size:14px;color:red;padding-left: 50px;" >Add Mode</label>
                    <span style="float: right">
                        <input type="button" id="BtnPI" value="PI" class="btnNew" style="display: none" />
                        <input type="button" id="BtnFabricContent" value="Fabric-Content" class="btnNew" style="width: 100px; display: none" />
                        <input type="button" id="BtnLibility" value="Liability" class="btnNew" style="display: none" />

                        <input type="button" id="BtnAddMode" value="Add" class="btnNew" />
                        <%--     <span id="SpnFIlter" style="display: none">
                            <input type="button" id="BtnChangeFilter2" value="Filter" class="btnNew BtnFilter" />
                            <input type="button" id="BtnExecute2" value="Execute" class="btnNew BtnExecute" />
                        </span>--%>

                        <input type="button" id="BtnModify" value="Modify" class="btnNew" />
                        <input type="button" id="BtnPrint" value="Print" class="btnNew" />
                        <input type="button" id="BTnFinalSave" value="Save" class="btnNew" />
                    </span>
                    <hr />
                </td>
            </tr>
            <tr>
                <td colspan="6">
                    <input type="checkbox" id="cb1" checked="checked" class="XpandCheck" /><label for="cb1" class="Classlabel" style="display: block; width: 97%;" id="CollapseExpad1"> Filter  </label>
                </td>
            </tr>
            <tr>
                <td colspan="6">
                    <div id="FilterArea">
                        <table>
                            <tr id="TRFilter1" class="TRFilter">

                                <td colspan="6" style="float: right">
                                    <table style="width: 100%">
                                        <tr>
                                            <td>
                                                <label style="position: relative; background-color: #12a1d1; border: 1px solid gray; border-radius: 5px; padding-top: 3px; display: none">
                                                    <input type="checkbox" id="BTnEDPProcess" onclick="changeProcessEdp();" />
                                                    <span id="LblEDPProcess">EDP</span>
                                                </label>
                                            </td>
                                            <td class="HeadStyle">
                                                <label id="LblFabricTypeHead">Fabric Type</label>

                                            </td>
                                            <td>
                                                <select id="DDLFabricType" class="DropDown">
                                                    <option value="1">Process</option>
                                                    <option value="2">Grey</option>
                                                </select>
                                            </td>
                                            <td class="HeadStyle">Purchase Type</td>
                                            <td>
                                                <select id="DDLPurchaseType" class="DropDown">
                                                    <option value="1">Import</option>
                                                    <option value="2" selected="selected">Local</option>
                                                </select>
                                            </td>

                                            <td class="HeadStyle">Status</td>
                                            <td class="HeadStyle">
                                                <select id="DDLStatus" class="DropDown">
                                                    <option value="0">Fresh</option>
                                                    <option value="1">Reorder</option>
                                                </select>
                                            </td>


                                            <%--                                            <td id="TDSupplier" style="display:none">
                                               <span class="HeadStyle"> Supplier Name </span>
                                                <select id="DDLSupplierName" class="DropDown">                                                   
                                                </select>
                                            </td>--%>
                                            <td style="float: right">
                                                <input type="button" id="BtnExecute" value="Execute" class="btnNew BtnExecute" />
                                            </td>

                                        </tr>
                                    </table>
                                </td>
                            </tr>

                            <tr id="TRFilter" class="TRFilter">
                                <td style="text-align: left; float: left; font-family: Calibri; vertical-align: top; width: 165px;" valign="top">
                                    <fieldset style="height: 240px" class="PnlCss">
                                        <table style="width: 140px">
                                            <%-- <tr>
                                <td style="width: 100%; font-weight: bold">Buyer</td>
                            </tr>--%>
                                            <tr id="tr2">
                                                <td style="width: 100%" align="left">
                                                    <input type="checkbox" id="cbAll_Buyer" style="display: none" onchange="CheckBuyer(1)" />
                                                    <input type="text" id="txt_Buyer" class="txtCss"
                                                        style="text-transform: uppercase; width: 125px;" placeholder="Buyer" />
                                                    <fieldset style="height: 120px; border: none; width: 95%">
                                                        <div id="DVBuyer" style="height: 210px; overflow-y: auto; overflow-x: hidden; margin-left: -10px;">
                                                        </div>
                                                    </fieldset>

                                                </td>
                                            </tr>
                                        </table>
                                    </fieldset>
                                </td>
                                <td style="text-align: left; float: left; font-family: Calibri; vertical-align: top; width: 165px;" valign="top">
                                    <fieldset style="height: 240px" class="PnlCss">
                                        <table style="width: 140px">
                                            <%--   <tr>
                                <td style="width: 100%; font-weight: bold">Style No</td>
                            </tr>--%>
                                            <tr id="tr3">
                                                <td style="width: 100%">
                                                    <input type="checkbox" id="cbAll_Style" onchange="CheckStyle(1)" />
                                                    <input type="text" id="txt_Style" class="txtCss"
                                                        style="text-transform: uppercase" placeholder="Style No" />
                                                    <fieldset style="height: 120px; border: none; width: 95%">
                                                        <div id="DVStyle" style="height: 210px; overflow-y: auto; overflow-x: hidden; margin-left: -10px;">
                                                        </div>
                                                    </fieldset>

                                                </td>
                                            </tr>
                                        </table>
                                    </fieldset>
                                </td>
                                <td style="text-align: left; float: left; font-family: Calibri; vertical-align: top; width: 130px;" valign="top">
                                    <fieldset style="height: 240px" class="PnlCss">
                                        <table style="width: 110px">
                                            <%--   <tr>
                                <td style="width: 100%; font-weight: bold">Key Number</td>
                            </tr>--%>
                                            <tr id="tr5">
                                                <td style="width: 100%">
                                                    <input type="checkbox" id="cbAll_KeyNumber" onchange="CheckKeyNumber(1)" />
                                                    <input type="text" id="txt_KeyNumber" class="txtCss"
                                                        style="text-transform: uppercase; width: 75px;" placeholder="Key Number" />
                                                    <fieldset style="height: 120px; border: none; width: 95%">
                                                        <div id="DVKeyNumber" style="height: 210px; overflow-y: auto; overflow-x: hidden; margin-left: -10px;">
                                                        </div>
                                                    </fieldset>

                                                </td>
                                            </tr>
                                        </table>
                                    </fieldset>
                                </td>
                                <td style="text-align: left; float: left; font-family: Calibri; vertical-align: top; width: 130px;" valign="top">



                                    <%--    <input type="checkbox"  id="BTnEDPProcess"  onclick="changeProcessEdp();" value="EDP" class="btnNew" style="position:relative;height: 21px;vertical-align: top;margin-top: -15px;margin-left: -41px;" />--%>

                                    <fieldset class="PnlCss" id="FldSetEDPNO" style="height: 240px;">
                                        <table style="width: 110px">

                                            <tr id="tr8">
                                                <td style="width: 100%">
                                                    <input type="checkbox" id="cbAll_EDPNumber" onchange="CheckEDPNumber(1)" />
                                                    <input type="text" id="txt_EDPNumber" class="txtCss"
                                                        style="text-transform: uppercase; width: 75px;" placeholder="EDP Number" />
                                                    <fieldset style="height: 120px; border: none; width: 95%">
                                                        <div id="DVEDPNumber" style="height: 210px; overflow-y: auto; overflow-x: hidden; margin-left: -10px;">
                                                        </div>
                                                    </fieldset>

                                                </td>
                                            </tr>
                                        </table>
                                    </fieldset>


                                </td>

                                <td style="text-align: left; float: left; font-family: Calibri; vertical-align: top; width: 130px;" valign="top">
                                    <fieldset class="PnlCss" id="FldSetProcess" style="height: 240px">
                                        <table style="width: 110px">

                                            <tr id="tr9">
                                                <td style="width: 100%">
                                                    <input type="checkbox" id="cbAll_Process" onchange="CheckProcess(1)" />
                                                    <input type="text" id="txt_Process" class="txtCss"
                                                        style="text-transform: uppercase; width: 75px;" placeholder="Process" />
                                                    <fieldset style="height: 120px; border: none; width: 95%">
                                                        <div id="DVProcess" style="height: 210px; overflow-y: auto; overflow-x: hidden; margin-left: -10px;">
                                                        </div>
                                                    </fieldset>

                                                </td>
                                            </tr>
                                        </table>
                                    </fieldset>
                                </td>

                                <td style="text-align: left; float: left; font-family: Calibri; vertical-align: top; width: 165px;" valign="top">
                                    <fieldset style="height: 120px" class="PnlCss">
                                        <table style="width: 140px">
                                            <%--  <tr>
                                <td style="width: 100%; font-weight: bold">Fabric</td>
                            </tr>--%>
                                            <tr id="tr6">
                                                <td style="width: 100%">

                                                    <input type="checkbox" id="cbAll_Item" onchange="CheckItem(1)" />
                                                    <input type="text" id="txt_Item" class="txtCss"
                                                        style="text-transform: uppercase" placeholder="Fabric" />
                                                    <fieldset style="height: 120px; border: none; width: 95%">
                                                        <div id="DVItem" style="height: 90px; overflow-y: auto; overflow-x: hidden; margin-left: -10px;">
                                                        </div>
                                                    </fieldset>


                                                </td>
                                            </tr>

                                        </table>
                                    </fieldset>
                                    <fieldset style="height: 100px" class="PnlCss">
                                        <table style="width: 140px">
                                            <%-- <tr>
                                <td style="width: 100%; font-weight: bold">Quality</td>
                            </tr>--%>
                                            <tr id="tr4">
                                                <td style="width: 100%; max-width: 80px;">

                                                    <input type="checkbox" id="cbAll_QualitySize" onchange="CheckQuality(1)" />
                                                    <input type="text" id="txt_QualitySize" class="txtCss"
                                                        style="text-transform: uppercase" placeholder="Quality" />
                                                    <fieldset style="height: 70px; border: none; width: 95%; max-width: 80px;">
                                                        <div id="DVQualitySize" style="height: 70px; min-width: 140px; max-width: 140px; overflow-y: auto; overflow-x: hidden; margin-left: -10px;">
                                                        </div>
                                                    </fieldset>

                                                </td>
                                            </tr>

                                        </table>
                                    </fieldset>


                                </td>
                                <td style="text-align: left; float: left; font-family: Calibri; vertical-align: top; width: 165px;" valign="top">
                                    <fieldset style="height: 120px" class="PnlCss">
                                        <table style="width: 140px">

                                            <tr id="tr7">
                                                <td style="width: 100%">

                                                    <input type="checkbox" id="cbAll_PrintType" onchange="CheckPrint(1)" />
                                                    <input type="text" id="txt_PrintType" class="txtCss"
                                                        style="text-transform: uppercase" placeholder="Print" />
                                                    <fieldset style="height: 120px; border: none; width: 95%">
                                                        <div id="DVPrintType" style="height: 90px; min-width: 120px; max-width: 125px; overflow-y: auto; overflow-x: hidden; margin-left: -10px;">
                                                        </div>
                                                    </fieldset>

                                                </td>
                                            </tr>
                                        </table>
                                    </fieldset>
                                    <fieldset style="height: 100px" class="PnlCss">
                                        <table style="width: 140px; min-width: 140px; max-width: 140px;">

                                            <tr id="tr1">
                                                <td style="width: 100%">


                                                    <input type="checkbox" id="cbAll_Colour" onchange="CheckColour(1)" />
                                                    <input type="text" id="txt_Colour" class="txtCss"
                                                        style="text-transform: uppercase" placeholder="Colour" />
                                                    <fieldset style="height: 70px; border: none; width: 95%">
                                                        <div id="DVColour" style="height: 70px; min-width: 120px; max-width: 125px; overflow-y: auto; overflow-x: hidden; margin-left: -10px;">
                                                        </div>
                                                    </fieldset>

                                                </td>
                                            </tr>
                                        </table>
                                    </fieldset>

                                </td>
                            </tr>

                        </table>
                    </div>
                </td>
            </tr>
            <tr>
                <td colspan="6">
                    <input type="checkbox" id="cb2" class="XpandCheck" disabled="disabled" /><label for="cb2" class="Classlabel" style="display: block; width: 97%;" id="CollapseExpad2"> Entry Area  </label>
                </td>
            </tr>
            <tr>
                <td colspan="6" align="center">
                    <table id="TblGridArea" style="width: 90%; display: none">
                        <tr id="TblGridHeaderArea">
                            <td>
                                <table>
                                    <tr>
                                        <td class="HeadStyle">PO From </td>
                                        <td class="HeadStyle">
                                            <select id="DDLPOFrom" class="DropDown">
                                                <option value="0">-Select-</option>
                                            </select>
                                        </td>
                                        <td class="HeadStyle">Del. At</td>
                                        <td class="HeadStyle">
                                            <select id="DDLDelAt" class="DropDown">
                                                <option value="0">-Select-</option>
                                            </select>
                                        </td>
                                        <td class="HeadStyle">PO Coordinator</td>
                                        <td class="HeadStyle">
                                            <select id="DDLPOCoordinator" class="DropDown">
                                                <option value="0">-Select-</option>
                                            </select>
                                        </td>

                                        <td id="TDSupplier"  style="display: none">
                                            <span class="HeadStyle">Supplier Name </span>
                                            <select id="DDLSupplierName" class="DropDown">
                                            </select>
                                        </td>

                                        <%--     <td class="HeadStyle">Status</td>  style="display: none"
                                        <td class="HeadStyle">
                                            <select id="DDLStatus" class="DropDown">
                                                <option value="0">Fresh</option>
                                                <option value="1">Reorder</option>
                                            </select>
                                        </td>--%>
                                        <td>
                                            <input type="button" id="BtnMasterPO" class="btnNew" value="Buyer PO" />
                                        </td>
                                        <%-- <td class="HeadStyle">Remarks</td>--%>
                                        <td class="HeadStyle">
                                            <input type="button" id="BtnReqRemarks" class="btnNew" value="Remark" />

                                            <input type="button" id="BtnPOTag" class="btnNew" value="Tag PO" style="display:none;" />
                                        </td>

                                        <td class="HeadStyle">
                                            <img src="/images/Maximize.png" id="BTnFull" alt="Maximize minimize" style="width: 24px; height: 24px;" title="Full / Small Screen" />
                                            <%--<input type="button" id="BTnFull" class="btnNew" value="Full Screen" />--%>                                            
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr id="TblGridRowArea">
                            <td align="center">
                                <table id="TblRequisition"></table>
                                <div style="display: none">
                                    <table id="TblRequisitionDetail"></table>
                                </div>
                            </td>
                        </tr>
                    </table>
                    <table id="TblEditPanel" class="PnlCss" style="width: 1060px; display: none; background-color: white" cellspacing="0" cellpadding="0">
                        <tr>
                            <td colspan="4" style="height: 20px">
                                <label style="font-size: 15px; font-weight: bold" id="LblItemDetail">Fabric Detail </label>
                                <span id="SpnLiablity" style="display: none">
                                    <span style="font-weight: bold; font-family: Calibri; font-size: 15px; padding-left: 30px; color: red">Liability Qty:-</span>
                                    (<label id="LblLiabilityQty" style="font-family: Calibri; font-weight: bold; font-size: 15px; color: red">0</label>)
                                </span>
                            </td>
                        </tr>
                        <tr>
                            <td class="HeadStyle">
                                <label id="LblItemHead">Fabric/UOM</label>
                            </td>
                            <td class="HeadTDStyle">
                                <label id="LblFabric"></label>
                                &nbsp; /&nbsp;
                    <label id="LblUOM"></label>

                            </td>

                            <td class="HeadStyle">Total Required</td>
                            <td class="HeadStyle" style="text-align: right; padding-right: 2px"><a id="atotalReq" href="javascript:void(0)">
                                <label id="lbltotReq">0</label>
                            </a></td>
                        </tr>
                        <tr>
                            <td class="HeadStyle">
                                <label id="LblPrintTypeHead">Print</label></td>
                            <td class="HeadTDStyle">
                                <label id="LblPrint"></label>
                            </td>

                            <td class="HeadStyle">Requisition Raised</td>
                            <td class="HeadTDStyle" style="width: 50px; text-align: right; padding-right: 2px">
                                <a id="aReqRaised" href="javascript:void(0)">
                                    <label id="lblReqRaised">0</label>
                                </a></td>
                        </tr>
                        <tr>
                            <td class="HeadStyle">Color</td>
                            <td class="HeadTDStyle">
                                <label id="LblColour"></label>
                            </td>

                            <td class="HeadStyle">Requisition Bal</td>
                            <td class="HeadTDStyle" style="width: 50px; text-align: right; padding-right: 2px"><a id="aReqBal">
                                <label id="lblReqBal">0</label>
                            </a></td>
                        </tr>
                        <tr>
                            <td class="HeadStyle">
                                <label id="LblQualitySizeHead">Quality/ Cuttable Width/GreyW.</label>
                            </td>
                            <td class="HeadTDStyle">
                                <label id="LblQuality"></label>
                                &nbsp; /&nbsp;
                    <label id="LblWidth"></label>
                                &nbsp; /&nbsp;
                    <label id="LblGreyWidth"></label>
                            </td>

                            <td class="HeadStyle">Po Raised</td>
                            <td class="HeadTDStyle" style="width: 50px; text-align: right; padding-right: 2px"><a id="aPoRaised" href="javascript:void(0)">
                                <label id="lblPOraised">0</label>
                            </a></td>
                        </tr>
                        <tr>
                            <td class="HeadStyle">
                                <label id="LblFabricTypeName">Fabric Type</label></td>
                            <td class="HeadTDStyle">
                                <label id="LblFabricType"></label>
                            </td>

                            <td class="HeadStyle">Po to be made 	</td>
                            <td class="HeadTDStyle" style="width: 50px; text-align: right; padding-right: 2px"><a id="aPotobemade">
                                <label id="lblPOtobemade">0</label>
                            </a></td>
                        </tr>
                        <tr>
                            <td class="HeadStyle">Purchase Type/UOM </td>
                            <td class="HeadTDStyle">
                                <label id="LblPurchaseType"></label>
                                &nbsp; /&nbsp;
                    <label id="LblPUOM"></label>
                            </td>

                            <td class="HeadStyle">Material Recieved 	</td>
                            <td class="HeadTDStyle" style="width: 50px; text-align: right; padding-right: 2px"><a id="aMaterialRecieved" href="javascript:void(0)">
                                <label id="lblMatRec">0</label>
                            </a></td>
                        </tr>
                        <tr>
                            <td class="HeadStyle">Required For</td>
                            <td class="HeadTDStyle">
                                <label id="LblReqFor"></label>
                            </td>

                            <td class="HeadStyle">Material Balance</td>
                            <td class="HeadTDStyle" style="width: 50px; text-align: right; padding-right: 2px"><a id="aMaterialBalance">
                                <label id="lblMatBal">0</label></a></td>
                        </tr>

                    </table>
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
    <div id="DVOpenDialog" style="display: none">
        <table width="100%">
            <tr>
                <td>
                    <span class="HeadStyle">Search Req#</span> &nbsp;
                    <input type="text" id="TxtSearchReqEdit" placeholder="Search Req# here" class="textNormal" />

                    or
                     <span class="HeadStyle">Search Style#</span> &nbsp;
                    <input type="text" id="TxtSearchReqStyle" placeholder="Search Style# here" class="textNormal" />
                    <input type="button" id="BtnSearch" value="Search" class="btnNew" />


                </td>

                <td align="right">
                    <input type="button" id="BtnShow" value="Show" class="btnNew" />
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <hr style="border: none; height: 1px; background-color: gray" />
                </td>

            </tr>

            <tr>
                <td colspan="2">
                    <table id="TblReqOpen"></table>
                </td>
            </tr>
        </table>

    </div>
    <div id="DvReorderRemarks" style="display: none">
        <table>
            <tr>
                <td>
                    <b>Authorized By : </b>
                    <select id="DDLauthorizeBy"></select>
                </td>
            </tr>
            <tr>
                <td>
                    <textarea cols="50" rows="10" id="txtReorderRemarks" style="resize: none"></textarea>
                </td>
            </tr>
        </table>
    </div>
    <div id="DVExtraPer" class="Extrapre" style="height: auto !important; display: none">
        <table>
            <tr>
                <td colspan="3">
                    <table class="tblExpand" id="TblExtraExpand">
                        <tr>
                            <td colspan="3">
                                <table>
                                    <tr>
                                        <td class="HeadStyle" style="width: 220px">Sampling Qty FIT/PP(In MTR)</td>
                                        <td>
                                            <input type="text" id="TxtSampleQty" class="textNumeric" maxlength="3" onkeypress="return restrictInput(this, event, integerOnly);" /></td>
                                        <td style="border-bottom: 1px solid; text-align: right">
                                            <label class="cssLbl">Qty</label></td>
                                    </tr>
                                    <tr>
                                        <td class="HeadStyle">Towards CPL/Shrinkage(In %)</td>
                                        <td>
                                            <input type="text" id="TxtTowardsCPL" class="textNumeric" maxlength="5" value="0" onkeypress="return restrictInput(this, event, integerOnly);" /></td>

                                        <td style="width: 60px; text-align: right">
                                            <label id="LblTowardsCPLCal" class="cssLbl">0</label>

                                        </td>

                                    </tr>
                                    <tr>
                                        <td class="HeadStyle">Towards Fabric/Layer Wastage(In %)</td>
                                        <td>
                                            <input type="text" id="TxtTowardsFabLayer" class="textNumeric" maxlength="2" value="0" onkeypress="return restrictInput(this, event, integerOnly);" /></td>

                                        <td style="text-align: right">
                                            <label id="LblTowardsFabLayer" class="cssLbl">0</label>

                                        </td>

                                    </tr>
                                    <tr>
                                        <td class="HeadStyle">Towards Extra Cutting(In %)</td>
                                        <td>
                                            <input type="text" id="TxtExtraCutting" class="textNumeric" maxlength="4" value="0" onkeypress="return restrictInput(this, event, integerOnly);" /></td>
                                        <td style="text-align: right">
                                            <label id="LblExtraCut" class="cssLbl">
                                                0
                                            </label>
                                        </td>

                                    </tr>
                                    <tr>
                                        <td class="HeadStyle">CPL Required(Yes/No)</td>
                                        <td>
                                            <select id="DDLcplrequired" class="DropDown">
                                                <option value="Yes">Yes</option>
                                                <option value="No" selected="selected">No</option>
                                            </select>
                                        </td>
                                        <td style="text-align: right; border-top: 1px solid">
                                            <label id="LblTotCalExtra" class="cssLbl">
                                                0
                                            </label>
                                        </td>

                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="3">
                    <hr style="border: none; height: 1px; background-color: gray" />
                    <table class="tblExpand" style="width: 100%; display: none" id="TblRemarks">

                        <tr class="HideTr">
                            <td style="width: 220px;">Pls Enter Remarks for Approval</td>
                            <td colspan="2">
                                <select id="ddl_ApprovRemark" name="NM_ApprovRemark" class="DropDown" style="width: 180px;"></select>
                            </td>
                        </tr>


                        <tr id="TrDebitPart" style="display: none">
                            <td>Debit Party</td>
                            <td colspan="2">
                                <select id="DDLDebitPary" class="DropDown" style="width: 180px;"></select>
                            </td>

                        </tr>

                        <tr class="HideTr">
                            <td class="textare" colspan="3">
                                <textarea placeholder="Enter Remarks" cols="50" rows="4" name="TxtRemarks" id="TxtRemarks" style="width: 95%; resize: none;"></textarea>
                            </td>

                        </tr>
                        <tr class="HideTr">
                            <td>Appox Rate (IN INR)</td>
                            <td colspan="2" style="padding-right: 16px;" align="right">
                                <input type="text" id="txtappoxrate" class="textNumeric" maxlength="5" value="0" onkeypress="return restrictInput(this, event, integerOnly);" /></td>

                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <div class="btnExtraPer" align="right">
            <input type="button" id="BtnExtraSave" class="btnNew" value="Add" />
        </div>
    </div>
    <div id="DVBuyerMasterPO" style="display: none">
        <table style="width: 100%">
            <tr>
                <td class="HeadStyle">Master Buyer PO#</td>
                <td>

                    <div class="select-editable" style="width: 103px;">
                        <select id="DDlMasterPO" class="DropDown">
                            <option value="0">-Select-</option>
                        </select>
                        <%--  <select id="DDLColour" style="width: 130px;" tabindex="4">
                                        </select>--%>

                        <input type="text" id="TxtMasterPO" value="-Select-" style="width: 100px"
                            onfocus="if(this.value.trim()=='-Select-') this.value='';"
                            onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" />
                    </div>

                </td>
            </tr>

            <tr>
                <td class="HeadStyle">PO Date</td>
                <td>
                    <input type="text" id="TxtMasterPODate" class="textDate" />
                </td>
            </tr>

            <tr>
                <td></td>
                <td align="left">
                    <input type="button" id="BtnMasterBuyerOk" value="Ok" class="btnNew" />
                </td>
            </tr>

        </table>
    </div>
    <div id="DvRequisitionRemark" style="display: none">
        <textarea id="TxtRemark" cols="78" rows="18" style="resize: none" class="textRemarks"></textarea>
    </div>
    <div id="DvConfirm" style="display: none">
        <label id="LblConfirmMsg"></label>
    </div>
    <div id="DvReportDialog" style="display: none">
        <table style="width: 100%">

            <tr>
                <td style="font-weight: bold; font-size: 11px;">Req. No. : 
                    <input type="text" id="TxtPrintReqNo" class="textNormal" placeholder="Enter From Req# here.." style="width: 150px;" />
                    <input type="text" id="TxtTOPrintReqNo" class="textNormal" placeholder="Enter To Req# here.." style="width: 150px;" />
                </td>
            </tr>
            <tr>
                <td style="text-align: left">
                    <label style="font-family: Calibri; font-size: 11px; font-weight: bold;">
                        <input type="checkbox" id="ChkStyleWisePrint" />
                        Style Wise
                    </label>
                </td>
            </tr>
            <tr>
                <td>
                    <table id="TblStyleWise" style="display: none">
                        <tr>
                            <td style="font-weight: bold; font-size: 11px">Buyer : </td>
                            <td>
                                <div id="DvPrintBuyer"></div>
                            </td>
                            <td style="font-weight: bold; font-size: 11px">Style : </td>
                            <td>
                                <div id="DvPrintStyle"></div>
                            </td>
                            <td style="font-weight: bold; font-size: 11px">Key Number: </td>
                            <td>
                                <div id="DvPrintKey_Number"></div>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>

            <tr id="TrFabric">
                <td class="HeadStyle" style="width: 100%">
                    <label>
                        <input type="radio" id="RdFabNormal" value="0" name="Prinradio" />
                        Normal</label>
                    <label>
                        <input type="radio" id="RdColourWise" value="1" name="Prinradio" />
                        Colour Wise</label>

                    <label>
                        <input type="radio" id="RdPrintWise" value="2" name="Prinradio" />
                        Print Wise</label>

                    <label>
                        <input type="radio" id="RdPrintColourWise" value="3" name="Prinradio" />
                        Print + Colour Wise</label>

                </td>
            </tr>

            <tr id="TrAccessory" style="display: none">
                <td class="HeadStyle" style="width: 100%">
                    <label>
                        <input type="radio" id="RdAccNormal" value="3" name="Prinradio" />
                        Normal</label>
                    <label>
                        <input type="radio" id="RdWithExtra" value="5" name="Prinradio" />
                        With Extra %</label>
                    <label>
                        <input type="radio" id="RdWithColour" value="4" name="Prinradio" />
                        Colour Wise</label>

                    <label>
                        <input type="radio" id="RdWithColourExtra" value="6" name="Prinradio" />
                        Colour + Extra Wise</label>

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
    <div id="DvContentFabric" style="display: none">
        <table width="100%">

            <tr>
                <td colspan="1" align="left">
                    <label id="lblRepeatStyle">Repeat Style </label>
                </td>
                <td colspan="1" align="left">
                    <div id="DvRepatStyle"></div>
                </td>
                <td colspan="1" align="right">
                    <input type="button" id="Btnclose" value="Save" class="btnNew" />
                    <input type="button" id="BtnAddRowContent" value="Add" style="display:none;" class="btnNew" />
                </td>

            </tr>
            <tr>


                <td colspan="3">
                    <table id="TblFabricContent"></table>
                </td>
            </tr>
        </table>

    </div>
    <div id="DvImportRemark" style="display: none">
        To: Import Deptt.
        Import Deptt.
Description of Item                                  :
Code                                                 :
Supplier                                             :
Garment Qty & Avg                                    :
Qty With Extra                                       :
Garment Delivery Date                                :
Expected In House Delivery Date                      : 

Any Other Information would you like to give         :

        
    </div>
    <div id="DvLibility" style="display: none">
        <table>
            <tr>
                <td style="text-align: right">
                    <input type="button" id="BtnSaveLiability" value="Save" class="btnNew" />
                </td>
            </tr>
            <tr>
                <td>
                    <table id="TblReqLiability"></table>
                </td>

            </tr>
        </table>
    </div>
    <div id="DvRowWiseLibility" style="display: none">
        <table>
            <tr>
                <td style="text-align: left">
                    <label style="font-family: Calibri; font-size: 15px;">
                        <input type="radio" id="RdLiability" value="0" name="Stock" checked="checked" />Liability</label>
                    <label style="font-family: Calibri; font-size: 15px;">
                        <input type="radio" id="RdStore" value="1" name="Stock" />Store</label>
                     <label style="font-family: Calibri; font-size: 15px;">
                        <input type="radio" id="RdReusable_1" value="4" name="Stock" />Reusable</label>
                    <label style="font-family: Calibri; font-size: 15px;">
                        <input type="radio" id="RdReusable" value="2" name="Stock" />All Reusable</label>
                </td>
            </tr>
            <tr>
                <td>
                    <table id="TblRowWiseLiability"></table>
                </td>

            </tr>
        </table>
    </div>
    <div id="LibContainer">
        <div id="DvLiabilityFlash" style="display: none">
            <table style="width: 90%; font-family: Calibri;">
                <tr>
                    <td style="font-weight: bold; font-size: 12px; color: blue; text-decoration: underline; width: 70px; cursor: help" title="Click here to show detail..">
                        <a id="ALibQty">Liability Qty</a>
                    </td>
                    <td style="font-weight: bold;">:-</td>
                    <td style="font-weight: bold; font-size: 12px; text-align: right">
                        <label id="LblActualLiability">0</label>
                    </td>
                </tr>
                <tr>
                    <td style="font-weight: bold; font-size: 12px; color: blue; text-decoration: underline; cursor: help" title="Click here to show detail..">
                        <a id="AStoreQty">Store Qty</a>
                    </td>
                    <td style="font-weight: bold;">:-</td>
                    <td style="font-weight: bold; font-size: 12px; text-align: right">
                        <label id="LblActualStore">0</label>
                    </td>
                </tr>

                <tr>
                    <td style="font-weight: bold; font-size: 12px; color: blue; text-decoration: underline; cursor: help" title="Click here to show detail..">
                        <a id="ASReusableQty">Reusable Qty</a>
                    </td>
                    <td style="font-weight: bold;">:-</td>
                    <td style="font-weight: bold; font-size: 12px; text-align: right">
                        <label id="LblActualReusable">0</label>
                    </td>
                </tr>
            </table>


        </div>

    </div>

    <div id="DialogThreadType" style="display: none">
        <div style="font-family: Calibri; font-size: 12px; font-weight: bold">
            <label>
                <input type="radio" id="RdOverlock" value="1" name="ThreadType" />
                Over Lock Thread
            </label>
            <label>
                <input type="radio" id="RdStitching" value="2" name="ThreadType" />
                Stitching Thread
            </label>
            <label>
                <input type="radio" value="3" name="ThreadType" />
                Over Lock & Stitching Thread
            </label>

            <label>
                <input type="radio" value="4" name="ThreadType" />
                Tassel Making
            </label>

            <label>
                <input type="radio" value="5" name="ThreadType" />
                Emb. Thread
            </label>
        </div>
    </div>

    <div id="DvTagPO" style="display: none">
        <table>
            <tr>
                <td style="text-align: right"></td>
            </tr>
            <tr>
                <td>
                    <table id="TblTagPOList"></table>
                </td>

            </tr>
        </table>
    </div>

<%--    <div id="DvMsg" style="display: none">
        <label id="LblMsg">Please send sign copy of PO Summary to rishma@richagroup.com,</label>
        <label>you can download from here <a href='/Reports/PrintReport.aspx?KeyNo=23-2008&ReportName=BuyerOrder&Option=0&PrintCopy=0'> PO Summary</a>  </label>
    </div>--%>
    <div id="alertBox">
         <div id="LblalertMsg" style="font-size:15px"> </div>
   </div>

</asp:Content>

