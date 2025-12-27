<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_Entry_Requsition_Fabric_Sample_Requisition" Codebehind="Sample_Requisition.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript" src="/JS/scripts/jquery-1.11.1.min.js"></script>
    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>
    <script src="../../../../JS/Requision_Js/Fabric_Js/Sampling_Req-4.6.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <script src="../../../../JS/API/GetSetJQXCombo.js"></script>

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
            padding-left: 3px;
            font-weight: bold;
            font-style: normal;
            font-variant: normal;
            font-size: 11px;
            line-height: normal;
            font-family: Arial, Helvetica, sans-serif;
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

        .info {
            position: absolute;
            display: none;
            z-index: 105;
            width: 302px;
            height: 208px;
            background-color: #00a2e8;
            border: 1px solid white;
            color: white;
            font-weight: normal;
            padding: 8px;
            border-radius: 5px;
        }


        .sidenav {
            height: 100%;
            width: 0;
            position: fixed;
            z-index: 1;
            top: 0;
            left: 0;
            background-color: #111;
            overflow-x: hidden;
            transition: 0.5s;
            padding-top: 60px;
        }

            .sidenav a {
                padding: 8px 8px 8px 32px;
                text-decoration: none;
                font-size: 25px;
                color: #818181;
                display: block;
                transition: 0.3s;
            }

                .sidenav a:hover {
                    color: #f1f1f1;
                }

            .sidenav .closebtn {
                position: absolute;
                top: 0;
                right: 25px;
                font-size: 36px;
                margin-left: 50px;
            }

        @media screen and (max-height: 450px) {
            .sidenav {
                padding-top: 15px;
            }

                .sidenav a {
                    font-size: 18px;
                }
        }
    </style>


    <script>
        function openNav() {
            document.getElementById("mySidenav").style.width = "250px";
        }

        function closeNav() {
            document.getElementById("mySidenav").style.width = "0";
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <input type="hidden" id="HPurchaseType" />
    <input type="hidden" id="HCompcode" />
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
    <input type="hidden" id="HCurrSelRow" value="0" />
    <input type="hidden" id="HQuality" value="0" />
    <input type="hidden" id="HWidth" value="0" />

    <input type="hidden" id="HBuyer" value="0" />
    <input type="hidden" id="HStyle" value="0" />
    <input type="hidden" id="HKey_Number" value="" />
    <input type="hidden" id="HType" value="0" />

    <input type="hidden" id="HPrintRight" value="0" />
    <input type="hidden" id="HSaveRight" value="0" />
    <input type="hidden" id="HOrderQtyIncRight" value="0" />
    <input type="hidden" id="HActualPODate" />
    <input type="hidden" id="HMaxAllowedQty" value="0" />

  <%--      <div id="mySidenav" class="sidenav">
  <a href="javascript:void(0)" class="closebtn" onclick="closeNav()">&times;</a>
  <a href="#">About</a>
  <a href="#">Services</a>
  <a href="#">Clients</a>
  <a href="#">Contact</a>
</div>
   
<span style="font-size:30px;cursor:pointer" onclick="openNav()">&#9776; open</span>--%>

    <div style="width: 1000px;">
        <table style="width: 100%">
            <tr>
                <td colspan="6" style="font-size: 15px; font-family: Calibri; font-weight: bold; width: 100%">
                    <label id="LblMainheader">Fabric Requisition</label>

                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Req. No. : &nbsp;
                    <input type="checkbox" id="ChkEditReq" />
                    <label id="LblReqno" style="display: none"></label>
                    <input type="text" id="TxtReq_No" class="textNormal" disabled="disabled" />
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; 
                     Req Date :
                    <input type="text" id="TxtReqDate" class="txtCss" style="width: 80px;" readonly="readonly" disabled="disabled" />
                    <span style="float: right">

                        <input type="button" id="BtnAddMode" value="Add" class="btnNew" style="height: 31px; width: 75px" />
                        <input type="button" id="BtnModify" value="Modify" class="btnNew" style="height: 31px; width: 75px;" />
                        <input type="button" id="BtnPrint" value="Print" class="btnNew" style="height: 31px; width: 75px" />
                        <input type="button" id="BTnFinalSave" value="Save" class="btnNew" style="height: 31px; width: 75px" />
                    </span>
                    <hr />
                </td>
            </tr>
            <tr>
                <td colspan="6">
                    <input type="checkbox" id="cb1" checked="checked" class="XpandCheck" /><label for="cb1" class="Classlabel" style="display: block; width: 97%;" id="CollapseExpad1"> Fabric Detail  </label>
                </td>
            </tr>
            <tr>
                <td colspan="6">
                    <div id="DvPurchaseDet">
                        <table>
                            <tr>
                                <td class="HeadStyle">
                                    <label id="LblFabricType">Fabric Type</label>
                                </td>
                                <td>
                                    <div id="DvFabricType"></div>
                                </td>
                                <td class="HeadStyle">Purchase type</td>
                                <td>
                                    <div id="DvPurchaseType"></div>
                                </td>

                                <td class="HeadStyle">PO From</td>
                                <td>
                                    <div id="DvPOFrom"></div>
                                </td>

                                <td class="HeadStyle">Del. At</td>
                                <td>
                                    <div id="DvDelAt"></div>
                                </td>

                                <td class="HeadStyle">
                                    <div id="DvSamplingType" style="display: none">
                                        <label>
                                            <input type="radio" id="RdSampling" name="SamplingType" value="1" />
                                            Sampling</label>
                                        <label>
                                            <input type="radio" id="RdLabDipApproval" name="SamplingType" value="2" />
                                            Lab Dip Approval</label>
                                        <label>
                                            <input type="radio" id="RdStrikeOff" name="SamplingType" value="3" />
                                            Strike Off</label>
                                    </div>

                                </td>
                            </tr>
                        </table>
                    </div>
                </td>
            </tr>
            <tr>
                <td colspan="6">
                    <input type="checkbox" id="cb2" class="XpandCheck" checked="checked" /><label for="cb2" class="Classlabel" style="display: block; width: 97%;" id="CollapseExpad2"> Order Detail </label>
                </td>
            </tr>
            <tr>
                <td colspan="6">
                    <div id="DvOrderDetail">
                        <table style="width: 100%">
                            <tr>
                                <td class="HeadStyle">Buyer</td>
                                <td>
                                    <div id="DvBuyer"></div>
                                </td>
                                <td class="HeadStyle">Style</td>
                                <td>
                                    <div id="DvStyle"></div>
                                </td>
                                <td class="HeadStyle">Key Number</td>
                                <td>
                                    <div id="DvKeyNumber"></div>
                                </td>
                            </tr>

                            <tr>
                                <td class="HeadStyle">PO Coordinator</td>
                                <td>
                                    <div id="DvPOCoordinator"></div>
                                </td>
                                <td class="HeadStyle">Merchandiser</td>
                                <td>
                                    <div id="DvMerchandiser"></div>
                                </td>

                                <td colspan="2" align="right">
                                    <table>
                                        <tr>
                                            <td>

                                                <input type="button" id="BtnBigRemark" class="btnNew" value="Remark" />
                                                <div class="info" id="DVBigRemarks">
                                                    <img src="../../../../images/Del.png" alt="close"
                                                        style="float: right; margin-left: 94%; margin-top: -18px; position: absolute;" title="Close Remarks Window.." />
                                                    <textarea id="TxtBigRemarks" cols="35" rows="8" placeholder="Remark" style="font-family: cursive; resize: none"></textarea>

                                                </div>

                                            </td>
                                            <td>
                                                <input type="button" id="BtnAddMore" class="btnNew" value="Add Row" />
                                                <input type="button" id="BtnCopyRow" class="btnNew" value="Copy Row" style="display: none" />
                                                <input type="button" id="BtnDelete" class="btnNew" value="Delete Row" style="display: none" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>


                            </tr>

                        </table>
                    </div>
                </td>
            </tr>
            <tr>
                <td colspan="6">
                    <input type="checkbox" id="cb3" class="XpandCheck" /><label for="cb3" class="Classlabel" style="display: block; width: 97%;" id="CollapseExpad3"> Requisition Data  </label>
                </td>
            </tr>
            <tr>
                <td colspan="6">
                    <div id="DvRequisitionDet" style="display: none">
                        <table id="TblRequisition"></table>
                    </div>
                </td>
            </tr>
        </table>
    
        <div id="DvAddEditDialog" style="display: none;">
            <table style="width: 100%; max-width:955px" >
                <tr>
                    <td class="HeadStyle"></td>
                    <td class="HeadStyle" colspan="3"></td>
                    <td class="HeadStyle"></td>
                    <td class="HeadStyle"></td>
                    <td class="HeadStyle"></td>
                    <td class="HeadStyle" align="right" colspan="3">
                        <input type="button" id="BtnAddItemGrid" value="Add" class="btnNew" />
                    </td>

                </tr>
                <tr>
                    <td class="HeadStyle">
                        <label id="LblFabric">Fabric</label>
                    </td>
                    <td colspan="3">
                        <div id="DvItem"></div>
                    </td>
                    <td class="HeadStyle">
                        <label id="LblPrint">Print</label>
                    </td>
                    <td>
                        <div id="DvPrintType"></div>
                    </td>
                      <td class="HeadStyle">
                        <label id="LblQuality">Quality</label>
                    </td>
                    <td>
                        <div id="DvQualitySize"></div>
                    </td>
                </tr>
                <tr>
                    
                    <td class="HeadStyle">Colour</td>
                    <td colspan="3">
                        <div id="DvColour"></div>
                    </td>
                    
                      <td class="HeadStyle">Process</td>
                    <td>
                        <div id="DvProcessWithFab"></div>
                    </td>
                      <td class="HeadStyle">With Fab</td>
                    <td>
                        <div id="DvWithFab"></div>
                    </td>

                </tr>
                <tr>
                    <td class="HeadStyle">Qty. To be Order</td>
                    <td>
                        <input type="text" id="TxtQtyTobeOrder" class="textNumeric" style="width: 100px" value="0" onkeypress="return restrictInput(this, event, integerOnly);" />
                    </td>

                    
                    <td  class="HeadStyle">
                        UOM</td>
                    <td>
                        <div id="DvUOM">
                        </div>
                    </td>   
                    <td class="HeadStyle" style="display: none" id="TDVendor1">Vendor</td>
                    <td style="display: none" id="TDVendor2">
                        <div id="DvVendor"></div>
                    </td>                                                       
                     <td class="HeadStyle" style="display: none" id="TDWidth1">
                        <label id="LblWidth">Width</label>
                    </td>
                    <td style="display: none" id="TDWidth2">
                        <div id="DvWidth" ></div>
                    </td>     
                    
                            <td style="display: none" id="TDExtra1"></td>
                    <td style="display: none" id="TDExtra2"></td>
                     
                     <td style="display: none" id="TDExtra3"></td>
                    <td style="display: none" id="TDExtra4"></td>
                </tr>
         
                <tr>
                    <td colspan="8">
                        <textarea id="TxtRemark" cols="50" rows="4" placeholder="Remarks" style="resize: none; font-family: cursive; font-size: 12px; width:100% "></textarea>
                    </td>
                </tr>
            </table>
        </div>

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
        <table style="width: 100%">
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
                            Style Wise </label>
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
    </div>
    <div id="DvConfirm" style="display: none">
        <label id="LblConfirmMsg">Are you sure to save ?</label>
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
</asp:Content>

