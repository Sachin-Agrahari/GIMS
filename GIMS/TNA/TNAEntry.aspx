<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="TNA_TNAEntry" Codebehind="TNAEntry.aspx.cs" %>

<%--<%@ Register Src="/TandAapproval/Controls/Order_Detail_TNA.ascx" TagName="Order_Detail_TNA" TagPrefix="uc2" %>--%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="/JS/CommnUserControl/jquery-1.12.4.js"></script>
    <link href="../css/jquery.dataTables.min.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery.dataTables.min.js"></script>

    <%-- <script src="../JS/CommnUserControl/dataTables.rowsGroup.js"></script>--%>
    <script src="/JS/TNA_JS/TNAEntry-2.4.js"></script>
    <%--    	<link href="//datatables.net/download/build/nightly/jquery.dataTables.css" rel="stylesheet" type="text/css" />  
		<script src="http://code.jquery.com/jquery-1.9.4.min.js"></script>
		<script src="//datatables.net/download/build/nightly/jquery.dataTables.js"></script>--%>
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />


    <style type="text/css">
        .Hide {
            display: none;
        }

        .CDateRevised {
            width: 90px;
        }

        .CClosureDate {
            width: 90px;
        }

        .Mainbody {
            font: 11px/21px "HelveticaNeue","Helvetica Neue",Helvetica,Arial,sans-serif !important;
            -webkit-text-size-adjust: 100% !important;
        }


        .Expand {
            background: #3498db;
            /*background-image: -webkit-linear-gradient(top, #3498db, #2980b9);
            background-image: -moz-linear-gradient(top, #3498db, #2980b9);
            background-image: -ms-linear-gradient(top, #3498db, #2980b9);
            background-image: -o-linear-gradient(top, #3498db, #2980b9);
            background-image: linear-gradient(to bottom, #3498db, #2980b9);
            -webkit-border-radius: 35;
            -moz-border-radius: 35;
            border-radius: 35px;
                  
                */
            font-family: Arial;
            color: #ffffff;
            font-weight: bold;
            border-radius: 23px;
            padding: 2px 6px 2px 6px;
            text-decoration: none;
            margin-right: 20px;
            font-size: 12px;
            cursor: pointer;
        }

            .Expand:hover {
                background: #dfeffc;
                background-image: -webkit-linear-gradient(top, #3498db, #a3b7c4);
                background-image: -moz-linear-gradient(middle, #a3b7c4, #632894);
                background-image: -ms-linear-gradient(top, #a3b7c4, #632894);
                background-image: -o-linear-gradient(top, #a3b7c4, #632894);
                background-image: linear-gradient(top bottom, #a3b7c4, #632894);
                text-decoration: none;
            }

        #SpnStyledetName, #SpnExpandName {
            font-family: Calibri;
            font-size: 12px;
            font-weight: bold;
            cursor: pointer;
        }

        .TblRowHighlight {
            /*background: rgba(243,226,199,1);
            background-color: rgb(243, 226, 199);
            background-image: none;
            background-repeat: repeat;
            background-attachment: scroll;
            background-clip: border-box;
            background-origin: padding-box;
            background-position-x: 0%;
            background-position-y: 0%;
            background-size: auto auto;
            background: -moz-linear-gradient(left, rgba(243,226,199,1) 0%, rgba(193,158,103,1) 50%, rgba(182,141,76,1) 51%, rgba(233,212,179,1) 100%);
            background: -webkit-gradient(left top, right top, color-stop(0%, rgba(243,226,199,1)), color-stop(50%, rgba(193,158,103,1)), color-stop(51%, rgba(182,141,76,1)), color-stop(100%, rgba(233,212,179,1)));
            background: -webkit-linear-gradient(left, rgba(243,226,199,1) 0%, rgba(193,158,103,1) 50%, rgba(182,141,76,1) 51%, rgba(233,212,179,1) 100%);
            background: -o-linear-gradient(left, rgba(243,226,199,1) 0%, rgba(193,158,103,1) 50%, rgba(182,141,76,1) 51%, rgba(233,212,179,1) 100%);
            background: -ms-linear-gradient(left, rgba(243,226,199,1) 0%, rgba(193,158,103,1) 50%, rgba(182,141,76,1) 51%, rgba(233,212,179,1) 100%);
            background: linear-gradient(to right, rgba(243,226,199,1) 0%, rgba(240, 224, 215, 0.35) 50%, rgba(142, 76, 182, 0.05) 51%, rgba(233,212,179,1) 100%);
            filter: progid:DXImageTransform.Microsoft.gradient( startColorstr='#f3e2c7', endColorstr='#e9d4b3', GradientType=1 );*/
            color: #d59623;
        }

        .TblRowHighlightRed {
            color: red;
        }

        .MousOverImage {
            max-height: 200px;
            min-height: 150px;
            min-width: 250px;
            max-width: 275px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HKey_Number" />
    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HLoginName" />
    <input type="hidden" id="HLoginId" />
    <input type="hidden" id="HFlat" />
        <input type="hidden" id="HStyle" />

    <div style="background-color: #dfeffc; text-align: left; margin-bottom: 5px; width: 98%">
        <span style="float: left; padding-left: 10px; width: 40%;">
            <span class="Expand" id="SpnStyledetPlus" onclick='clickStyledet(this);' title="Click to Expand/collapse Style Detail">-</span>
            <span id="SpnStyledetName" onclick='clickStyledet(this);' title="Click to Expand/collapse Style Detail">
                <label id="StyleDetail"></label>
            </span>
        </span>

        <span class="Expand" id="SpnExpandPlus" onclick='ExpandAll(this);' title="Click to Expand/collapse All">-</span>
        <span id="SpnExpandName" onclick='ExpandAll(this);' title="Click to Expand/collapse All">Collapse</span>

        <span style="color: blueviolet;float: right; width: 460px; padding-right: 10px"></span>
        <span style="float: right; padding-right: 10px" align="right">
            <input type="button" id="BtnExClosureDate" value="Clear Ex. Closure Dt." class="btnNew" style="font-size: 9px; width: 111px;display:none" title="Click to Clear Ex. Closure Dt." />
            <input type="button" id="BtnClearCompletionDate" value="Clear Completion Dt." class="btnNew" style="font-size: 9px; width: 111px;display:none;" title="Click to Clear Completion Dt." />
            <input type="button" id="BtnPreview" value="Preview" class="btnNew" style="font-size: 9px;" title="Click to Preview" />
            <input type="button" id="BtnSave" value="Save" class="btnNew" style="font-size: 9px;" title="Click to Save detail.." />
            <input type="button" id="Btnback" value="Back" class="btnNew" style="font-size: 9px;" title="Click to Back.." />

            <%-- <img src="../images/searchicon.png" id="BtnPreview" style="width: 25px; height: 25px; vertical-align: middle;" title="Click to Preview" />--%>
            <%--    <img src="../images/Save-icon.png" id="BtnSave" style="width: 25px; height: 25px; vertical-align: middle;" title="Click to Save detail.." />--%>
            <%--  <img src="../images/Backlatest.jpg" id="Btnback" style="width: 50px; height: 25px; vertical-align: middle;" title="Click to Back.." />--%>
        </span>
    </div>

    <div id="DV_TNAMain" align="left" style="width: 98%">
    </div>

    <div id="DvLogDetail" style="display: none">
        <table id="GrdLogDet" border='1' width='100%' cellspacing='3' cellpadding='3' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>
            <thead>
                <tr>
                    <th style="width: 100px">Previous Status</th>
                    <th style="width: 80px">Target Date</th>
                    <th style="width: 80px">Revised Date</th>
                    <th style="width: 80px">Complete Date</th>
                    <th style="width: 80px">Updated Date</th>
                </tr>
            </thead>
        </table>
        <div id="GrdLogDetpaging"></div>
    </div>
    <div id="DvConfirm" style="display: none">
        Are you sure to save ?
    </div>

</asp:Content>

