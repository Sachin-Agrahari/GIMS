<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_Report_GSTCheckList_GSTCheckList" Codebehind="GSTCheckList.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">


    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/scripts/jquery-1.11.1.min.js"></script>

    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>

    <script src="/JS/GSTCheckList_JS/GSTCheckListReport.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <style type="text/css">
        .HeadTd {
            font-family: Calibri;
            font-weight: bold;
            font-size: 12px;
            width:150px;
        }

        .TxtDate {
            width: 69px;
            font-family: Calibri;
            font-size: 12px;
            border: 1px solid #e0d4d4;
            height: 23px;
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
    <input type="hidden" id="HMatType" />

    <table style="width: 70%">
        <tr>
            <td class="HeadTd">Premises
            </td>
            <td class="HeadTd" style="width:75px">From
            </td>
            <td class="HeadTd" style="width:75px">TO
            </td>
             
            <td style="width: 45%" ></td>
         
             <td colspan="2"></td>
        </tr>
        <tr>
            <td>
                <div id="dvPremises" style="float: left;"></div>
            </td>
            <td>
                <input type="text" id="txtFromDate" class="TxtDate" />
            </td>
            <td>
                <input type="text" id="txtToDate" class="TxtDate" />
            </td>
        
            <td>
                <label>
                    <input type="radio" id="RdExternal" name="ChallanType" value="External"  checked="checked"/>External
                </label>
                <label>
                    <input type="radio" id="RdInternal" name="ChallanType" value="Internal" />Internal
                </label>
            </td>
           
            <td colspan="2">
                <input type="button" id="BtnExecute" value="Execute" class="btnNew" />
                <input type="button" id="BtnExport" value="Export" class="btnNew" style="width: 90px;" />
            </td>
            
        </tr>
        <tr>
            <td colspan="6">
                <hr style="display: block; height: 1px; border: 0; border-top: 1px solid #ccc; margin: 0em 0; padding: 0; width: 115%" />

            </td>
            <td align="right">
                <img src="../../../images/printerImage.jpg" onclick="javascript:PrintReport();" alt="Print" style="width: 20px; height: 20px;" />

            </td>
        </tr>
        <tr>
            <td colspan="7">
                <div id="Printarea" style="width: 1200px; height: 450px; overflow: auto" align="center">
                </div>

            </td>
        </tr>

    </table>

    <div id="wait">
        <div>
            <br />
            <br />

            <img src='/images/updateProgress.gif' alt="Wait" />
            <br />
            Please Wait While Loading Data ...
        </div>
    </div>
</asp:Content>

