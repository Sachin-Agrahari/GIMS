<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Report_Fabric_Yarn_Ledger_FabricDetail" Codebehind="FabricDetail.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="../../../JS/Fabric_Yarn_Ledger_JS/FabricDetail-1.3.js"></script>
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"> </script>

    <style>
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
            padding-left: 5px;
        }

        .TdCenterHeader {
            text-align: center;
            vertical-align: middle;
            font-weight: bold;
            padding-left: 5px;
        }

        .TdRightHeader {
            text-align: right;
            vertical-align: middle;
            font-weight: bold;
            padding-right: 5px;
        }

        .TdLeft {
            text-align: left;
            vertical-align: middle;
            font-weight: normal;
            padding-left: 5px;
        }
         .TdCenterLeft {
            text-align: center;
            vertical-align: middle;
            font-weight: normal;
            padding-left: 5px;
        }

        .TdRight {
            text-align: right;
            vertical-align: middle;
            font-weight: normal;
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
       


        @media only print {
            #DvSummary {
                width: auto;
                height: auto;
                overflow: visible;
                background-color: white;
            }
        }

        @page {
            size: auto;
            margin: 0mm;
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
</head>
<body>
    <form id="form1" runat="server">
        <input type="hidden" id="HCompCode" />
        <input type="hidden" id="HGroupName" />
        <input type="hidden" id="HFromDate" />
        <input type="hidden" id="HToDate" />
        <input type="hidden" id="HParty" />
        <input type="hidden" id="HFabric" />
        <input type="hidden" id="HQuality" />
        <input type="hidden" id="HProcess" />
      <input type="hidden" id="HWithZero" />
        <input type="hidden" id="HPO_No" value="" />
        <input type="hidden" id="HSortPONo" value="0" />

        <div>
            <div style="width:98%;position:absolute" align="right">
                <input type="button" id="BtnPrint" class="btnNew" value="Print" />
            </div>
              
            <div id="DvSummary">
            </div>


        </div>
    </form>
</body>
</html>
