<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_Entry_InspectionSheet_Entry" Codebehind="Entry.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript">  </script>
    <script src="../../../JS/Inspection_JS/Entry-1.7.js" type="text/javascript"></script>

    <style type="text/css">
        .InHead {
            padding-left: 3px;
        }

        .InHeadright {
            text-align: right;
            padding-right: 3px;
        }

        @media screen {
            .myButtons {
                visibility: visible;
            }
        }

        @media print {
            .myButtons {
                visibility: hidden;
            }
        }

        .TblClass td {
            padding-left: 5px;
            padding-right: 5px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HSelRow" value="0" />
    <input type="hidden" id="HUserName" value="" />
    <table style="width: 1100px;">
        <tr>
            <td style="width: 100px; font-weight: bold;">Premises                
            </td>
            <td>
                <select id="ddlPremises" title="select unit" style="width: 150px;" class="DropDown">
                </select>
            </td>
            <td style="width: 100px; font-weight: bold;">Date
            </td>
            <td>
                <input id="txtDDate" type="text" style="width: 85px; width: 144px;" class="textDate" />
            </td>
            <td align="right">
                <input id="btnView" type="button" class="btnNew" value="Preview" />
                <input id="btnSave" type="button" class="btnNew" value="Save" />
            </td>
        </tr>
        <tr>
            <td style="width: 100px; font-weight: bold;">Incharge                
            </td>
            <td>
                <select id="ddlIncharge" title="select Incharge" style="width: 150px;" class="DropDown">
                    <option value="0">-Select-</option>
                </select>
            </td>
            <td style="width: 100px; font-weight: bold;">QA 
            </td>
            <td>
                <select id="ddlQA" title="select Incharge" style="width: 150px;" class="DropDown">
                    <option value="0">-Select-</option>
                </select>
            </td>
            <td></td>
        </tr>
        <tr>
            <td colspan="5">
                <table id="tblInspectData" class="TblClass" style="width: 100%; font-size: 10px; border-collapse: collapse" cellspacing="0" cellpadding="0" border="1">
                    <tbody>

                        <tr style="background-color: #c0c0c0; border-bottom: solid 1px #000000; height: 25px; font-weight: bold;">
                            <td class="InHead" style="width: 40px;">SL.NO</td>
                            <td class="InHead" style="width: 60px;">LINE NO.</td>
                            <td class="InHead" style="width: 90px;">STYLE NO</td>
                            <td class="InHead" style="width: 90px;">KEY NUMBER</td>
                            <td class="InHead" style="width: 60px;">K &amp; P </td>
                            <td class="InHead" style="width: 60px;">AUDIT QTY</td>
                            <td class="InHead" style="width: 60px;">PULL AUDIT</td>
                            <td class="InHead" style="width: 60px;">SPEC</td>
                            <td class="InHead" style="width: 60px;">RESULT PASS</td>
                            <td class="InHead" style="width: 60px;">FAIL</td>
                            <td class="InHead" style="width: 60px;">ALT.</td>
                            <td class="InHead" style="width: 60px;">VISUAL</td>
                            <td class="InHead" style="width: 60px;">RE AUDIT</td>
                            <td class="InHead" style="width: 60px;">PASS QTY.</td>
                            <td class="InHead" style="width: 150px;">TYPE OF DEFECT</td>
                            <td style="width: 100px;"></td>
                        </tr>

                        <tr style="border-bottom: solid 3px #000000; height: 25px; font-weight: bold;">
                            <td></td>
                            <td>
                                <select id="ddlLineNo" title="select Line" style="width: 90% !important;" class="DropDownNoBorder">
                                    <option value="0">-Select-</option>
                                </select>
                            </td>
                            <td>
                                <select id="ddlStyle" title="select Style" style="width: 90% !important;" class="DropDownNoBorder">
                                    <option value="0">-Select-</option>
                                </select>
                            </td>
                            <td>
                                <select id="ddlKeyNumber" title="select Style" style="width: 90% !important;" class="DropDownNoBorder">
                                    <option value="0">-Select-</option>
                                </select>
                            </td>

                            <td>
                                <input type="text" id="TxtKP" style="width: 90% !important; text-align: left; text-transform: uppercase" class="textNormal" />
                            </td>
                            <td>
                                <input type="text" id="TxtAuditQty" style="width: 90% !important; text-align: right;" class="textNumeric" onkeypress="return restrictInput(this, event, integerOnly);" />
                            </td>
                            <td>
                                <input type="text" id="TxtPullAudit" style="width: 90% !important; text-align: right;" class="textNumeric" onkeypress="return restrictInput(this, event, integerOnly);" />
                            </td>
                            <td>
                                <input type="text" id="TxtSpec" style="width: 90% !important; text-align: right;" class="textNumeric" onkeypress="return restrictInput(this, event, integerOnly);" />
                            </td>
                            <td>
                                <select id="ddlResult" style="width: 90% !important;" class="DropDownNoBorder">
                                    <option value="PASS">PASS</option>
                                    <option value="FAIL">FAIL</option>
                                </select>
                            </td>
                            <td>
                                <input type="text" id="TxtFail" style="width: 90% !important;" class="textNormal" /></td>
                            <td>
                                <input type="text" id="TxtALT" style="width: 90% !important; text-align: right;" class="textNumeric" onkeypress="return restrictInput(this, event, integerOnly);" /></td>
                            <td>
                                <input type="text" id="TxtVisual" style="width: 90% !important; text-align: right;" class="textNumeric" onkeypress="return restrictInput(this, event, integerOnly);" /></td>
                            <td>
                                <select id="DDLReaudit">
                                    <option value="0" selected="selected"></option>
                                    <option value="1">RE AUDIT</option>
                                </select>
                                <%--  <input type="text" id="TxtReAudit" style="width: 90% !important;" class="textNormal" />--%>


                            </td>
                            <td>
                                <input type="text" id="TxtPassQty" style="width: 90% !important; text-align: right;" class="textNumeric" onkeypress="return restrictInput(this, event, integerOnly);" /></td>
                            <td>
                                <input type="text" id="TxtRemark" style="width: 95% !important; text-transform: uppercase" class="textNormal" /></td>
                            <td style="width: 151px;">
                                <input id="btnAdd" type="button" class="btnNew" value="Add" style="width: 75px" />
                                <input id="btnCancel" type="button" class="btnNew" value="Cancel" style="width: 50px; display: none" />
                            </td>
                        </tr>
                    </tbody>
                </table>

                <div id="DvBuyerSelPopup" style="display: none">
                    <table>
                        <tr>
                            <td>Buyer:
                            </td>
                            <td>
                                <select id="DDLBuyers" class="DropDown">
                                    <option value="0">-Select-</option>
                                </select>
                            </td>
                            <td>
                                <input type="button" id="BtnDone" class="btnNew" value="Show" />
                               
                            </td>
                             <td>
                              
                                <input type="button" id="BtnExcel" class="btnNew myButtons" value="Export" />
                            </td>
                        </tr>
                    </table>
                </div>

                <div id="dvPrint_Table" style="display: none">
                    <div style="width: 100%" align="right">
                        <input type="button" id="BtnPrint" class="btnNew myButtons" value="Print" />

                    </div>
                    <div id="DvExcel">
                        <table id="tblPrintInspectData" style="width: 100%; font-size: 10px;" cellspacing="0" cellpadding="0" border="1">
                            <thead>


                                <tr style="background-color: #c0c0c0; border-bottom: solid 1px #000000; height: 25px; font-weight: bold;">
                                    <th class="InHead" colspan="3">STICHING DEPARTMENT</th>
                                    <th class="InHead" colspan="2">
                                        <label id="LblPrintdate">16/05/2017</label></th>
                                    <th class="InHead" style="width: 60px;" rowspan="2">AUDIT QTY</th>
                                    <th class="InHead" colspan="5">
                                        <label id="LBlReportBuyer">NORDSTROM-Production</label></th>
                                    <th class="InHead" style="width: 60px;" rowspan="2">VISUAL</th>
                                    <th class="InHead" style="width: 60px;" rowspan="2">RE AUDIT</th>
                                    <th class="InHead" style="width: 60px;" rowspan="2">PASS QTY.</th>
                                    <th class="InHead" style="width: 150px;" rowspan="2">TYPE OF DEFECT</th>
                                    <th class="InHead" style="width: 150px;" rowspan="2">COMMON DEFECT</th>
                                </tr>


                                <tr style="background-color: #c0c0c0; border-bottom: solid 1px #000000; height: 25px; font-weight: bold;">
                                    <th class="InHead" style="width: 40px;">SL.NO</th>
                                    <th class="InHead" style="width: 60px;">LINE NO.</th>
                                    <th class="InHead" style="width: 90px;">STYLE NO</th>

                                    <th class="InHead" style="width: 90px;">KEY NUMBER</th>
                                    <th class="InHead" style="width: 60px;">K &amp; P </th>

                                    <th class="InHead" style="width: 60px;">PULL AUDIT</th>
                                    <th class="InHead" style="width: 60px;">SPEC</th>
                                    <th class="InHead" style="width: 60px;">RESULT PASS</th>
                                    <th class="InHead" style="width: 60px;">FAIL</th>
                                    <th class="InHead" style="width: 60px;">ALT.</th>

                                </tr>

                            </thead>
                        </table>
                    </div>
                </div>

            </td>
        </tr>
    </table>

</asp:Content>

