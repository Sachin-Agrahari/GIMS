<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Report_Export_Order_Report_SummaryPopup" Codebehind="SummaryPopup.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <%--   <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>--%>
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <script src="/JS/BudgetingReport_js/BudgetingReport-1.4.js"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <style>
        .headerColor {
            background-color: #c0c0c0;
        }

        .table {
            font: normal 11px Arial, Helvetica, sans-serif;
            border-collapse: collapse;
            font-size: 12px;
            font-family: Calibri;
        }

            .table td {
                padding-left: 3px;
                padding-right: 3px;
            }

        .main {
            font: 10px/15px "HelveticaNeue","Helvetica Neue",Helvetica,Arial,sans-serif;
        }

        .tblHeader {
            padding-top: 3px;
            padding-bottom: 2px;
            background: url('WebResource.axd?d=9o5pmwzqm22_Bof9nwshjAE83eMSWY8lCpGOVoYvtTcgcRPWCH7BO8YwNISRdRLoZld7LC5mPaM407RHQbWAIdSU-SW18jUe4piRc08OfO7C_G0sEB6caKVDjekvmDIafmTtvNgcs-Iz_01ObaIapiNK7oQ1&t=635419005247459772') 0 -200px repeat-x #d3dbe9;
            text-align: center;
            font-size: 12px;
            font-weight: bold;
            padding-left: 4px;
            padding-right: 4px;
            font: 12px tahoma,verdana,arial,sans-serif;
            color: #27413e;
        }

        .MainDiv {
            background-color: white;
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
            content: "▼";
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
            height: 18px;
            height: 21px;
        }

            .select-editable input {
                position: absolute;
                top: 0px;
                left: 0px;
                width: 112px;
                padding: 0px;
                font-size: 12px;
                border: none;
                height: 21px;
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
                height: 20px;
            }

        .DashDiv {
            box-shadow: 5px 5px 5px #888888;
            /*border-radius: 2px 5px 0px 0px;*/
        }

        #wait {
            text-align: center;
            display: none;
            width: 200px;
            height: 89px;
            border: 0px solid black;
            position: absolute;
            top: 40%;
            left: 40%;
            padding: 2px;
        }
    </style>

    <script>
        function OnLoadCallMethod(KeyNo, ApiPort) {
            URL2 = ApiPort;
            BindReport(KeyNo);
        }
        
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div id="dvBugeting">
            </div>
        </div>
    </form>
</body>
</html>
