<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_Entry_Default_N_Solution_Entry" Codebehind="Entry.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript">  </script>

    <script src="../../../JS/Defect_And_Solution_js/Defect_And_Solution-0.7.js"></script>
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
    <input type="hidden" id="Hid" value="" />
    <table style="width: 1100px;">
        <tr>
            <td style="width: 100px; font-weight: bold;" colspan="2">
                <h2>PRODUCTION PROBLEM AND RESOLUTION</h2>
            </td>


            <td style="width: 100px; font-weight: bold;">&nbsp;</td>
            <td>&nbsp;</td>

            <td align="right">&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 100px; font-weight: bold;">Date
            </td>
            <td>
                <input id="txtDDate" type="text" style="width: 85px; width: 144px;" class="textDate" />
            </td>

            <td style="width: 100px; font-weight: bold;">Premises                
            </td>
            <td>
                <select id="ddlPremises" title="select unit" style="width: 150px;" class="DropDown">
                </select>
            </td>

            <td align="right">
                <input id="btnView" type="button" class="btnNew" value="Preview" />
                <%--  <input id="btnSave" type="button" class="btnNew" value="Save"  />--%>
            </td>
        </tr>
        <tr>
            <td style="width: 100px; font-weight: bold;">&nbsp;</td>
            <td>&nbsp;</td>
            <td style="width: 100px; font-weight: bold;">&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>

        <tr>
            <td colspan="5">
                <table id="tblDefect_and_Solution" class="TblClass" style="width: 100%; font-size: 12px; border-collapse: collapse" cellspacing="5" cellpadding="5" border="1">
                    <tbody>

                        <tr style="background-color: #c0c0c0; border-bottom: solid 1px #000000; height: 25px; font-weight: bold;">
                            <td class="InHead" style="width: 40px;">SL.NO</td>
                            <td class="InHead" style="width: 120px;">PREMISES</td>
                            <td class="InHead" style="width: 150px;">PROBLEM</td>
                            
                            <td class="InHead" colspan="3">SKETCH</td>
                            <td class="InHead" style="width: 150px;">SOLUTION</td>
                            <%--  <td style="width: 100px;">SKETCH 2</td>--%>
                            <%-- <td style="width: 100px;">SKETCH 3</td>--%>
                            <td style="width: 100px;"></td>
                        </tr>

                        <tr style="border-bottom: solid 3px #000000; height: 25px; font-weight: bold;">
                            <td></td>
                            <td>
                                <select id="ddlType" title="select Line" style="width: 110px !important;" class="DropDownNoBorder">                                    
                                    <option value="SEWING">SEWING</option>  
                                    <option value="EMB./PRINTING">EMB./PRINTING<</option>
                                    <option value="WASHING">WASHING</option>
                                    <option value="FINISHING">FINISHING</option>
                                    <option value="PACKING">PACKING</option>
                                </select>

                            </td>
                            <td rowspan="2">
                                <%--<input type="text" id="TxtProblem" style="width: 95% !important; text-transform: uppercase;height:50px;"  multiline class="textNormal" />--%>
                                <textarea id="TxtProblem" name="message" rows="3" cols="30"> </textarea>
                            </td>

                            <td rowspan="2">
                                <input type="file" id="txtfileupload1" class="txt" style="width: 80px" accept=".png, .jpg, .jpeg,.pdf" />
                            </td>
                            <td rowspan="2">
                                <input type="file" id="txtfileupload2" class="txt" style="width: 80px" accept=".png, .jpg, .jpeg,.pdf" />
                            </td>
                            <td rowspan="2">
                                <input type="file" id="txtfileupload3" class="txt" style="width: 80px" accept=".png, .jpg, .jpeg,.pdf" />
                            </td>
                            <td rowspan="2">
                                <textarea id="TxtSolution" name="message" rows="3" cols="28"> </textarea>
                                <%--<input type="text" id="TxtSolution" style="width: 95% !important; text-transform: uppercase;height:50px;" class="textNormal" />--%>
                            </td>
                            <%--     <td style="display:none;" rowspan="2"  >
                                <input type="file" id="txtfileupload4" class="txt" style="width: 80px" accept=".png, .jpg, .jpeg,.pdf" />
                            </td>--%>
                            <td style="width: 151px;" rowspan="2">
                                <input id="btnAdd" type="button" class="btnNew" value="Add" style="width: 75px" />
                                <input id="btnCancel" type="button" class="btnNew" value="Cancel" style="width: 50px; display: none" />
                            </td>
                        </tr>
                        <tr>
                            <td></td>
                            <td>
                                <input type="text" id="TxtStyle" style="width: 90% !important; text-align: left; text-transform: uppercase" class="textNormal" placeholder="Style" />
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
                        <table id="tblPrintInspectData" class="TblClass" style="width: 1000px; font-size: 12px; border-collapse: collapse" cellspacing="5" cellpadding="5" border="1">
                            <thead>
                                <tr style="background-color: #c0c0c0; border-bottom: solid 1px #000000; height: 25px; font-weight: bold;">

                                    <td class="InHead" style="width: 40px;">SL.NO</td>
                                    <td class="InHead" style="width: 120px;">PREMISES</td>
                                    <td class="InHead" style="width: 350px;">PROBLEM</td>
                                    <td class="InHead" style="width: 400px;" colspan="3">SKETCH</td>
                                    <td class="InHead" style="width: 350px;">SOLUTION</td>
                                </tr>
                            </thead>
                            <tbody>
                                <tr style="vertical-align: top;">
                                    <td colspan="7">Date :
                                        <label id="lbldate"></label>
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                </div>


                <div id="DvConfirm" style="display: none">
                    <label id="Lblmsg">Are sure to Delete ?</label>
                </div>

            </td>
        </tr>
    </table>

</asp:Content>

