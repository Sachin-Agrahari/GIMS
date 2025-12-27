<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="TandAapproval_BuyerWise_Performance" Codebehind="buyerwise-performance.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="../JS/BuyerPerformance/BuyerPerformance-3.3.js"></script>
    <link href="../css/BuyerPerformance/Buyer_Performance-1.1.css" rel="stylesheet" />
    <script src="../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <%--<link href="../css/BuyerPerformance/jqgrid.css" rel="stylesheet" />--%>
    <link href="../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <script src="../JS/BuyerPerformance/tableExport.js"></script>
    <link href="../css/BuyerPerformance/bootstrap.css" rel="stylesheet" />

    <style>
        .MainDdl {
            width: 183px;
            height: 200px;
            /*overflow: auto;*/
            border-radius: 0px;
            border: 1px solid #6bbad7;
            font-size: 13px;
            font-family: Verdana;
            box-shadow: 0px 0px 0px #6bbad7;
            background-color: white;
            position: absolute;
            margin-top: -3px;
            /*z-index:1;*/
        }

        .ui-jqgrid tr.jqgrow td {
            white-space: normal !important;
        }

        .ui-jqgrid .ui-jqgrid-htable th div {
            overflow: hidden;
            position: relative;
            height: 40px;
        }

        label.custom-select {
            position: relative;
            display: inline-block;
        }

        .custom-select select {
            border-style: solid;
            height: 22px;
            font-size: 13px;
            padding-top: 0px;
            border: 1px solid #a79f9f;
            transition: all 0.2s ease-in-out;
        }

        .custom-select .txtUnit {
            border-style: solid;
            height: 22px;
            font-size: 13px;
            padding-top: 0px;
            border: 1px solid #a79f9f;
            transition: all 0.2s ease-in-out;
        }

        .custom-select:after {
            content: "?";
            position: absolute;
            top: 0;
            right: 0;
            bottom: 0;
            font-size: 55%;
            line-height: 23px;
            padding: 0 5.5px;
            background: #3498db;
            color: white;
            pointer-events: none;
            -webkit-border-radius: 0 6px 6px 0;
            -moz-border-radius: 0 6px 6px 0;
            border-radius: 0 0px 0px 0;
        }

        .select-editable {
            position: relative;
            background-color: white;
            border: 1px solid #a79f9f;
            width: 120px;
            height: 27px;
        }

            .select-editable input {
                position: absolute;
                top: 0px;
                left: 0px;
                width: 103px;
                padding: 0px;
                font-size: 12px;
                border: none;
                height: 19px;
            }

                .select-editable select:focus, .select-editable input:focus {
                    outline: none;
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
                height: 25px;
            }

        table {
            border-spacing: 0;
            border-collapse: collapse;
        }


        .lblHead {
            float: right;
        }

        .lblBudSumm {
            float: right;
        }

        .lblFooterBug {
            color: red;
        }

        .ui-widget-content {
            /*background-color:gray !important;*/
        }

            .ui-widget-content footrow footrow-ltr {
                background-color: gray !important;
            }

        .ui-jqgrid tr.jqgrow {
            height: 30px !important;
        }

        .ui-corner-all, .ui-corner-top, .ui-corner-right, .ui-corner-tr {
            border-top-right-radius: 0px !important;
        }

        .ui-corner-all, .ui-corner-top, .ui-corner-left, .ui-corner-tl {
            border-top-left-radius: 0px !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <label id="HUserGroupPremises" style="display: none"></label>
    <label id="HProductionActive" style="display: none"></label>
    <label id="HOCPrint" style="display: none"></label>
    <label id="HExecute" style="display: none"></label>
    <label id="HCompanyUnit" style="display: none"></label>
    <label id="HCompCode" style="display: none"></label>
    <label id="HUserProfile" style="display: none"></label>
    <label id="HPrimisesID" style="display: none"></label>
    <label id="HKeyNumber" style="display: none"></label>
    <label id="HGetKeynoBudSum" style="display: none"></label>
    <label id="HUserID" style="display: none"></label>
    <label id="HStyle" style="display: none"></label>
    <input type="text" id="textbxGrupBy" value='' style="display: none" />
    <label id="HStyleKyeNum" style="display: none"></label>
    <input type="hidden" id="HMulKeyNos" />

    <div id="divFillter">
        <table class="table table-striped" style="margin-bottom: -9px;">
            <tr style="background-color: white">
                <td><span style="font-size: 13px; font-weight: bold;" onclick="fillerSlider()">
                    <img id="imgbt" src="/images/minus.gif" />
                    Buyer Wise Performance</span></td>
            </tr>
        </table>


        <table id="tblFillter" class="table">
            <thead>
                <tr>
                    <th>

                        <label class="radio-inline">Premises</label></th>
                    <th>
                        <label class="radio-inline">Status</label></th>
                    <th>
                        <label class="radio-inline" id="lblpcd">
                            <input name="RadioBtn_Dates" id="RadiosPcd" value="3" checked="" type="radio" />PCD
                        </label>
                        <label class="radio-inline" id="lblDelDate">
                            <input name="RadioBtn_Dates" id="RadiosDelDate" value="0" checked="" type="radio" />Del.Date
                        </label>
                        <label class="radio-inline">
                            <input name="RadioBtn_Dates" id="RadiosExfactory" value="1" type="radio" />Exfactory 
                        </label>
                    </th>

                    <th>
                        <label class="radio-inline" style="padding-left: 14px !important">
                            <input name="RadioBtn_Buyer" id="RadiosBuyer" value="0" checked="" type="radio" />Buyer
                        </label>
                        <label class="radio-inline">
                            <input name="RadioBtn_Buyer" id="RadiosMerchant" value="1" type="radio" />Merchant
                        </label>
                    </th>
                    <th>
                        <label class="radio-inline">Brand</label></th>
                    <th>
                        <label class="radio-inline">Style</label></th>
                    <th>
                        <label class="radio-inline">Key Number</label></th>
                    <th>
                        <label class="radio-inline">Fabric</label></th>
                </tr>
            </thead>
            <tbody>

                <tr style="background-color: white">
                    <td >
                        <div id="DivPremisess">
                            <div class="input-group" style="width: 144px;">
                                <input type="text" id="TxtPremisess" style="height: 28px" class="form-control" />
                                <span class="input-group-addon">
                                    <img src="../images/DwnArro.png" style="width: 17px; height: 21px" />
                                </span>
                            </div>
                            <div id="DDL_Premisess" class="Stylemultiselect" style="width: 141px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                                <div id="BindPremisess" class="divPrimisess" style="width: 127px; height: 285px; overflow: auto; z-index: 9990; margin-left: 11px; position: relative; font-family: Calibri; font-size: 13px"></div>
                            </div>
                        </div>
                    </td>
                    <td>
                        <div class="select-editable" style="width: 116px;">
                            <select id="Dll_Status" style="padding-top: 0px; width: 116px;">
                                <option value="0">UnShipped</option>
                                <option value="1" selected="selected">Shipped</option>
                            </select>
                        </div>
                    </td>
                    <td style="width: 298px">
                        <div class="form-group input-group" style="width: 266px;">
                            <span class="input-group-addon" style="height: 29px;" id="spDateFrom">From
                            </span>
                            <input class="form-control" type="text" style="width: 112px; height: 29px;" id="txtDateFrom" />
                            <span class="input-group-addon" style="height: 29px;">To
                            </span>

                            <input class="form-control" type="text"  style="width: 112px; height: 29px;" id="txtDateTo" />
                        </div>
                    </td>
                    <td>

                        <input type="hidden" id="HBuyerID" />
                        <%--<label class="custom-select">--%>
                        <div class="select-editable" style="width: 129px; border-radius: 3px;">
                            <select id="DDLBuyer" name="D2" style="width: 130px; border-radius: 3px;">
                                <option style="display: none"></option>
                            </select>
                            <input id="txtBuyer" type="text" value="" onfocus="if(this.value.trim()=='') this.value='';" onblur="if(this.value.trim()=='') this.value='';" onclick="this.select();" readonly="readonly" />
                        </div>
                        <div id="DDL_Buyer" class="MainDdl" style="width: 175px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                            <div id="DVBuyer" style="width: 175px; height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px" class="MainDiv">
                                <label>
                                    <input id="BuyerSelAll" class="txtBuyer" type="checkbox" />&nbsp;&nbsp;Select All</label>
                                <br />
                            </div>
                        </div>
                        <%--</label>--%>


                        <%--<div id="DivBuyer">
                        <div class="input-group" style="width: 144px;">
                            <input type="text" id="TxtBuyer" style="height: 28px" class="form-control" />
                            <span class="input-group-addon">
                                <img src="../images/DwnArro.png" style="width: 17px; height: 21px" />
                            </span>
                        </div>
                        <div id="DDL_Buyer" class="Stylemultiselect" style="width: 175px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                            <div id="BindBuyerName" style="width: 175px; height: 285px; overflow: auto; z-index: 9990; margin-left: 11px; position: relative; 
                                    font-family: Calibri; font-size: 13px">
                                <input type="checkbox" id="BuyerSelAll" class="txtBuyer" />
                                Select All<br />
                            </div>
                        </div>
                    </div>--%>


                    </td>
                    <td>
                        <div class="select-editable">
                            <select id="DLL_Brand">
                            </select>
                        </div>
                    </td>
                    <td>
                        <div class="select-editable">
                            <select id="Dll_Style">
                            </select>
                            <input type="text" id="txtStyle" />
                        </div>

                    </td>
                    <td>
                        <div class="select-editable">
                            <select id="Dll_KeyNumber">
                            </select>
                            <input type="text" id="txtkeynumber" />
                        </div>
                    </td>
                    <td>
                        <div class="select-editable">
                            <select id="DDLFabric"  style="display:none;" >
                            </select>
                             <input type="text" id="txtFabric" />
                        </div>
                        <div style="padding-left: 50px;display:none" id="DVLnkMore"><a href="javascript:void(0)" id="LnkMore">More.. </a></div>
                    </td>
                </tr>
            </tbody>
        </table>



        <table id="tblPO" style="float: right; margin-top: -24px; margin-right: 770px">
            <tr>
                <td><%--style="padding-left: 754px;"--%>
                    <div id="DvMain" class="pollSlider" style="display: none">
                        <table style="margin-top: 1px; width: 650px">
                            <tr>
                                <td style="width: 45px; color: black; font: bold 11px Arial,Helvetica;">PO No: </td>
                                <td style="width: 132px">
                                    <div class="select-editable" style="height: 22px;">
                                        <select id="DDL_PONO" style="width: 120px; height: 20px; color: black"></select>
                                    </div>
                                </td>
                                <td style="color: black; width: 100px; padding-left: 10px;">
                                    <input type="radio" name="FilterKeyandStyle" id="chkKeyNumber" value="0" checked="checked" />
                                    <label style="font: bold 11px Arial,Helvetica;">Key Number </label>
                                </td>
                                <td style="width: 50px;">
                                    <input type="radio" name="FilterKeyandStyle" id="chkStyle" value="1" />
                                    <label style="font: bold 11px Arial,Helvetica;">Style </label>
                                </td>
                                <td style="color: black">
                                    <input type="text" id="txtKeynoAndStyle" class="txtarea1" style="resize: none; height: 20px; width: 250px" /></td>
                                <td style="padding-left: 10px">
                                    <input type="button" value="Refresh" class="btn btn-block btn-primary" id="btnClear" style="padding-left: 1px; width: 48px; font-size: 12px; padding-top: 0px; padding-bottom: 1px;" />
                                </td>
                            </tr>


                        </table>
                    </div>
                </td>
            </tr>
        </table>
    </div>
    <%--   <br id="Br1" style="display: none" />
    <br id="Br2" style="display: none" />--%>
    <div style="width: 98%; background-color: #DFEFFC; height: 36px; margin-bottom: 0px; border-top-left-radius: 4px; border-top-right-radius: 4px; border: 1px solid #a6c9e2;">
        <table style="width: 96%; left: 0px; margin-left: -54px;">
            <tr>
                <td style="width: 0%">
                    <table style="margin-top: 7px; width: 568px;">
                        <tr>
                            <td style="width: 90px">
                                <label id="lblGropBy" class="label label-success" style="margin-left: 3px;">Group by</label>
                                 <input type="checkbox" id="chkPremises" value="Premises" class="chkbx" name="Premises" title="Premises" />
                            </td>
                            <td style="width: 90px" align="center">
                               
                            </td>
                            <td style="width: 90px" align="center">
                                <input type="checkbox" id="chkBuyrName" value="BuyerName" class="chkbx" name="BuyerName" title="Buyer Name" /></td>
                            <td style="width: 90px" align="center">
                                <input type="checkbox" id="chkBrand" value="Brand" class="chkbx" name="Brand" title="Brand" /></td>
                            <td style="width: 90px" align="center">
                                <input type="checkbox" id="chkStyel" value="StyleNo" class="chkbx" name="StyleNo" title="StyleNo" />
                            </td>
                                  <td style="width: 90px" align="center">
                               
                            </td>
                            <td align="center">
                                <input type="checkbox" id="chkMerchant" value="Merchant" class="chkbx" name="Merchant" title="Merchant" /></td>
                        </tr>
                    </table>

                </td>
                <td style="width: 48%">
                    <div id="gg" style="width: 100%;">
                        <ul id="menu" style="margin-top: 7px;">
                        </ul>

                    </div>


                </td>
                <td style="width: 10%">
                    <img id="Mainprint" src="../images/Print.png" style="width: 29px; height: 29px;" onclick="MainPrint()" />
                    <img id="MainExcel" src="../images/Excel.png" style="width: 29px; height: 29px;" />
                </td>
            </tr>
        </table>
    </div>


    <div id="BudSummary" style="width: 98%;">

        <table id="JqGridBudSummery">
        </table>
        <div id="JqGriPagging"></div>

    </div>

        <div id="DvConfirm" style="display: none">
            <label id="Lblmsg">Do you want to append record in last Filter?</label>
        </div>



    <div id="DivStyle" style="display: none; width: 900px;">
        <table style="margin-bottom: 3px;">
            <tr>
                <td style="width: 60px">

                    <label>Style:</label>
                </td>
                <td>
                    <input id="txtsearchstyle" type="text" style="width: 120px; height: 28px;" class="form-control" />
                </td>
                <td style="width: 73%"></td>
                <td>
                    <input type="button" id="btnSearchStyle" value="View" class="btn btn-block btn-primary" style="width: 57px;" />
                </td>
            </tr>
        </table>
        <table id="JqGridStyleWise"></table>
        <div id="JqGridStyleWisePagging"></div>
    </div>
    <%--    <div id="pollSlider-button">
        <label id="lblFilter">More..</label>
        <div id="DvMain" class="pollSlider">
            <table style="margin-top: 42px;">
                <tr>
                    <td style="width: 100px; color: black; font: bold 11px Arial,Helvetica;">PO No: </td>
                    <td style="">
                        <div class="select-editable">
                            <select id="DDL_PONO" style="width: 120px; color: black"></select>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td style="height: 6px;"></td>
                </tr>
                <tr>
                    <td style="color: black">
                        <input type="radio" name="FilterKeyandStyle" id="chkKeyNumber" value="0" checked="checked" />
                        <label style="font: bold 11px Arial,Helvetica;">Key Number </label>
                    </td>
                    <td rowspan="2" style="color: black">
                        <textarea id="txtKeynoAndStyle" class="txtarea" style="resize: none"></textarea></td>
                </tr>
                <tr>
                    <td style="color: black">
                        <input type="radio" name="FilterKeyandStyle" id="chkStyle" value="1" />
                        <label style="font: bold 11px Arial,Helvetica;">Style</label></td>
                </tr>
                <tr>
                    <td style="">
                        <input type="button" value="Search" class="btn btn-block btn-primary" id="btnMorefilter" /></td>
                </tr>
            </table>
        </div>
    </div>--%>
    <div id="PopBudsummary" style="display: none;">
        <span style="font-size: 13px; font-weight: bold; color: black">Shipment Detail </span>

        <img id="IMprint" src="../images/Print.png" style="width: 29px; height: 29px" onclick="Print()" />
        <img id="IExcel" src="../images/Excel.png" style="width: 29px; height: 29px" />

        <div id="print">
            <table id="JqGridBudSummaryPopup"></table>
            <div id="JqGridBudSummaryPagging"></div>
        </div>
    </div>


</asp:Content>


