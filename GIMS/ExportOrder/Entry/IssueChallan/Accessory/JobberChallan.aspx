<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_Entry_IssueChallan_Accessory_JobberChallan" Codebehind="JobberChallan.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="../../../../css/IssueChallan/ChallanJobber.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="../../../../JS/Issuechallan/ChallanJobber_Js/ChallanJobber-1.4.js"></script>

    <link href="../../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <script src="../../../../JS/CommnUserControl/jquery.jqGrid.min.js"></script>
    <script src="../../../../JS/CommnUserControl/grid.locale-en.js"></script>
    <link href="../../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    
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
    </style>

    <script>

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HUName" />
    <input type="hidden" id="HCompanyName" />
    <input type="hidden" id="HsoftUserName" />
    <input type="hidden" id="HCompID" />
    <input type="hidden" id="HFactory" />
    <input type="hidden" id="HCompany" />
    <input type="hidden" id="HUsername" />
    <input type="hidden" id="HCompname" />
    <input type="hidden" id="HMatType" />
    <input type="hidden" id="HMode" />

    <input type="hidden" id="HSplitPer" />
    <input type="hidden" id="HTransferPer" />
    <input type="hidden" id="HdaysRight" />

    <table style="margin-bottom: 0px" class="tableshadow">
        <tr style="box-shadow: 1px 1px 5px #CCC; border-radius: 2px; border: 1px solid #CCC;">
            <td colspan="2">
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 745px;">
                            <span>
                                <label class="lblTnaGen" style="font-size: 17px">Issue Challan Against Jobber</label>
                            </span>
                            <span style="padding-left: 20px; font-weight: bold;">Challan No :  
                            <label id="LblChallanNo">XXXXXXXXX</label>
                            </span>

                            <span style="padding-left: 20px; font-weight: bold;">Challan Date :  
                            <input type="text" id="txtChallanDt" style="width: 75px; font-family: Calibri; background-color: #e6f7fc; border: 1px solid #d4f5ff;" readonly="readonly" />
                            </span>
                        </td>
                        <td>
                            <table>
                                <tr>
                                    <td style="width: 292px; text-align: right" colspan="2">
                                        <input type="button" id="btnADD" class="ButtonNormal" value="Add" />
                                        <input type="button" id="btnEDIT" class="ButtonNormal" value="Modify" />
                                        <input type="button" id="btnOpen" style="" class="ButtonNormal" value="Open" hidden="hidden" />
                                        <input type="button" id="btnPrint" class="ButtonNormal" value="Print" hidden="hidden" />
                                        <input type="button" id="btnSave" class="ButtonNormal" value="Save" />
                                        <input type="button" id="btnUpdate" style="display: none" class="ButtonNormal" value="Update" />


                                    </td>

                                </tr>
                            </table>

                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td  colspan="2">
                <input type="checkbox" id="cb1" checked="checked" class="XpandCheck" /><label for="cb1" class="Classlabel" style="display: block; width: 97%;" id="CollapseExpad1"> Filter  </label>
            </td>
        </tr>
        <tr>
            <td style="vertical-align: top">
                <div id="FilterArea">
                    <table style="height: 100%; width: 100%; border-right: 2px solid #b8c6b8">

                        <tr>
                            <td>
                                <label class="custom-select">
                                    <select id="DDLType" style="width: 132px;">
                                        <option value="Process">Process</option>
                                        <option value="Grey">Grey</option>
                                    </select>
                                </label>
                            </td>
                            <td>
                                <label class="custom-select">
                                    <select id="DDLStatus" style="width: 132px;">
                                        <option value="0">Fresh</option>
                                        <option value="1">Returnable</option>
                                        <option value="2">Reprocessing</option>
                                        <option value="3">Reject</option>
                                        <option value="4">Inter Transfer</option>
                                    </select>
                                </label>
                            </td>
                            <td>
                                <label class="custom-select">
                                    <select id="DDLPurchaseType" style="width: 132px;">
                                        <option value="0">-Purchase Type-</option>
                                    </select>
                                </label>
                            </td>
                            <td style="">
                                <label class="custom-select">
                                    <select id="DDLIssueTo" style="width: 132px;">
                                        <option value="0">Processor</option>
                                        <option value="1" selected="selected">Jobber</option>
                                        <option value="2">Other</option>
                                    </select>
                                </label>

                            </td>
                            <td>
                                <label class="custom-select">
                                    <select id="DDLParty" style="width: 132px;">
                                        <option value="0">-Issue ToParty-</option>
                                    </select>
                                </label>
                            </td>
                            <td></td>
                            <td></td>
                        </tr>
                        <tr>
                            <td>
                                <label class="custom-select">
                                    <select id="DDLBuyer" style="width: 132px;">
                                        <option value="0">-Buyer-</option>
                                    </select>
                                </label>
                            </td>
                            <td>
                                <label class="custom-select">
                                    <input type="hidden" id="HStyleId" />
                                    <div class="select-editable" style="width: 129px; border-radius: 3px;">

                                        <select id="DDLStyle" name="D2" style="width: 130px; border-radius: 3px;">
                                            <option style="display: none"></option>
                                        </select>
                                        <input id="txtStyleNO" type="text" value="-Style-" onfocus="if(this.value.trim()=='-Style-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Style-';" onclick="this.select();" />
                                    </div>
                                    <div id="DDL_Style" class="MainDdl" style="width: 175px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                                        <div id="DVStyle" style="width: 175px; height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px" class="MainDiv">
                                            <input id="StyleNoSelAll" onchange="CheckedStyleAll();" type="checkbox" />Select All
                                        <br />
                                        </div>
                                    </div>


                                </label>
                            </td>
                            <td>
                                <label class="custom-select">
                                    <div class="select-editable" style="width: 129px; border-radius: 3px;">
                                        <select id="DDLKeyNumber" name="D2" style="width: 130px; border-radius: 3px;">
                                            <option style="display: none"></option>
                                        </select>
                                        <input id="txtKeyNumber" type="text" value="-Key Number-" onfocus="if(this.value.trim()=='-Key Number-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Key Number-';" onclick="this.select();" />

                                    </div>
                                    <div id="DDL_KeyNumber" class="MainDdl" style="width: 150px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                                        <div id="DVKeyNumber" style="width: 150px; height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px" class="MainDiv">
                                            <input id="KeyNumberSelAll" onchange="CheckedKeyNumberAll();" type="checkbox" />
                                            Select All<br />
                                        </div>
                                    </div>

                                </label>

                                <td>

                                    <label class="custom-select">
                                        <div class="select-editable" style="width: 129px; border-radius: 3px;" id="_mainRef">
                                            <select id="DDLReference" name="D2" style="width: 130px; border-radius: 3px;">
                                                <option style="display: none"></option>
                                            </select>
                                            <input id="txtReference" type="text" value="-Reference No-" onfocus="if(this.value.trim()=='-Reference No-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Reference No-';" onclick="this.select();" />

                                        </div>
                                        <div id="DDL_Reference" class="MainDdl" style="width: 200px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                                            <div id="DVReference" style="width: 200px; height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px" class="MainDiv">
                                                <input id="KeyReferenceSelAll" onchange="CheckedReferenceAll();" type="checkbox" />
                                                Select All<br />
                                            </div>
                                        </div>

                                    </label>
                                </td>
                            <td></td>
                            <td rowspan="2">
                                <input type="button" id="BtnRemarks" class="ButtonNormal" style="width: 150px" value="Remarks" />
                                <div id="DivBigRemarks" style="display: none; resize: none" align="center" class="MainDiv MainDdl">
                                    <textarea id="TxtRemarks" cols="50" rows="10" style="resize: none"></textarea>
                                </div>
                            </td>
                            <td></td>
                            <td>&nbsp;</td>
                        </tr>

                        <tr>
                            <td>
                                <input type="hidden" id="HAccId" />

                                <label class="custom-select">
                                    <div class="select-editable" style="width: 129px; border-radius: 3px;">
                                        <select id="DDLAccessory" name="D2" style="width: 130px; border-radius: 3px;">
                                            <option style="display: none"></option>
                                        </select>
                                        <input id="txtAccessory" type="text" value="-Accessory-" onfocus="if(this.value.trim()=='-Accessory-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Accessory-';" onclick="this.select();" />

                                    </div>
                                    <div id="DDL_Accessory" class="MainDdl" style="width: 150px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                                        <div id="DVAccessory" style="width: 150px; height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px">
                                            <input id="AccessorySelAll" onchange="CheckedAccessoryAll();" type="checkbox" />
                                            Select All<br />
                                        </div>
                                    </div>

                                </label>
                            </td>
                            <td>
                                <input type="hidden" id="HTypeId" />
                                <label class="custom-select">
                                    <div class="select-editable" style="width: 129px; border-radius: 3px;">
                                        <select id="DDLMatType" name="D2" style="width: 130px; border-radius: 3px;">
                                            <option style="display: none"></option>
                                        </select>
                                        <input id="txtMatType" type="text" value="-Type-" onfocus="if(this.value.trim()=='-Type-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Type-';" onclick="this.select();" />

                                    </div>
                                    <div id="DDL_MatType" class="MainDdl" style="width: 150px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                                        <div id="DVMatType" style="width: 150px; height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px">
                                            <input id="MatTypeSelAll" onchange="CheckedMatTypeAll();" type="checkbox" />
                                            Select All<br />
                                        </div>
                                    </div>

                                </label>
                            </td>
                            <td>
                                <input type="hidden" id="HSizeId" />
                                <label class="custom-select">
                                    <div class="select-editable" style="width: 129px; border-radius: 3px;">
                                        <select id="DDLSize" name="D2" style="width: 130px; border-radius: 3px;">
                                            <option style="display: none"></option>
                                        </select>
                                        <input id="txtSize" type="text" value="-Size-" onfocus="if(this.value.trim()=='-Size-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Size-';" onclick="this.select();" />

                                    </div>
                                    <div id="DDL_Size" class="MainDdl" style="width: 150px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                                        <div id="DVSize" style="width: 150px; height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px">
                                            <input id="SizeSelAll" onchange="CheckedSizeAll();" type="checkbox" />
                                            Select All<br />
                                        </div>
                                    </div>

                                </label>

                            </td>
                            <td>
                                <input type="hidden" id="HColourId" />
                                <label class="custom-select">
                                    <div class="select-editable" style="width: 129px; border-radius: 3px;">
                                        <select id="DDLColour" name="D2" style="width: 130px; border-radius: 3px;">
                                            <option style="display: none"></option>
                                        </select>
                                        <input id="txtColour" type="text" value="-Colour-" onfocus="if(this.value.trim()=='-Colour-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Colour-';" onclick="this.select();" />

                                    </div>
                                    <div id="DDL_Colour" class="MainDdl" style="width: 150px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                                        <div id="DVColour" style="width: 150px; height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px">
                                            <input id="ColourSelAll" onchange="CheckedColourAll();" type="checkbox" />
                                            Select All<br />
                                        </div>
                                    </div>

                                </label>
                            </td>
                            <td>
                                <label class="custom-select">
                                    <select id="DDLProcess" name="D2" style="width: 130px; border-radius: 3px;">
                                        <option value="0">-Process-</option>
                                    </select>
                                </label>
                            </td>
                            <td>&nbsp;</td>
                        </tr>

                        <tr>
                            <td colspan="4"></td>
                            <td>&nbsp;</td>
                            <td>&nbsp;</td>
                            <td>
                                 <input type="button" id="BtnExecute" value="Execute" class="btnNew BtnExecute" />

                            </td>
                        </tr>

                    </table>
                </div>
            </td>
        </tr>
               <tr>
                <td colspan="2">
                    <input type="checkbox" id="cb2" class="XpandCheck" disabled="disabled" />
                    <label for="cb2" class="Classlabel" style="display: block; width: 97%;" id="CollapseExpad2"> Entry Area  </label>
                </td>
            </tr>
        <tr>
            <td colspan="2">
                <div  id="EntryArea" style="width: 100%; box-shadow: 1px 1px 5px #CCC; border-radius: 2px; border: 1px solid #CCC; height: 300px">
                    <table id="GrdIssueChallan"></table>
                    <div id="GrdIssueChallanpaging"></div>

                    <div style="display: none">
                        <table id="GrdIssueChallanDetail"></table>
                        <div id="GrdIssueChallanDetailpaging"></div>
                    </div>

                </div>
            </td>
        </tr>
    </table>
    <div id="wait">
        <div style="height: 100px">
            <br />
            <br />
            <img src="../../../../images/updateProgress.gif" />

            <br />
            Please Wait While Loading Data ...
        </div>
    </div>

    <div id="DialogStock" style="display: none">
        <div id="DvStock">
        </div>
        <table id="GrdGrnwise" style="display: none"></table>
        <table id="GrdGrnwiseAll" style="display: none"></table>


    </div>
    <div id="DialogOpen" style="display: none">
        <table style="width: 400px">
            <tr>
                <td style="width: 110px">
                    <input type="text" id="TxtParty" value="Party" onfocus="if(this.value.trim()=='Party') this.value='';" onblur="if(this.value.trim()=='') this.value='Party';" onclick="this.select();" class="TextNormal" />
                </td>
                <td style="width: 110px">
                    <input type="text" id="TxtBuyer" value="Buyer" onfocus="if(this.value.trim()=='Buyer') this.value='';" onblur="if(this.value.trim()=='') this.value='Buyer';" onclick="this.select();" class="TextNormal" />
                </td>
                <td style="width: 110px">
                    <input type="text" id="TxtStyle" value="Style" onfocus="if(this.value.trim()=='Style') this.value='';" onblur="if(this.value.trim()=='') this.value='Style';" onclick="this.select();" class="TextNormal" />
                </td>
                <td>

                    <label class="custom-select">
                        <div class="select-editable" style="width: 129px; border-radius: 3px;">

                            <select id="DDLChallnNo" name="ChallanNo" style="width: 130px; border-radius: 3px;">
                                <option style="display: none"></option>
                            </select>
                            <input id="txtChallanNo" type="text" value="Challan No" onfocus="if(this.value.trim()=='Challan No') this.value='';" onblur="if(this.value.trim()=='') this.value='Challan No';" onclick="this.select();" />

                        </div>
                    </label>
                </td>
                <td align="right">
                    <input type="button" id="BtnShowChallan" class="ButtonNormal" value="Show" />
                </td>
            </tr>

            <tr>
                <td colspan="5" class="auto-style1">
                    <table id="GrdOpenGrid"></table>
                    <div id="GrdOpenGridpaging"></div>
                </td>
            </tr>
        </table>
    </div>

    <div id="DvConfirm" style="overflow: hidden; display: none">
        <h5>Are you sure?</h5>
    </div>
    <%--    <div id="DvBreakQty">
        <input type="text" id="TxtBreakQty" style="font-family: Calibri; font-size: 12px; width:60px;text-align:right" onkeypress="return restrictInput(this, event,  integerOnly,3);" />
         <input type="button" id="BtnBreak" value="Break" style="font-family: Calibri; font-size: 12px; width:80px" />

    </div>--%>
</asp:Content>

