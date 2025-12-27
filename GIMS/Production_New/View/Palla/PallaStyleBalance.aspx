<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_New_CommonProduction_Production" CodeFile="PallaStyleBalance.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link href="/css/CommonProduction/PallaBalance.css" rel="stylesheet" />

    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>


    <script src="/Content/theme/plugins/select2/js/select2.min.js" type="text/javascript"></script>
    <link href="/Content/theme/plugins/select2/css/select2.min.css" rel="stylesheet" />


     <script src="/JS/CommonProduEntry/Palla_JS/ProductionPallaBalance-1.9.js"></script>

    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>


    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />

    <%--<script src="../../../JS/API/Style_Js-1.0.js"></script>--%>
   

    <style type="text/css">
        .select {
            font-size: 16px;
            position: relative;
            display: inline-block;
        }

            .select select {
                outline: none;
                -webkit-appearance: none;
                display: block;
                /*padding: 1.2em 3em 1.3em 1.5em;*/
                margin: 0;
                transition: border-color 0.2s;
                /*border: 5px solid #EB5168;*/
                border: 5px solid #FFF;
                border-radius: 5px;
                background: #fff;
                color: #555;
                line-height: normal;
                font-family: inherit;
                font-size: inherit;
                line-height: inherit;
                font-weight: bold;
                font-size: 20px;
                width: 550px;
                text-align: center;
            }

            .select .arr {
                background: #fff;
                bottom: 5px;
                position: absolute;
                right: 5px;
                top: 5px;
                width: 50px;
                pointer-events: none;
            }

                .select .arr:before {
                    content: '';
                    position: absolute;
                    top: 50%;
                    right: 24px;
                    margin-top: -5px;
                    pointer-events: none;
                    /*border-top: 10px solid #EB5168;*/
                    border-top: 10px solid black;
                    border-left: 10px solid transparent;
                    border-right: 10px solid transparent;
                    width: auto;
                }

                .select .arr:after {
                    content: '';
                    position: absolute;
                    top: 50%;
                    right: 28px;
                    margin-top: -5px;
                    pointer-events: none;
                    border-top: 6px solid #fff;
                    border-left: 6px solid transparent;
                    border-right: 6px solid transparent;
                    margin-left: 5px;
                }

        .select2-container .select2-selection--single {
            height: 35px !important;
            font-size: 15px !important;
            padding: 0.375rem 0.75rem !important;
            border: 1px solid #ccc !important;
            border-radius: 0.25rem !important;
        }


        .select2-container--default .select2-selection--single .select2-selection__rendered {
            line-height: 1.5 !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <input type="hidden" id="HDepID" />
    <input type="hidden" id="HInOutHouse" />
    <input type="hidden" id="HCompCode" />
    <input type="hidden" id="HiAdddays" />
    <input type="hidden" id="Holiday" />
    <input type="hidden" id="HLoginName" />
    <input type="hidden" id="HProcessType" />
    <input type="hidden" id="HActProType" />
    <div style="width: 100%;" align="center" id="MainDiv">
        <table id="tbleprint">
            <tr>
                <td colspan="12">
                    <table class="tbl">
                        <tr>
                            <td colspan="12" align="center">
                                <label style="width: 395px; font-weight: bold; font-size: 16px; display: none" id="lbldepartment"></label>
                                <div class="select" id="DvMisc">
                                    <span class="arr"></span>
                                    <select id="DDLMiscProcess" title="Select misc Process ">
                                    </select>
                                </div>

                            </td>
                        </tr>
                        <tr>
                            <td style="width: 61px">
                                <label id="lblPremises" class="lblheader">Premises:</label>
                            </td>
                            <td style="width: 100px">
                             
                                    <select id="DDLPremiss" style="width: 87px;height: 35px;" disabled="disabled"></select>
                                
                            </td>
                            <td style="width: 52px">
                                <label id="lblDate" class="lblheader">Date:</label>
                            </td>
                            <td style="width: 89px">
                                <select id="DDLDate" style="width: 125px; border: 1px solid Grey; height: 35px;"></select>
                            </td>
                            <td style="width: 52px">
                                <label class="lblheader">Style:</label>
                            </td>
                            <td style="width: 200px">
                                <select id="ddlStyle"></select>
                            </td>
                            <td style="width: 66px">
                                <label id="lbltype" class="lblheader" style="display: none">Emb Type:</label>
                            </td>
                            <td style="width: 130px;">
                                <div class="select-editable" id="DivEmbType" style="width: 125px; float: left; display: none">
                                    <select id="DDLType" style="width: 125px"></select>
                                </div>
                            </td>
                            <td style="width: 52px"></td>
                            <td></td>
                            <td class="tdJobber">
                                <label id="lblJobber" class="lblheader">Jobber:</label>
                            </td>
                            <td class="tdJobber" style="width: 180px">
                                <div class="select-editable" style="width: 135px; float: left">
                                    <select id="DDLJobber" style="width: 135px;">
                                    </select>
                                </div>
                            </td>
                            <td style="width: 160px" align="right">
                                <input id="btnview" type="button" value="View" class="iputbtn" style="width: 75px; border: 2px solid groove !important" />
                                <input id="btnEdit" type="button" value="Edit" class="iputbtn" style="width: 75px; border: 2px solid groove !important; display: none" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td onclose="10">
                    <table style="float: right; margin-left: 182px" class="hideshowtble" id="HideShow">
                        <tr>
                            <td class="tdhide" style="width: 58px;">
                                <label id="lblStyleEdit" class="lblheader">Style:</label>
                            </td>
                            <td class="tdhide" style="width: 126px">
                                <div class="select-editable" style="width: 125px">
                                    <select id="DDLStyleEdit" style="width: 125px"></select>
                                </div>
                            </td>
                            <td class="tdhide" style="width: 55px;">
                                <label id="lblJobberEdit" class="lblheader">Jobber:</label>
                            </td>
                            <td class="tdhide" style="width: 126px;">
                                <div class="select-editable" style="width: 135px;">
                                    <select id="DDLJobberEdit" style="width: 135px;">
                                    </select>
                                </div>
                            </td>
                            <td class="tdhide" style="width: 105px;">
                                <label id="lblChallanNumber" class="lblheader">Challan Number:</label>
                            </td>
                            <td class="tdhide" style="width: 126px;">
                                <div class="select-editable" style="width: 135px;">
                                    <select id="DDLChallanNumberEdit" style="width: 135px;">
                                    </select>
                                </div>
                            </td>
                            <td>
                                <img src="/images/Delete.png" style="width: 20px; height: 20px; position: absolute; margin-top: -25px;" id="imageClose" />
                            </td>
                            <td></td>
                            <td></td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="12" style="padding-left: 10px;">
                    <table id="MainGrid" style="max-width: 1250px">
                        <tr>
                            <td>
                                <table id="CommProductionGrid"></table>
                                <div id="Pagging"></div>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </div>


</asp:Content>

