<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Report_FabricYarnLedger_Fabric_Summary" CodeBehind="Fabric_Summary.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="../../../JS/Fabric_Yarn_Ledger_JS/Fabric_Summary-1.6.js" type="text/javascript"></script>
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript">  </script>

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

    <table style="width: 900px;">
        <tr>
            <td class="TdHeadname" style="width: 82px;"><b>From Date: </b></td>
            <td class="TdHead">
                <input type="text" id="txtFDate" class="TextDate" />
            </td>
            <td class="TdHeadname"><b>To Date: </b></td>

            <td class="TdHead">
                <input type="text" id="txtTDate" class="TextDate" />
            </td>
            <td class="TdHead2" colspan="4" id="TDGroup" hidden="hidden">Group By:
                  <input type="checkbox" id="RDParty" name="GroupItem" value="billin" checked="checked" />
                Party
                <input type="checkbox" id="RDFabric" name="GroupItem" value="fabric" checked="checked" />Fabric
                <input type="checkbox" id="RDQuality" name="GroupItem" value="quality" checked="checked" />
                Quality
                <input type="checkbox" id="RDProcess" name="GroupItem" value="Process" />
                Process      
              
            </td>


            <td align="right" style="width: 256px">
                <input type="button" id="BtnPrint" class="btnNew" value="Print" />
                <input type="button" id="BtnShow" class="btnNew" value="Show" />

               

            </td>

        </tr>
        <tr>
            <td class="TdHeadname"><b>Party: </b></td>
            <td class="TdHead">
                <select id="DDLParty" class="DropDown">
                    <option value="0">-Select-</option>
                </select>
            </td>
            <td class="TdHeadname"><b>Fabric: </b></td>

            <td class="TdHead">
                <select id="DDLFabric" class="DropDown">
                    <option value="0">-Select-</option>
                </select>
            </td>
            <td class="TdHeadname"><b>Quality: </b></td>
            <td class="TdHead">
                <select id="DDLQuality" class="DropDown">
                    <option value="0">-Select-</option>
                </select>
            </td>
            <td class="TdHeadname"><b>Process: </b></td>
            <td class="TdHead">
                <select id="DDLProcess" class="DropDown" style="width: 100px;">
                    <option value="0">-Select-</option>
                </select>

            </td>

            <td class="TdHead">
                <input type="checkbox" id="ChkWithZero" value="0" />
                with zero  </td>

        </tr>
        <tr>
            <td class="TdHeadname"><b>PO#: </b></td>
            <td class="TdHead">
                <input type="text" id="TxtPO_No" class="textNormal" placeholder="PO # " />
            </td>
            <td class="TdHeadname" colspan="6">
                <b>Sort By </b>
                <input type="checkbox" id="ChkSortPONo" name="SortItem" value="0" />
                PO Number            
                
            </td>
            <td>
                 <input type="button" id="BtnTransferIssue" class="btnNew" value="Transfer Challan" style="width:100px;" />
            </td>
        </tr>

        <tr>
            <td colspan="9">
                <div id="DvSummary" style="height: 450px; overflow-y: auto">
                </div>
            </td>
        </tr>
    </table>


</asp:Content>

