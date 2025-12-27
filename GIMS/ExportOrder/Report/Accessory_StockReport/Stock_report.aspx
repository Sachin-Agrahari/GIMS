<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Report_Yarn_Ledger_Summary" CodeFile="Stock_report.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <link href="/css/jquery.dataTables.min.css" rel="stylesheet" type="text/css" />
    <script src="/JS/CommnUserControl/jquery.dataTables.min.js" type="text/javascript"></script>
    <script src="/JS/Accessory_StockReport_Js/StockReport-2.5.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" type="text/css" />

    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript">  </script>
    <link href="/css/Stock_ledger_css/ledger.css" rel="stylesheet" type="text/css" />


    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js" type="text/javascript"></script>

    <script type="text/javascript">
        //   var J = $.noConflict(true);
        function openNav() {
            //document.getElementById("mySidenav").style.width = "17%";
        }

        function closeNav() {
            // document.getElementById("mySidenav").style.width = "0";
        }
    </script>

    <style type="text/css">
        #TblMain_filter {
            margin-top: -29px;
        }

            #TblMain_filter input {
                border: 1px solid gray;
                border-radius: 5px;
                margin-right: 5px;
            }

        .sidenav {
            height: 50%;
            width: 0;
            position: fixed;
            z-index: 1;
            top: 22%;
            right: 0;
            background-color: #bbebf9;
            overflow-x: hidden;
            transition: 0.5s;
            padding-top: 60px;
            border-radius: 5px;
            border: 1px solid gray;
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
                left: -24px;
                font-size: 36px;
                margin-right: 50px;
            }

        .TdHead {
            font-family: Calibri;
            font-size: 11px;
            width:95px;
        }

        .TextDate {
            position: relative;
            border-radius: 3px;
            background-color: white;
            border: solid grey 1px;
            width: 81px;
            height: 18px;
            font-weight: 200;
            box-shadow: 1px 1px 5px #CCC;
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HCompcode" />
    <div id="wait">
        <div style="height: 100px">
            <br />
            <br />
            <img src="../../../../images/updateProgress.gif" />

            <br />
            Please Wait While Loading Data ...
        </div>
    </div>

    <div id="mySidenav" class="sidenav">
        <a href="javascript:void(0)" class="closebtn" onclick="closeNav()">&times;</a>

        <table>
            <tr>
                <td class="TdHeadname"><b></b>
                </td>
                <td style="width: 160px"></td>
            </tr>
            <tr>
                <td class="TdHeadname"><b>Item Type</b></td>
                <td></td>
            </tr>
            <tr>

                <td class="TdHeadname" colspan="2"></td>
            </tr>
            <tr>
                <td class="TdHeadname" colspan="2"></td>
            </tr>
        </table>

    </div>

    <%--<span style="font-size:30px;cursor:pointer" onclick="openNav()">&#9776; open</span>--%>

    <table style="width: 1100px;">
        <tr>
            <td class="TdHeadname" style="width: 82px;"><b>From Date: </b></td>
            <td class="TdHead">
                <input type="text" id="txtFDate" class="TextDate" />
            </td>
            <td class="TdHeadname"><b>To Date: </b></td>

            <td class="TdHead">
                <input type="text" id="txtTDate" class="TextDate" />
            </td>
            <td class="TdHead2">
                <b>Report Type: </b>
            </td>
            <td class="TdHead2" style="width: 120px;">
                <select id="DDLReportType" class="DropDown" name="D1">
                    <option value="0">Closing Stock</option>
                    <option value="1">Closing Stock Detail</option>
                    <option value="2">Closing Stock (with Opening)</option>
                    <option value="3">Closing Stock Detail(with Value)</option>
                    <option value="4">Vendor Wise Purchase</option>
                </select>

            </td>
            <td class="TdHead2">
                <b>Item Type: </b>
            </td>
            <td class="TdHead2" style="width: 120px;">
                <select id="DDLEvaluationItem" class="DropDown">
                    <option value="A">All</option>
                    <option value="Y" selected="selected">Production</option>
                   <option value="N">General</option>
                </select>
            </td>

            <td class="TdHead2">
                <b>Type: </b>
            </td>
            <td class="TdHead2">
                <select id="DDLPartyType" class="DropDown" style="width: 95px;">
                    <option value="1">Imported</option>
                    <option value="2">Domestic</option>
                    <option value="0" selected="selected">Both  </option>
                </select>
            </td>

            <td align="right" style="width: 256px">
                <input type="button" id="BtnPrint" class="btnNew" value="Print" />
                <input type="button" id="BtnExport" class="btnNew" value="Export" />
                <input type="button" id="BtnShow" class="btnNew" value="Show" />

            </td>

        </tr>
        <tr>
            <td class="TdHeadname" style="cursor: pointer; vertical-align: top" colspan="2">
                <div id="LblAdvance" onclick="openNav()" style="white-space: nowrap; cursor: pointer; vertical-align: top">
                    <b style="vertical-align: top">Advance Filter</b>
                    <img id="ImgExpand" src="../../../images/Plus1.png" alt="Expand" />

                </div>
            </td>
            <td class="TdHeadname"></td>
            <td class="TdHead">&nbsp;</td>
            <td class="TdHead2" id="TDGroup1" style="width: 65px;">&nbsp;</td>
            <td class="TdHead2" id="TDGroup2" colspan="4">&nbsp;</td>
            <td class="TdHead2">&nbsp;</td>
            <td class="TdHead2">&nbsp;</td>
            <td class="TdHead2">&nbsp;</td>
        </tr>
        <tr>
            <td class="TdHeadname" colspan="12">
                <div id="DvAdvanceFilter" style="display: none">
                    <%--style="display: none"--%>
                    <fieldset style="border: 1px solid; gray; border-radius: 7px;">
                        <legend id="Legend1">Select Appropriate Filter</legend>
                        <table style="width: 100%">
                            <tr>
                                <td class="TdHeadname" style="width: 70px;"><b>Accessory</b>
                                </td>
                                <td colspan="2">
                                    <select id="DDLAccessory" class="DropDown" style="width: 293px;">
                                        <option value="0">-Select-</option>
                                    </select>
                                </td>

                                <td><b>Type</b></td>
                                <td class="TdHeadname" colspan="2">

                                    <select id="DDLType" class="DropDown" style="width: 235px;">
                                        <option value="0">-Select-</option>
                                    </select>
                                </td>
                                <td class="TdHeadname"><b>Size</b></td>
                                <td class="TdHeadname">
                                    <select id="DDLSize" class="DropDown" style="width: 140px;">
                                        <option value="0">-Select-</option>
                                    </select>
                                </td>


                            </tr>
                            <tr>
                                <td class="TdHeadname"><b>Colour</b>
                                </td>
                                <td colspan="2">
                                    <select id="DDLColour" class="DropDown" style="width: 293px;">
                                        <option value="0">-Select-</option>
                                    </select>
                                </td>

                                <td class="TdHeadname"><b>Quantity</b></td>
                                <td class="TdHeadname">
                                    <select id="DDLQuantityType" class="DropDown">
                                        <option value="0" selected="selected">Both</option>
                                        <option value="1">Negative</option>
                                        <option value="2">Positive</option>
                                    </select>
                                </td>
                                <td colspan="3">

                                    <label>
                                        <input type="checkbox" id="ChkWithZero" value="0" style="vertical-align: middle;" />
                                        With Zero   
                                    </label>
                                    <label>
                                        <input type="checkbox" id="ChkRateZero" value="0" />
                                        Rate Zero     
                                    </label>

                                </td>
                                <%--   <td class="TdHeadname"><b>Process</b>
                                </td>
                                <td colspan="2">
                                    <select id="DDLProcess" class="DropDown" style="width: 235px;">
                                        <option value="0">-Select-</option>
                                    </select>
                                </td>--%>

                                <%--            <td class="TdHeadname" colspan="2">
                                    <div id="DvChkStyle" style="display: none; float: left;">
                                        <input type="checkbox" id="ChkWithStyle" />
                                        With Style
                                    </div>
                                    <div id="DvChkGroup" style="display: none; float: left;">
                                        <input type="checkbox" id="ChkWithGroup" />
                                        Style Group
                                    </div>
                                </td>
                                <td class="TdHeadname" colspan="3">
                                    <div id="DvDDLStyle" style="display: none">
                                        <select id="DDLStyle" class="DropDown" style="width: 150px;">
                                            <option value="0" selected="selected">-Style-</option>
                                        </select>
                                    </div>
                                </td>--%>
                            </tr>
                            <tr class="AllPremises">
                                <td class="TdHeadname"><b>Premises</b></td>
                                <td class="TdHeadname" colspan="2">
                                    <div id="DVPremises">
                                    </div>
                                </td>
                                <td class="TdHeadname"><b>Vendor</b></td>
                                <td class="TdHeadname" colspan="2">
                                    <div id="DVVendor">
                                    </div>
                                </td>

                                <td class="TdHeadname"><b>Buyer</b></td>
                                <td class="TdHeadname" colspan="2">
                                    <div id="DVBuyer">
                                    </div>
                                </td>

                            </tr>
                            <tr>
                                <td class="TdHeadname" colspan="2">
                                    <div id="DVStatus" style="display: none">

                                        <label>
                                            <input type="radio" id="RdShipped" name="rdShippedStatus" value="0" />Shipped</label>
                                        <label>
                                            <input type="radio" id="RdUnShipped" name="rdShippedStatus" value="1" />
                                            Un Shipped</label>
                                        <label>
                                            <input type="radio" id="RdBoth" name="rdShippedStatus" value="2" checked="checked" />
                                            Both</label>
                                    </div>

                                </td>

                                <td class="TdHeadname" id="TrProcessGroup" colspan="2" style="display: none">
                                    <label>
                                        <input type="checkbox" id="ChkWithProcess" />
                                        With Process
                                    </label>
                                    <label>
                                        <input type="checkbox" id="ChkWithProcessGroup" />
                                        Process Group</label>
                                </td>
                                 <td class="TdHeadname" colspan="2" id="TrProcess" style="display: none">
                                    <select id="DDLProcess" class="DropDown" style="width: 190px;">
                                        <option value="0">-Select-</option>
                                    </select>

                                </td>

                               
                            </tr>
                            <tr>
                                <td colspan="3">
                                    <div id="DvChkStyle" style="display: none; float: left;">
                                        <label>
                                            <input type="checkbox" id="ChkWithStyle" />
                                            With Style
                                        </label>
                                    </div>
                                    <div id="DvChkGroup" style="display: none; float: left;">
                                        <label>
                                            <input type="checkbox" id="ChkWithGroup" />
                                            Style Group</label>
                                    </div>
                                     <div id="DvChkColourWise" style="display: none; float: left;">
                                        <label>
                                            <input type="checkbox" id="ChkColourWise" />
                                            Colour Wise</label>
                                    </div>
                                </td>

                                <td class="TdHeadname" colspan="2">
                                    <div id="DvDDLStyle" style="display: none">
                                        <select id="DDLStyle" class="DropDown" style="width: 190px;">
                                            <option value="0" selected="selected">-Style-</option>
                                        </select>
                                    </div>
                                </td>
                          
                            </tr>
                            <%--                  <tr>
                                <td class="TdHeadname"><b>Quantity</b>
                                </td>
                                <td style="width: 160px">
                                    <select id="DDLQuantityType" class="DropDown" style="width: 180px;">
                                        <option value="0" selected="selected">Both</option>
                                        <option value="1">Negative</option>
                                        <option value="2">Positive</option>

                                    </select>
                                </td>
                       
                                <td colspan="2">
                                    <b>Item Type</b>
                                    <select id="DDLEvaluationItem" class="DropDown">
                                        <option value="A">All</option>
                                        <option value="Y" selected="selected">Production</option>
                                        <option value="N">General</option>
                                    </select>

                                </td>
                                <td class="TdHeadname">
                                    <input type="checkbox" id="ChkWithZero" value="0" style="vertical-align: middle;" />
                                    With Zero                                                               
                                </td>
                                <td class="TdHeadname">
                                    <input type="checkbox" id="ChkRateZero" value="0" />
                                    Rate Zero      
                                </td>

                                <td class="TdHeadname" colspan="2">
                                    <div id="DVStatus" style="display: none">
                                        <input type="radio" id="RdShipped" name="rdShippedStatus" value="0" />Shipped
                                 <input type="radio" id="RdUnShipped" name="rdShippedStatus" value="1" />
                                        Un Shipped
                                 <input type="radio" id="RdBoth" name="rdShippedStatus" value="2" checked="checked" />
                                        Both
                                    </div>

                                </td>

                            </tr>--%>
                        </table>
                    </fieldset>
                </div>
            </td>
        </tr>
        <tr>
            <td colspan="12">

                <div id="DvSummary" style="height: 450px;">
                </div>


                <div id="DvSummaryPrint" style="height: 450px; display: none">
                </div>

            </td>
        </tr>
    </table>

</asp:Content>

