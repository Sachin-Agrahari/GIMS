<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_Report_LearingCurve_Learning_Curve" Codebehind="Learning_Curve.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <style type="text/css">
        .auto-style1 {
            height: 23px;
        }
    </style>
    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <link href="../../css/Master/Learning_Curve/Learning_Curve.css" rel="stylesheet" />
    <script src="../../JS/Master/Learning_Curve/Learning_Curve.js"></script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HCompCode" />
    <div style="width: 800px; box-shadow: 1px 1px 5px #CCC; border-radius: 2px; border: 1px solid #CCC;" align="center">
        <table style="box-shadow: 1px 1px 5px #CCC; border-radius: 2px; border: 1px solid #CCC; display: none" class="hideshowtble" id="HideShow">
            <tr>
                <td class="tdhide" style="width: 188px;">
                    <label id="lblStyleEdit" class="lblheader">Learning Curve Description:</label>
                </td>
                <td>
                    <div class="select-editable" style="width: 159px;">
                        <select id="DDLLCDescription" style="width: 160px;">
                        </select>
                    </div>
                </td>
            </tr>
            <tr>
                <td></td>
                <td>
                    <input type="button" id="btnEdit" value="ADD" class="btnCommon" /></td>
            </tr>
        </table>
        <table>
            <tr>
                <td>
                    <label id="lblAddMore" class="HeaderText">ADD MORE</label></td>
                <td>
                    <label id="lbllearningCurve" class="HeaderText">Learning Curve</label></td>
                <td style="float: right;">

                    <input type="button" id="btnAdd" value="EDIT" class="btnCommon" />

                    <input type="button" id="btnSave" value="SAVE" class="btnCommon" />

                    <input type="button" id="btnExit" value="EXIT" class="btnCommon" />

                    <input type="button" id="btnCLR" value="CRL" class="btnCommon" />

                    <input type="button" id="btnPrint" value="PRINT" class="btnCommon" />

                </td>
            </tr>
            <tr>
                <td colspan="3">
                    <hr />
                </td>
            </tr>
            <tr>
                <td colspan="2" style="vertical-align: top">
                    <table style="width: 431px">
                        <tr>
                            <td class="auto-style1">

                                <label class="lbltable2">Learning Curve Description</label></td>
                            <td class="auto-style1">
                                <div class="select-editable" style="width: 264px;">
                                    <select id="DDLLearnCurveDec" style="width: 265px;"></select>
                                    <input type="text" id="txtLearnCurveDec" onkeyup="Onblur()" />
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td style="height: 47px">
                                <label class="lbltable2">Buyer Name</label></td>
                            <td style="height: 47px">
                                <div class="select-editable" style="width: 263px;">
                                    <select id="DDLBuyer" style="width: 264px;">
                                    </select>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td style="height: 27px">
                                <label class="lbltable2">Garment Description</label></td>
                            <td>
                                <div class="select-editable" style="width: 263px;">
                                    <select id="DDLGDescription" style="width: 264px;">
                                    </select>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td style="vertical-align: top;">
                                <label class="lbltable2">Remarks</label>

                            </td>
                            <td>
                                <textarea id="txtarea" class="txtarea" rows="8" style="resize: none">

                                </textarea>
                            </td>
                        </tr>
                    </table>

                </td>
                <td colspan="2" style="height: 320px;">
                    <table>
                        <tr>
                            <td style="width: 339px;">
                                <div class="CSSTableGenerator" id="Efficence">
                                    <table>
                                        <tr>
                                            <td style="width: 120px; text-align: center; font-family: Calibri; font-size: 12px; font-weight: bold;">DAYS</td>
                                            <td style="text-align: center; font-family: Calibri; font-size: 12px; font-weight: bold;">EFFICIENCY</td>
                                        </tr>
                                    </table>
                                    <table style="width: 338px" id="DayWiseEfficience">

                                        <tr class="hidetr" style="border-top: 1px solid">
                                            <td>
                                                <label id="lblDAY-1">DAY-01</label></td>
                                            <td>
                                                <input type="text" id="txtDay_1" class="txtDays" onkeyup="CheckValidate(this)" value="0" /></td>
                                        </tr>
                                        <tr class="hidetr">
                                            <td>
                                                <label id="lblDAY-2">DAY-02</label></td>
                                            <td>
                                                <input type="text" id="txtDay_2" class="txtDays" onkeyup="CheckValidate(this)" value="0" /></td>
                                        </tr>
                                        <tr class="hidetr">
                                            <td>
                                                <label id="lblDAY-3">DAY-03</label></td>
                                            <td>
                                                <input type="text" id="txtDay_3" class="txtDays" onkeyup="CheckValidate(this)" value="0" /></td>
                                        </tr>
                                        <tr class="hidetr">
                                            <td>
                                                <label id="lblDAY-4">DAY-04</label></td>
                                            <td>
                                                <input type="text" id="txtDay_4" class="txtDays" onkeyup="CheckValidate(this)" value="0" /></td>
                                        </tr>
                                        <tr class="hidetr">
                                            <td>
                                                <label id="lblDAY-5">DAY-05</label></td>
                                            <td>
                                                <input type="text" id="txtDay_5" class="txtDays" onkeyup="CheckValidate(this)" value="0" /></td>
                                        </tr>
                                        <tr class="hidetr">
                                            <td>
                                                <label id="lblDAY-6">DAY-06</label></td>
                                            <td>
                                                <input type="text" id="txtDay_6" class="txtDays" onkeyup="CheckValidate(this)" value="0" /></td>
                                        </tr>
                                        <tr class="hidetr">
                                            <td>
                                                <label id="lblDAY-7">DAY-07</label></td>
                                            <td>
                                                <input type="text" id="txtDay_7" class="txtDays" onkeyup="CheckValidate(this)" value="0" /></td>
                                        </tr>
                                        <tr class="hidetr">
                                            <td>
                                                <label id="lblDAY-8">DAY-08</label></td>
                                            <td>
                                                <input type="text" id="txtDay_8" class="txtDays" onkeyup="CheckValidate(this)" value="0" /></td>
                                        </tr>
                                        <tr class="hidetr">
                                            <td>
                                                <label id="lblDAY-9">DAY-09</label></td>
                                            <td>
                                                <input type="text" id="txtDay_9" class="txtDays" onkeyup="CheckValidate(this)" value="0" /></td>
                                        </tr>
                                        <tr class="hidetr">
                                            <td>
                                                <label id="lblDAY-10">DAY-10</label></td>
                                            <td>
                                                <input type="text" id="txtDay_10" class="txtDays" onkeyup="CheckValidate(this)" value="0" /></td>
                                        </tr>
                                    </table>
                                </div>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>

        </table>


    </div>
    <br />


</asp:Content>

