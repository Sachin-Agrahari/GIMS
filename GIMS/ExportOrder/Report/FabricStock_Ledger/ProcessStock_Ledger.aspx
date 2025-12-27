<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Report_FabricStockLedger_ProcessStock_Ledger" CodeBehind="ProcessStock_Ledger.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="../../../JS/CommnUserControl/jquery-1.12.4.js" type="text/jscript"></script>
    <link href="../../../css/jquery.dataTables.min.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery.dataTables.min.js"></script>
    <script src="../../../JS/FabricStock_Ledger_JS/ProcessStockLedger-2.1.js" type="text/javascript"></script>
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript">  </script>
    <link href="/css/Stock_ledger_css/ledger.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    
    <script type="text/javascript">
        var J = $.noConflict(true);
    </script>
        
    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js" type="text/javascript"></script>


    <style type="text/css">
        .table {
            font: normal 11px Arial, Helvetica, sans-serif;
            border-collapse: collapse;
            font-size: 12px;
            font-family: Calibri;
        }

            .table tr {
                height: 25px;
            }

        .TdLeftHeader {
            text-align: left;
            vertical-align: middle;
            font-weight: bold;
            width: 150px;
            padding-left: 5px;
        }

        .TdRightHeader {
            text-align: right;
            vertical-align: middle;
            font-weight: bold;
            width: 60px;
            padding-right: 5px;
        }

        .TdLeft {
            text-align: left;
            vertical-align: middle;
            font-weight: normal;
            width: 150px;
            padding-left: 5px;
        }

        .TdRight {
            text-align: right;
            vertical-align: middle;
            font-weight: normal;
            width: 60px;
            padding-right: 5px;
        }

        .TRGroup {
            text-align: left;
            vertical-align: middle;
            font-weight: bold;
            padding-left: 5px;
        }

        .TRGroupHead {
            text-align: center;
            vertical-align: middle;
            font-weight: bold;
            padding-left: 5px;
        }

        .TRGroupTotal {
            text-align: right;
            vertical-align: middle;
            font-weight: bold;
            padding-right: 5px;
        }

        .TextDate {
            position: relative;
            border-radius: 3px;
            background-color: white;
            border: solid grey 1px;
            width: 115px;
            height: 18px;
            font-weight: 200;
            box-shadow: 1px 1px 5px #CCC;
        }

        .TdHead {
            font-family: Calibri;
            font-size: 11px;
            width: 150px;
        }

        .TdHeadname {
            font-family: Calibri;
            font-size: 11px;
            width: 60px;
            text-align: left;
        }

        .TdHead2 {
            font-family: Calibri;
            font-size: 11px;
        }

        .DropDown {
            position: relative;
            border-radius: 3px;
            background-color: white;
            border: solid grey 1px;
            width: 120px;
            height: 22px;
            font-weight: 200;
            box-shadow: 1px 1px 5px #CCC;
        }

        .btnNew {
            font: bold 11px Arial, Helvetica, sans-serif;
            color: #FFFFFF;
            text-align: center;
            width: 75px;
            height: 25px;
            cursor: pointer;
            background: url(../../../images/btn1.png);
        }

        .btnNewHighlighted {
            font: bold 11px Arial, Helvetica, sans-serif;
            color: white;
            text-align: center;
            width: 75px;
            height: 25px;
            cursor: pointer;
            background-color: red;
        }

        @media only print {
            #DvSummary {
                width: auto;
                height: auto;
                overflow: visible;
                background-color: white;
            }

            #DvSummaryPrint {
                width: auto;
                height: auto;
                overflow: visible;
                background-color: white;
            }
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

        #ChkWithZero {
            height: 20px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HKey_Number" value="" />
    <div id="wait">
        <div style="height: 100px">
            <br />
            <br />
            <img src="../../../../images/updateProgress.gif" />

            <br />
            Please Wait While Loading Data ...
        </div>
    </div>

    <table style="width: 1000px;">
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
                <b>Item: </b>
            </td>


            <td class="TdHead2">
                <select id="DDLItemType" class="DropDown" name="D1">
                    <option value="0">All</option>
                    <option value="1">YARN</option>
                    <option value="2">FABRIC</option>
                </select></td>

            <td class="TdHead2" >
                <label>
                    <input id="ChkWithZero" type="checkbox" value="0" colspan="2" />with zero
                </label>
            </td>

            <td class="TdHead2">
                <b>Type: </b>
            </td>
            <td class="TdHead2"  >
                <select id="DDLPartyType" class="DropDown">
                  
                    <option value="1">Imported</option>
                    <option value="2">Domestic</option>
                    <option value="0" selected="selected">Both  </option>
                </select>
            </td>

            <td align="right" style="width: 256px">
                <input type="button" id="BtnPrint" class="btnNew" value="Print" />
                <input type="button" id="BtnShow" class="btnNew" value="Show" />
            </td>

        </tr>
        <tr>
            <td class="TdHeadname" style="width: 82px;"><b>
                <label id="lblMatType">
                    All</label>
            </b></td>
            <td class="TdHead">
                <select id="DDLFabric" class="DropDown" name="D2">
                    <option value="0">-Select-</option>
                </select></td>
            <td class="TdHeadname"><b>Quality: </b></td>

            <td class="TdHead">
                <select id="DDLQuality" class="DropDown" name="D3">
                    <option value="0">-Select-</option>
                </select></td>
            <td class="TdHead2" id="TDGroup1" style="width: 65px;"><b>Group By:</b></td>
            <td class="TdHead2" id="TDGroup2" colspan="4">
                <select id="DDLFilters" class="DropDown" name="D5" style="width: 100%">
                    <option value="Fabric,Process">Fabric+Process</option>
                    <option value="Fabric,Quality,Process">Fabric+Quality+Process</option>
                    <option value="Fabric,[Print],Colour,Quality,Process">Fabric+Print+Colour+Quality+Process</option>
                </select></td>

            <td class="TdHead2">
                <label>
                    <input type="checkbox" id="ChkWidth" value="Width" />
                    Width</label>
                <label>
                    <input type="checkbox" id="ChkStyle" value="Style" />
                    Style
                </label>

                <div id="DVShipped" style="display: none; position: absolute">
                    <label>
                        <input type="radio" id="RdAll" name="Rdstatus" checked="checked" value="2" />
                        All</label>
                    <label>
                        <input type="radio" id="RdShipped" name="Rdstatus" value="0" />
                        Shipped
                    </label>
                    <label>
                        <input type="radio" id="RdUnShipped" name="Rdstatus" value="1" />Un Shipped</label>
                </div>

            </td>

            <%-- <td id="TDGroupblank1" hidden="hidden"> <input type="checkbox" /> <input type="checkbox" /></td>
            <td id="TDGroupblank2" hidden="hidden"></td>--%>
        </tr>

        <tr>
            <td class="TdHead" style="width: 82px;"><b>Process:</b></td>
            <td class="TdHead">
                <select id="DDLProcess" class="DropDown" name="D4">
                    <option value="0">-Select-</option>
                </select></td>
            <td class="TdHeadname" colspan="3">
                <label style="display:none;">
                    <input type="checkbox" id="ChkLiability" value="0" />
                    Without Liability
                </label>
                <label style="display:none;">
                    <input type="checkbox" id="ChkOnlyLiability" value="0" />
                    Only Liability
                </label>

            </td>


            <td class="TdHead2">
                <label class="AllPremises">Premises</label></td>
            <td class="TdHead2" colspan="3">
                <div id="DVPremises" class="AllPremises">
                </div>
            </td>
            
            <td class="TdHead2">&nbsp;</td>
            <td class="TdHead2">&nbsp;</td>
        </tr>

        <tr>
            <td colspan="11">
                <div id="DvSummary">
                </div>

                <div id="DvSummaryPrint" style="display: none; height: 100%; width: 100%">
                </div>
            </td>
        </tr>
    </table>





</asp:Content>

