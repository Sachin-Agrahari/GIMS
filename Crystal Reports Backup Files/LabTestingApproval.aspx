<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Forms_Employee_RequestApproval" Codebehind="LabTestingApproval.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>
    <script src="../../../JS/LabTesting_js/LabTestingApproval-1.8.js"></script>
    <script src="../JS/CommnUserControl/jspdf.debug.js"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.lob.js"></script>
    <style type="text/css">


        /*.Pnl {
            border: 3px #becbcb solid;
            -webkit-border-radius: 10px;
            -moz-border-radius: 10px;
            border-radius: 10px;
            -moz-box-shadow: 0px -6px 11px 2px #888888;
            -webkit-box-shadow: 0px -6px 11px 2px #888888;
            box-shadow: 0px -6px 11px 2px #c2a0e4;
            width: 850px;
            min-height: 300px;
            padding: 20px;
            max-height:520px;
        }*/

        .CaptionTD {
            font-family: Calibri;
            font-size: 15px;
            font-weight: bold;
            width: 120px;
            /*padding-left: 25px;*/
        }

        /* .MainDv {
            height: 500px;
            min-height: 500px;
            padding-bottom: 200px;
            padding-top: 20px;
        }*/

        #LblmainHeadName {
            font-family: Calibri;
            font-weight: bold;
            font-size: 16px;
        }

        .DropDown {
            font-family: Calibri;
            font-size: 15px;
            width: 145px;
            height: 28px;
            border: 1px solid #a6c9e2;
        }

        .GrdDropDown {
            font-family: Calibri;
            font-size: 15px;
            width: 95%;
            height: 28px;
            border: 1px solid #a6c9e2;
        }

        .TextBox {
            font-family: Calibri;
            font-size: 15px;
            width: 100px;
            height: 25px;
            border-radius: 5px;
            border: 1px solid #a6c9e2;
        }

        .Grdtextbox {
            font-family: Calibri;
            font-size: 15px;
            width: 95%;
            height: 22px;
            border-radius: 5px;
            border: 1px solid #a6c9e2;
        }

        .btnbutton {
            display: inline-block;
            padding: 6px 8px;
            font-size: 12px;
            cursor: pointer;
            text-align: center;
            text-decoration: none;
            outline: none;
            color: #fff;
            background-color: #58ACF2;
            border: none;
            border-radius: 3px;
            box-shadow: 0 4px #97CAEA;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HCompId" value="0" />
    <input type="hidden" id="HUser" value="" />
    <input type="hidden" id="HInternalPer" value="0" />
    <input type="hidden" id="HExternalPer" value="0" />
    
    <div class="MainDv" align="center">
        <table class="Pnl">
            <tr>
                <td colspan="8" style="padding-left: 5px">
                    <h2>Lab Testing Status</h2>
                </td>
            </tr>
            <tr>
                <td colspan="8" style="padding-left: 5px">
                    <hr style="border: none; height: 1px; background-color: #a6c9e2" />
                </td>
            </tr>
            <tr>
                <td colspan="8">
                    <table style="width: 100%">
                        <tr>
                            <td class="CaptionTD" style="width: 50px;">Status </td>
                            <td style="font-weight: bold">:</td>
                            <td style="width: 100px;">
                                <select id="DDLStatus" class="DropDown">
                                  <%--  <option value="Pending" selected="selected">Pending</option>--%>
                                    <option value="AcceptencePending" selected="selected">Acceptence Pending</option>
                                    <option value="FabricPending">Fabric Pending</option>
                                    <option value="ReportPending">Report Pending</option>
                                    <option value="Complete">Complete</option>     
                                    <option value="Hold">Hold</option>                                   
                                </select>
                            </td>

                            <td class="CaptionTD" style="width: 70px;">
                                <label id="LblFromDate">From Date</label>
                            </td>
                            <td style="font-weight: bold">
                                <label id="LblFromDot">:</label></td>
                            <td>
                                <input type="text" id="txtFromDate" class="TextBox" readonly="readonly" />
                            </td>

                            <td class="CaptionTD" style="width: 60px;">
                                <label id="LblToDate">To Date</label>
                            </td>
                            <td style="font-weight: bold">
                                <label id="LblToDot">:</label></td>
                            <td>
                                <input type="text" id="txtToDate" class="TextBox" readonly="readonly" />
                            </td>

                            <td class="CaptionTD" style="width: 80px;"></td>
                            <td style="font-weight: bold"></td>
                            <td style="width: 140px;"></td>

                            <td align="right">

                                <input type="button" id="btnExecute" class="btnbutton" value="Execute" />
                                <input type="button" id="btnApproved" class="btnbutton" value="Save" />
                                <%--<input type="button" id="btnExit" class="btnbutton" value="Exit" />--%>
                            </td>
                        </tr>

                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="8" align="center">
                    <table id="GrdApprovalData"></table>
                </td>
            </tr>
        </table>
    </div>
    <div id="DvConfirm" style="display: none">
        <label id="Lblmsg">Do you want to Save Changes ?</label>
    </div>
</asp:Content>

