<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_Report_LinePlan_LinePlanEditUnitWise" Codebehind="LinePlanEditUnitWise.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script type="text/javascript" src="/JS/scripts/jquery-1.11.1.min.js"></script>
    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />

    <script src="../../../JS/Production/LineWiseEntry/LinePlanEditUnitWise-1.2.js" type="text/javascript"></script>

    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>

    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js"></script>

    <style>
        .scroll {
            /*position: absolute;*/
            height: 600px;
            width: 99%;
            overflow-y: auto;
        }

        #wrapper:before {
            content: '';
            /*float: left;*/
            height: 100%;
        }

        #wrapper {
            height: 100%;
            overflow-y: hidden;
            overflow-x: hidden;
        }


        .boy {
            font-size: 10px;
            font-family: "Helvetica Neue", "Lucida Grande", "Segoe UI", Arial, Helvetica, Verdana, sans-serif;
            margin: 0px;
            padding: 0px;
        }

        .CsmallCss {
            font-family: Calibri;
            width: 20px;
            text-align: right;
        }

        .CsmallQtyCss {
            font-family: Calibri;
            width: 32px;
            text-align: right;
        }

        table {
            text-align: left;
            position: relative;
            border-collapse: collapse;
        }

        th, td {
            padding: 0.25rem;
        }

        tr.red th {
        }

        tr.green th {
        }

        tr.purple th {
            background: purple;
            color: white;
        }

        thead {
            background: #c0c0c0;
            position: sticky;
            top: 0;
            box-shadow: 0 1px 1px 1px rgba(0, 0, 0, 0.4);
        }

        th {
            background: #c0c0c0;
            box-shadow: 0 1px 1px 1px rgba(0, 0, 0, 0.4);
        }

        .TblClass td {
            padding-left: 5px;
            padding-right: 5px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HUsername" />

    <table style="width: 1100px;">
        <tr>

            <td  colspan="5">
                <label style="font-family: Calibri; font-size: 23px;">Line Plan Updation </label>
            </td>
        </tr>
        <tr>
            <td style="width:50px;">
                <b>Date:-</b>
            </td>
            <td>
                <input type="text" id="TxtStartDate" style="font-family: Calibri; width: 70px;" />
            </td>
            <td style="width:50px;">
                <b>Premises:-</b>
            </td>

            <td style="vertical-align: top">
             
                <div id="DDLPremises"></div>
            </td>

            <td style="float: right">
                <input type="button" id="BtnShow" value="Show" class="btnNew" />
                <input type="button" id="Btnsave" value="Save" class="btnNew" /></td>
        </tr>
        <tr>
            <td colspan="5">

                <div class="scroll">
                    <table id="personDataTable" border="1" cellpadding="2" cellspacing="2" class="boy" style="border-spacing: 0px;">
                    </table>
                </div>

            </td>
        </tr>
    </table>




</asp:Content>

