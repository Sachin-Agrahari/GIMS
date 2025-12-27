<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_Report_LinePlan_LinePlanDateWise_Master" Codebehind="LinePlanDateWise_Master.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js"></script>
    <script src="/JS/Production/LineWiseEntry/LinePlandateWise-3.2.js"></script>
    <link href="../../../Fabric%20Details%20(UI%20Grid)/Img/font-awesome-4.7.0/css/font-awesome.min.css" rel="stylesheet" />

    <style type="text/css">
        .ui-state-default, .ui-widget-content .ui-state-default, .ui-widget-header .ui-state-default {
            font-weight: normal !important;
            color: #2e6e9e;
        }

        ul {
            list-style-type: none;
            margin: 0;
            padding: 0;
            width: 100%;
            background-color: #f1f1f1;
        }

        #div_CellClick li a {
            display: block;
            color: #000;
            padding: 8px 16px;
            text-decoration: none;
            font-size: 12px;
        }
        /* Change the link color on hover */
        li a:hover {
            background-color: #accfea;
            color: white;
        }

        .ContextMenuStyle {
            display: none;
            font-family: Calibri;
            font-size: 11px;
            width: 400px;
            position: fixed;
            background-color: whitesmoke;
            height: 350px;
            padding-left: 10px;
            border-radius: 5px;
        }

        .borderT {
            border-top: solid;
        }

        .change {
            font-family: Calibri;
            font-size: 12px;
            width: 70px;
            border: 1px solid #14B8BD;
        }

        #wrapper:before {
            content: '';
            float: left;
            height: 100%;
        }

        #wrapper {
            height: 100%;
            overflow-y: hidden;
            overflow-x: hidden;
        }

        #content {
            position: relative;
            height: 600px;
            width: 150%;
        }

            #content:after {
                content: '';
                display: block;
                clear: both;
            }

        .scroll {
            /*position: absolute;*/
            max-height: 490px;
            width: 1250px;
            overflow-y: auto;
        }

        .temp {
            height: 1000px;
        }

        .boy {
            font-size: 10px;
            font-family: "Helvetica Neue", "Lucida Grande", "Segoe UI", Arial, Helvetica, Verdana, sans-serif;
            margin: 0px;
            padding: 0px;
        }


        .trans {
            font-weight: bold;
            /* -ms-transform: rotate(270deg);
            -webkit-transform: rotate(270deg);
            transform: rotate(270deg);
            max-width: 60px;*/
            /*writing-mode:vertical-rl;*/
            writing-mode: vertical-lr;
            -webkit-transform: rotate(-180deg);
            -moz-transform: rotate(-180deg);
        }

        .HasTD {
            background-image: url('../../../images/hash.JPG');
            background-position-x: right;
        }


        .special {
            cursor: pointer;
        }

        .tooltips {
            position: relative;
            /* display: inline;*/
            display: block;
            top: 0;
            left: 0;
            right: 0;
            bottom: 0;
        }

            .tooltips span {
                position: absolute;
                width: 150px;
                color: #080808;
                background: #ffc;
                border: 2px solid #6D6D6D;
                height: 230px;
                line-height: 10px;
                /*text-align: center;*/
                visibility: hidden;
                border-radius: 6px;
            }

                .tooltips span:before {
                    content: '';
                    position: absolute;
                    top: 100%;
                    left: 30%;
                    margin-left: -12px;
                    width: 0;
                    height: 0;
                    border-top: 12px solid #6D6D6D;
                    border-right: 12px solid transparent;
                    border-left: 12px solid transparent;
                }

                .tooltips span:after {
                    content: '';
                    position: absolute;
                    top: 100%;
                    left: 30%;
                    margin-left: -8px;
                    width: 0;
                    height: 0;
                    border-top: 8px solid #ffc;
                    border-right: 8px solid transparent;
                    border-left: 8px solid transparent;
                }

        :hover.tooltips span {
            visibility: visible;
            opacity: 2.8;
            bottom: 20px;
            left: 30%;
            margin-left: -40px;
            z-index: 999;
        }


        .tooltipsTop {
            position: relative;
            /*display: inline;*/
            display: block;
            top: 0;
            left: 0;
            right: 0;
            bottom: 0;
        }

            .tooltipsTop span {
                position: absolute;
                width: 150px;
                color: #080808;
                background: #ffc;
                border: 2px solid #6D6D6D;
                height: 230px;
                line-height: 10px;
                /*text-align: center;*/
                visibility: hidden;
                border-radius: 6px;
            }

                .tooltipsTop span:before {
                    content: '';
                    position: absolute;
                    top: 30%;
                    left: 0;
                    margin-left: -12px;
                    width: 0;
                    height: 0;
                    border-top: 12px solid transparent;
                    border-bottom: 12px solid transparent;
                    border-right: 12px solid #6D6D6D;
                }

                .tooltipsTop span:after {
                    content: '';
                    position: absolute;
                    top: 30%;
                    left: 0%;
                    margin-left: -8px;
                    width: 0;
                    height: 0;
                    border-top: 8px solid transparent;
                    border-bottom: 8px solid transparent;
                    border-right: 8px solid #ffc;
                }

        :hover.tooltipsTop span {
            visibility: visible;
            opacity: 2.8;
            bottom: -150px;
            /*left: 50%;*/
            margin-left: 5px;
            z-index: 9999;
        }


        #toolTip {
            display: none;
            position: absolute;
            right: -250px;
            width: 200px;
            margin-top: -4px;
            border: 1px solid #c93;
            padding: 10px 12px;
            background-color: #ffc;
            font-size: 12px;
            font-family: "Helvetica Neue", "Lucida Grande", "Segoe UI", Arial, Helvetica, Verdana, sans-serif;
        }

            #toolTip p {
                padding: 10px;
            }


        #tailShadow {
            background-color: transparent;
            width: 4px;
            height: 4px;
            position: absolute;
            top: 16px;
            left: -8px;
            z-index: -10;
            box-shadow: 0px 0px 8px 1px black;
            -moz-box-shadow: 0px 0px 8px 1px black;
            -webkit-box-shadow: 0px 0px 8px 1px black;
        }

        #tail1 {
            width: 0px;
            height: 0px;
            border: 10px solid;
            border-color: transparent #73a7f0 transparent transparent;
            position: absolute;
            top: 8px;
            left: -20px;
        }

        #tail2 {
            width: 0px;
            height: 0px;
            border: 10px solid;
            border-color: transparent #ffc transparent transparent;
            position: absolute;
            left: -18px;
            top: 8px;
        }

        .cDate {
            font-family: Calibri;
            width: 70px;
            border: 1px solid #86bce8;
            height: 22px;
            border-radius: 3px;
        }

        #personDataTable {
            text-align: left;
            position: relative;
            border-collapse: collapse;
        }

            #personDataTable > td {
                padding: 0.25rem;
            }

            #personDataTable tr.red th {
            }

            #personDataTable tr.green th {
            }

            #personDataTable tr.purple th {
                background: purple;
                color: white;
            }

            #personDataTable thead {
                background: #c0c0c0;
                position: sticky;
                top: 0;
                box-shadow: 0 1px 1px 1px rgba(0, 0, 0, 0.4);
                z-index: 1;
            }

            #personDataTable th {
                background: #c0c0c0;
                box-shadow: 0 1px 1px 1px rgba(0, 0, 0, 0.4);
            }

        .CHead {
            font-family: Calibri;
            font-weight: bold;
        }

        .TxtSmall {
            text-align: right;
            width: 20px;
            font-family: Calibri !important;
            font-size: 12px !important;
            display: inline;
        }

        .CoutDated {
            margin: -3px;
        }

            .CoutDated::after {
                content: "*";
                color: red;
                font-size: 15px;
                vertical-align: bottom !important;
            }

        .CAbouttoReach::after {
            content: "#";
            color: red;
            font-size: 12px;
        }

        .CLock::after {
            content: "\f023";
            ;
            color: red;
            font-size: 12px;
        }

        .blink_me {
            animation: blink 1s linear infinite;
        }

        @keyframes blink {
            50% {
                opacity: 0;
            }
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <input type="hidden" id="HComcode" />
    <input type="hidden" id="HUserName" />
    <input type="hidden" id="Hid" />
    <input type="hidden" id="HLineNo" />
    <input type="hidden" id="HKEyNo" />
    <input type="hidden" id="FRKey" />
    <input type="hidden" id="OPCost" />
    <input type="hidden" id="SMV" />
    <input type="hidden" id="EFF" />
    <input type="hidden" id="TxtPlanCompcode" />
    <input type="hidden" id="TxtPlanDate" />
    <input type="hidden" id="TxtPlanLine" />

    <input type="hidden" id="HCurrStyleId" value="0" />
    <input type="hidden" id="HCurrKey_Number" value="" />


    <table style="margin-top: -10px;">
        <tr id="TRFilter1">
            <td>
                <table style="font-weight: normal; width: 95%; margin-bottom: -15px;">
                    <tr>
                        <td style="width: 50px;"><b>Premises:-</b>
                        </td>

                        <td style="width: 175px;">
                            <div id="DDLPremises"></div>
                        </td>
                        <td style="width: 70px;">
                            <input type="text" id="txtFrom" class="cDate" />
                        </td>
                        <td style="width: 400px;"><b>To </b>
                            <input type="text" id="txtTo" class="cDate" />
                        </td>


                        <td>
                            <input type="button" id="BtnShow" class="btnNew" value="Show" />
                              <input type="button" id="BtnAddPlan" class="btnNew" value="Add Plan" />
                            
                            <%--
                                 <input type="button" id="BtnAddLearningPlan" class="btnNew" value="Add Plan with Learning Curve" style="width:180px;" />
                      --%>


                        </td>
                        <td>
                            <img src="../../../images/Save-icon.png" width="35px" alt="Save" id="ImgSave" style="display: none;" title="Save Plan" />

                            <img src="../../../images/Redu.png" width="35px" alt="Undo moved data" id="ImgUndo" title="Undo moved plan" />
                            <img src="../../../images/Undo.png" width="35px" alt="Redu moved data" id="ImgRedu" title="Redu moved plan" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr id="TRFilter2" style="display: none">
            <td>
                <table style="font-weight: normal; width: 95%">
                    <tr>
                        <td style="width: 50px;"></td>

                        <td></td>


                        <td></td>
                        <td></td>


                        <td style="width: 500px;"></td>
                        <td>
                            <img src="../../../images/Print.png" id="ImgPrint" style="width: 25px; height: 25px;" title="Print" />

                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table id="TblStyleTooltip" style="font-family: Calibri; font-size: 14px; width: 100%">
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <div class="scroll" id="DVPrint">
                    <table id="personDataTable" border="1" cellpadding="2" cellspacing="2" class="boy" style="border-collapse: collapse;">
                    </table>
                </div>
            </td>
        </tr>

    </table>
    <div id="dialog" title="" style="display: none">
        Are you sure transfer to GIMS ?
    </div>
    <div id='contextMenu' class="ContextMenuStyle">
        <table style='width: 370px; border: 1px solid black; border-top: none; border-left: none; border-right: none'>

            <tr>
                <td style='text-align: left; font-weight: bold' colspan="5">Pending Planning</td>
                <td style='text-align: left; width: 40px; font-weight: bold'>
                    <input type='text' id='TxtMultiSearch' onkeypress='Multisearch(event,this);' /></td>
            </tr>
        </table>


        <table style='width: 370px; border: 1px solid black; border-top: none; border-left: none; border-right: none'>
            <tr>
                <td style='text-align: left; width: 80px; font-weight: bold'>Buyer</td>
                <td style='text-align: left; width: 90px; font-weight: bold'>STYLE#</td>
                <td style='text-align: Center; width: 80px; font-weight: bold'>Key#</td>
                <td style='text-align: right; width: 40px; font-weight: bold'>Order Qty </td>
                <td style='text-align: right; width: 40px; font-weight: bold'>Plan Qty</td>
                <td style='text-align: right; width: 40px; font-weight: bold'>Bal. Qty </td>
            </tr>
        </table>
        <div id="DivBalance">

            <%--      <table>
                    <tr>
                        <td style='font-family: Calibri; font-size: 11px'>
                            <input type='radio' id='RdstylePlan' name='Rdstyle' value='0' checked="checked" />
                            Style
                                  <input type='radio' id='RdFRstylePlan' name='Rdstyle' value='1' />
                            FR Style
                        </td>
                    </tr>
                </table>--%>

            <div id='DvPlanQtyDet' style='overflow-y: scroll; height: 250px'>
            </div>


        </div>

    </div>
    <div id="toolTip" class='tooltip' style="display: none;">
        <div id="DvMain"></div>
        <div id="tailShadow"></div>
        <div id="tail1"></div>
        <div id="tail2"></div>
    </div>
    <div id="div_CellClick" style="display: none; background-color: white; text-align: left; border: 1px solid; width: 200px; height: 150px; font-size: 10px"
        onmouseleave="DivMouseOut(event)">
    </div>
    <div id="dialogMerge" title="" style="display: none; width: 500px">
        <%--<b>Are you sure to merge ?   </b>--%>

        <table style="font-family: Calibri; font-size: 12px; font-weight: bold; width: 500px">
            <tr>
                <td>&nbsp;</td>
                <td>Plan Date : &nbsp;&nbsp;&nbsp;<label id="LblPlanDate"></label></td>
                <td></td>
                <td>Line No:&nbsp;&nbsp;&nbsp;
                    <label id="LblLineNo"></label>
                </td>
                <td></td>

                <td>&nbsp;</td>

            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Operator :</td>
                <td>
                    <label style="width: 40px; text-align: right" id="lblOperatorHour" />
                </td>
                <td>&nbsp; </td>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">SMV :</td>
                <td>
                    <label style="width: 40px; text-align: right" id="lblSMV" />
                </td>

                <td></td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Curr. Hour :</td>
                <td>
                    <label style="width: 40px; text-align: right" id="lblCurHour" />
                </td>
                <td>&nbsp;</td>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Estimated Hour :</td>
                <td>
                    <input type="text" id="TxtCustomHour" class="textNumeric" style="width: 40px;" onkeypress="return restrictInput(this, event,  'integerOnly',5);" />

                    <label style="width: 40px; color: red; text-align: right" id="lblReqHour">
                    </label>



                </td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Curr. Cost :</td>
                <td>
                    <label style="width: 40px; text-align: right" id="lblCCost" />
                </td>
                <td>&nbsp;</td>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Ess. Cost :</td>
                <td>
                    <label style="width: 40px; color: red; text-align: right" id="lblECost" />
                </td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold" colspan="5">

                    <label style="display: none">Complete Line<input type="checkbox" name="CompleteLine" checked="checked" /></label>
                    <label style="display: none">
                        <input type="radio" name="OverTime" value="0" /><%--With OverTime--%>
                         Single Date
                    </label>
                    <label style="display: none">
                        <input type="radio" name="OverTime" value="1" checked="checked" />
                        <%--Continue--%>
                            Multiple Date

                    </label>
                    Original Qty:
                    <input type="text" id="TxtMovableQty" class="textNumeric" style="width: 40px;" disabled="disabled" />
                    &nbsp;&nbsp;
                    Custom Plan Qty:
                    <input type="text" id="TxtCustomPlanQty" class="textNumeric" style="width: 40px;" onkeypress="return restrictInput(this, event,  'integerOnly',5);" />


                </td>
            </tr>

        </table>

    </div>
    <div id="dialogConfirmMerge" title="" style="display: none">
        Are you sure to merge ?
    </div>
    <div id="dialogConfirmBreakPickQty" title="" style="display: none">
        <table>
            <tr>
                <td>
                    <label>
                        <input type="radio" id="RdMovedOnly" name="ProdContiNue" value="0" checked="checked" />Move Only</label>
                </td>
            </tr>

            <tr>
                <td>
                    <label>
                        <input type="radio" id="RdContinueprod" name="ProdContiNue" value="1" />Continue production in Line</label>
                </td>
            </tr>

            <tr>
                <td>
                    <label>
                        <input type="radio" id="RdDisContinueprod" name="ProdContiNue" value="2" />Break production in Line</label>
                </td>
            </tr>

            <%--             <tr>
                <td>
                   <label> <input type="radio" id="RdRecalculate" name="ProdContiNue" value="2" />Recalculate / Don’t Recalculate </label>
                </td>
            </tr>--%>
        </table>


    </div>
    <div id="DialogAddHourOperator" title="Change Hour/Operator" style="display: none">
        <center>
                <table width="480px">
                    <tr>
                        <td style="font-family: Calibri; font-size: 12px; font-weight: bold;width:100px">Hour :</td>
                        <td style="font-family: Calibri; font-size: 12px;width:60px">                                                      
                            <input type="text" style="width: 20px; border: 1px solid black; text-align: right" id="TxtChangeHour" onkeyup="AddHourChange();" /></td>
                        <td style="font-family: Calibri; font-size: 12px; font-weight: bold;width:100px">Operator :</td>
                        <td style="width:60px">
                            <input type="text" style="width: 40px; border: 1px solid black; text-align: right" id="TxtChangeOperator" onkeyup="AddoperatorChange();"/></td>
                        <td></td>
                        <td></td>
                    </tr>

                    <tr>
                        <td style="font-family: Calibri; font-size: 12px; font-weight: bold">
                            <label id="LblPreQty">Qty :</label>
                        </td>
                        <td  style="font-family: Calibri; font-size: 12px; font-weight: bold;text-align:right;padding-right:5px">
                            <label id="LblPreQtyvalue">0</label>
                        </td>
                        <td style="font-family: Calibri; font-size: 12px; font-weight: bold">
                            <label id="LblPreCost"> Cost(@hour) :</label>
                        </td>
                        <td  style="font-family: Calibri; font-size: 12px; font-weight: bold;text-align:right;padding-right:20px">
                            <label id="LblPreCostValue">0</label>
                        </td>
                        <td style="font-family: Calibri; font-size: 12px; font-weight: bold">
                            <label id="LblPrePCS"> Cost(@PCS) :</label>
                        </td>
                        <td  style="font-family: Calibri; font-size: 12px; font-weight: bold;text-align:right;padding-right:20px">
                            <label id="LblPrePCSValue">0</label>
                        </td>
                    </tr>
                    <tr id="TrCurrengtDet" style="display:none">
                        <td style="font-family: Calibri; font-size: 12px; font-weight: bold">
                            <label id="LblCurrQty">Current Qty :</label>
                        </td>
                        <td  style="font-family: Calibri; font-size: 12px; font-weight: bold;text-align:right;padding-right:5px">
                            <label id="LblCurrQtyvalue">0</label>
                        </td>
                        <td style="font-family: Calibri; font-size: 12px; font-weight: bold;">
                            <label id="LblPCurrCost">Cur. Cost(@hour) :</label>
                        </td>
                        <td  style="font-family: Calibri; font-size: 12px; font-weight: bold;text-align:right;padding-right:20px">
                            <label id="LblPCurrCostValue">0</label>
                        </td>
                        <td style="font-family: Calibri; font-size: 12px; font-weight: bold;">
                            <label id="LblPCurrPCS">Cur. Cost(@PCS) :</label>
                        </td>
                        <td  style="font-family: Calibri; font-size: 12px; font-weight: bold;text-align:right;padding-right:20px">
                            <label id="LblPCurrPCSValue">0</label>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="right" style="padding-right: 10px">
                            <input type="button" value="Ok" id="BtnAddHourOp" style="background-color: #1DADE6; border: 0px solid #1DADE6; width: 60px; height: 25px; border-radius: 5px" /></td>
                    </tr>
                </table>
            </center>
    </div>
    <div id="dlgAddEditPlan" style="display: none">
        <table>
            <tr>
                <td class="CHead">Premises</td>
                <td>
                    <div id="DDL_Premises"></div>
                </td>

            </tr>

            <tr id="TRLearningCurv">
                <td class="CHead">Learning Curve</td>
                <td>
                    <div id="DDL_LearningCurve"></div>
                </td>

            </tr>
            <tr>
                <td class="CHead">Style</td>
                <td>
                    <div id="DDL_Style"></div>
                </td>
            </tr>

            <tr>
                <td class="CHead">Key Number</td>
                <td>
                    <div id="DDL_KeyNumber"></div>
                </td>
            </tr>

            <tr>
                <td class="CHead">Desc.</td>
                <td>
                    <div id="DDL_Desc"></div>
                </td>
            </tr>
            <tr>
                <td class="CHead">Line</td>
                <td>
                    <div id="DDL_Line"></div>
                </td>
            </tr>
            <tr>
                <td class="CHead">From Date</td>
                <td>
                    <input type="text" id="TxtFromDate" class="cDate" style="width: 85px;" />
                </td>
            </tr>
            <tr>
                <td class="CHead">To Date</td>
                <td>
                    <input type="text" id="TxtToDate" class="cDate" style="width: 85px;" />
                </td>
            </tr>

             <tr>
                <td class="CHead">Operator /Eff</td>
                <td>
                    <input type="text" id="TxtOperator" class="textNumeric" style="width: 40px; border-color: #86bce8" onkeypress="return restrictInput(this, event,  'integerOnly',5);" />
                    <input type="text" id="TxtEff" class="textNumeric" style="width: 40px; border-color: #86bce8" onkeypress="return restrictInput(this, event,  'digitsOnly',0);" />

                    <label>
                        <input type="checkbox" id="ChkRecalculate" checked="checked" />Recalculate</label>
                </td>
            </tr>

            <tr>
                <td class="CHead">Plan Qty /Hour</td>
                <td>
                    <input type="text" id="TxtPlanQty" class="textNumeric" style="width: 40px; border-color: #86bce8" onkeypress="return restrictInput(this, event,  'integerOnly',5);" />
                    <input type="text" id="TxtHour" class="textNumeric" style="width: 40px; border-color: #86bce8" onkeypress="return restrictInput(this, event,  'integerOnly',5);" />
                    <label style="display: none">
                        <input type="checkbox" id="ChkHourAll" />Further dates</label>
                     <input type="button" id="BtnCalculate" value="Calculate" class="btnNew" />
                   
                        
                </td>
            </tr>

  



            <tr>
                <td class="CHead">Cost</td>
                <td>
                    <label id="LblPerPCSCost"></label>
                </td>
            </tr>

        </table>
    </div>
    <div id="dlgCostCompare" style="display: none">
        <label>
            <input type="radio" name="RdChoosePlan" value="1" checked="checked" />
        </label>
        <table id="TblCompare1" border="1" cellpadding="2" cellspacing="2" class="boy" style="border-collapse: collapse;">
        </table>

        <label>
            <input type="radio" name="RdChoosePlan" value="2" />
        </label>
        <table id="TblCompare2" border="1" cellpadding="2" cellspacing="2" class="boy" style="border-collapse: collapse;">
        </table>

        <label>
            <input type="radio" name="RdChoosePlan" value="3" />
        </label>
        <table id="TblCompare3" border="1" cellpadding="2" cellspacing="2" class="boy" style="border-collapse: collapse;">
        </table>
    </div>
    <div id="dialogConfirmAll" title="" style="display: none">
        <label id="Lblmsg">Do you want to replicate Details in complete Line ?</label>
    </div>
    <iframe id="print_frame" style="display: none"></iframe>

 
</asp:Content>

