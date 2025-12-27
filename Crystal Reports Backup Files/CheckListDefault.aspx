<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Reports_Production_CheckListDefault" Codebehind="CheckListDefault.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="../../JS/CommnUserControl/jquery.jqGrid.min.js"></script>
    <script src="../../JS/CommnUserControl/grid.locale-en.js"></script>
    <link href="../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <script src="../../JS/CheckList/CheckList-3.4.js"></script>
    <link href="../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/scripts/jquery-1.11.1.min.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>

    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.lob.js"></script>

    <style type="text/css">
        .subject-info-box-1,
        .subject-info-box-2 {
            float: left;
            width: 262px;
            height: 250px;
            padding: 0;
        }

        .subject-info-arrows {
            float: left;
            width: 10%;
            width: 70%;
            margin-bottom: 5px;
        }

        .form-control {
            width: 260px;
            height: 220px;
            background-color: WhiteSmoke;
            border: 1px solid gray;
        }

        .Label {
            font-family: Calibri;
            font-size: 15px;
            width: 55px;
            font-weight: bold;
            padding-left: 8px;
        }

        h1 {
            padding: 0px;
            margin: 0px;
            font: Normal 20px Arial, Helvetica, sans-serif;
            color: #000000;
            line-height: 36px;
        }

        .Hide {
            display: none;
        }

        .select-editable {
            position: relative;
            background-color: white;
            border: 1px solid #D1C7AC;
            width: 120px;
            height: 18px;
            height: 20px;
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

            .select-editable input {
                border-style: none;
                border-color: inherit;
                border-width: medium;
                position: absolute;
                top: 0px;
                left: 0px;
                width: 246px;
                padding: 1px;
                font-size: 12px;
                height: 18px;
            }

                .select-editable select:focus, .select-editable input:focus {
                    outline: none;
                }

        div.ui-datepicker {
            font-size: 10px;
        }

        .Mulibutton {
            width: 43px;
            height: 28px;
            cursor: pointer;
            border: 1px solid #D1C7AC;
        }

        .DeActive {
            background-color: whitesmoke;
        }

        .Active {
            background-color: #A1C8EA;
        }

        .Buttn {
            background: linear-gradient(to bottom, #3498DB, #2980B9) repeat scroll 0% 0% #3498DB;
            border-radius: 6px;
            font-family: Arial;
            color: #FFF;
            font-size: 12px;
            padding: 5px 5px 4px 9px;
            text-decoration: none;
            vertical-align: middle;
            width: 78px;
            height: 27px;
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

        .ui-igcombo-list {
            height: 200px;
            max-height: 250px;
        }

        /*.ui-igcombo-list-overflow {
            height: 50px;
            max-height: 40px;
        }*/
        .DDlNormal {
            width: 135px;
            border: 1px solid #C5DBEC;
            font-size: 12px;
            height: 28px;
            border-radius: 5px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HCompCode" />
    <input type="hidden" id="transferdatafrom" value="" />
    <input type="hidden" id="transferdatafromData" value="" />
    <input type="hidden" id="transferdatato" />
    <input type="hidden" id="HPrimisesID" />

    <input type="hidden" id="HStyleID" value="0" />
    <input type="hidden" id="HKeyNo" value="0" />
    <input type="hidden" id="HReportType" value="0" />

    <table style="width: 938px">
        <tr>
            <td align="left" style="font-family: Calibri; font-size: 15px; font-weight: bold;">
                <label id="LblmainHead">Daily CheckList Report</label>
            </td>
            <td align="right" style="padding-right: 10px;">
                <select id="BtnExportToexcel" class="btnNew" style="width: 120px;">
                    <option value="0">Export To Excel</option>
                    <option value="1">Detail</option>
                    <option value="2">Monthly Summary</option>
                    <option value="3">Monthly Summary Edit</option>
                </select>
                <%--<input type="button" class="btnNew" id="BtnExportToexcel" value="Export To Excel" style="width: 120px;" />--%>
                <input type="button" class="btnNew" id="ViewReport" value="Detail" />
                <input type="button" class="btnNew" id="ViewReportSummary" value="Summary" />
                <input type="button" class="btnNew" id="MonthReportSummary" style="width: 110px;" value="Month Summary" />
            </td>
        </tr>
    </table>
    <div style="width: 950px; box-shadow: 1px 1px 5px #362121; border-radius: 2px; border: 1px solid #362121; border-radius: 5px;">
        <table style="width: 1037px;">
            <tr>
                <td>
                    <table style="width: 1037px">
                        <tr>
                            <td colspan="7">
                                <table style="float: left; width: 100%">
                                    <tr>
                                        <td class="Label">
                                            <label>
                                                <input type="checkbox" onclick="Formandtodate(this)" id="CHKCompl" value="0" />From
                                            </label>
                                        </td>
                                        <td>:</td>
                                        <td>
                                            <input type="text" id="txtFromDt" style="width: 83px; height: 25px; border-radius: 5px; background-color: white; border: 1px solid #D1C7AC;" disabled="disabled" />
                                        </td>
                                        <td class="Label" style="width: 70px;">To</td>
                                        <td>:</td>
                                        <td>
                                            <input type="text" id="txtToDt" style="width: 83px; height: 25px; border-radius: 5px; background-color: white; border: 1px solid #D1C7AC;" disabled="disabled" />
                                        </td>

                                        <td align="right" style="padding-right: 100px;">
                                            <label style="font-family: Calibri; font-size: 12px; font-weight: bold;">
                                                <input type="radio" id="ChkInternal" name="ChallanType" value="0" />
                                                Internal</label>
                                            <label style="font-family: Calibri; font-size: 12px; font-weight: bold;">
                                                <input type="radio" id="ChkExternal" name="ChallanType" value="1" />
                                                External</label>
                                            <label style="font-family: Calibri; font-size: 12px; font-weight: bold;">
                                                <input type="radio" id="ChkBoth" name="ChallanType" value="2" checked="checked" />
                                                Both</label>
                                            <input type="button" id="BtnExecute" value="Execute" class="btnNew" />
                                        </td>

                                    </tr>
                                </table>
                            </td>

                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="7">
                    <table style="float: left">
                        <tr>
                            <td class="Label">Unit</td>
                            <td>:</td>
                            <td>
                                <div id="pcom" style="height: 50px;"></div>

                            </td>
                            <td class="Label">Buyer</td>
                            <td>:</td>
                            <td>

                                <div id="DvBuyer"></div>
                            </td>

                            <td class="Label">Style</td>
                            <td>:</td>
                            <td>
                                <div id="DvStyle"></div>
                            </td>
                            <td class="Label">Key No </td>
                            <td>:</td>
                            <td>

                                <div id="DvKeyNo"></div>

                                <div id="dv_ShortBy" style="margin-top: -50px; position: absolute; margin-left: -125px;">
                                    <span style="font-weight: bold; font-size: 12px;">Sort By </span>
                                    <label>
                                        <input type="radio" id="RdSortStyle" name="SortBy" value="0" />
                                        <span style="font-weight: bold"></span>Style</label>
                                    <label>
                                        <input type="radio" id="RdSortLine" name="SortBy" checked="checked" value="1" />
                                        <span style="font-weight: bold"></span>Line No</label>
                                </div>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr id="TrAdvance">
                <td colspan="9">
                    <img src="../../images/AdFilter.png" id="imgExpand" width="20" height="20" title="Advance Filter" class="Expand" style="cursor: pointer" />
                    <span id="SpanExpand" style="font-size: 12px; font-family: Calibri; cursor: pointer" class="Expand">Advance Filter</span></td>
            </tr>
            <tr>
                <td colspan="9">
                    <div id="DivAdFilter" style="display: none; width: 939px">
                        <table style="width: 939px">
                            <tr>
                                <td class="Label">EDP</td>
                                <td>:</td>
                                <td>
                                    <select id="ddl_EdpNo" class="DDlNormal" style="width: 160px;"></select>
                                </td>


                                <td class="Label">Print </td>
                                <td>:</td>
                                <td>
                                    <select id="ddl_Print" class="DDlNormal"></select>
                                </td>

                                <td class="Label">Colour </td>
                                <td>:</td>
                                <td>

                                    <select id="ddl_Colour" class="DDlNormal"></select>
                                </td>

                                <td class="Label">Party</td>
                                <td>:</td>
                                <td>
                                    <select id="ddl_Party" class="DDlNormal"></select>
                                </td>

                                <td>
                                    <label>
                                        <input type="checkbox" id="ChkMIS" value="0" />MIS</label>

                                </td>

                            </tr>
                            <tr>

                                <td class="Label">Description </td>
                                <td>:</td>
                                <td>
                                    <select id="ddl_Desc" style="width: 160px;" class="DDlNormal"></select>
                                </td>

                                <td colspan="5"></td>
                                <td colspan="4">
                                    <fieldset style="height: 20px;">
                                        <legend><b>Group</b> </legend>
                                        <table style="width: 100%; margin-top: -17px; padding-left: 30px;">
                                            <tr>
                                                <td class="Label">
                                                    <input type="checkbox" id="chkGroupColour" />
                                                    Colour
                                                </td>
                                                <td class="Label">
                                                    <input type="checkbox" id="chkGroupPrint" />
                                                    Print
                                                </td>
                                                <td class="Label">
                                                    <input type="checkbox" id="chkGroupCountry" />
                                                    Country
                                                </td>
                                            </tr>
                                        </table>
                                    </fieldset>
                                </td>
                                <%--  <td></td>
                                <td></td>
                                <td colspan="2"></td>--%>
                            </tr>

                            <tr style="display: none;">

                                <td class="Label">Fabric </td>
                                <td>:</td>
                                <td>
                                    <select id="ddl_Fabric" style="width: 160px;" class="DDlNormal"></select>
                                </td>


                                <td class="Label">Quality </td>
                                <td>:</td>
                                <td>
                                    <select id="ddl_Quality" style="width: 160px;" class="DDlNormal"></select>
                                </td>
                                <td colspan="2"></td>
                                <td colspan="6"></td>
                            </tr>

                        </table>
                    </div>
                </td>
            </tr>
            <tr>
                <td colspan="7">
                    <table style="width: 90%" align="center">
                        <tr>
                            <td class="Label">Job</td>
                            <td>:</td>
                            <td style="font-family: Calibri; font-size: 12px; padding-left: 3px;">
                                <div class="subject-info-box-1">

                                    <select multiple="multiple" id='lstBox1' class="form-control" title="Please type for Search and Ctrl+select multiple select">
                                    </select>
                                    <%--  <select id="DDLSearch" style="display: none"></select>--%>
                                </div>



                            </td>
                            <td style="width: 96px;" align="center">
                                <div class="subject-info-arrows text-center">
                                    <input type='button' id='btnAllRight' value='>>' class="Mulibutton" /><br />
                                    <input type='button' id='btnRight' value='>' class="Mulibutton" /><br />
                                    <input type='button' id='btnLeft' value='<' class="Mulibutton" /><br />
                                    <input type='button' id='btnAllLeft' value='<<' class="Mulibutton" />
                                </div>

                            </td>
                            <td class="Label" style="width: 86px;">Selected Job</td>
                            <td>:</td>
                            <td style="font-family: Calibri; font-size: 12px; padding-left: 3px;">
                                <div class="subject-info-box-2">
                                    <select multiple="multiple" id='lstBox2' class="form-control" title="Please type for Search and Ctrl+select multiple select">
                                    </select>
                                </div>

                            </td>

                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </div>
    <div id="DivStyle" style="display: none; width: 900px;">
        <table style="margin-bottom: 3px;">
            <tr>
                <td style="width: 60px">Style:
                </td>
                <td>
                    <input id="txtsearchstyle" type="text" style="position: absolute; margin-top: -8px; width: 106px; height: 15px; border: 1px solid rgb(216, 198, 198);" class="form-control" />
                </td>
                <td style="width: 73%"></td>
                <td>
                    <input type="button" id="btnSearchStyle" value="View" class="Buttn" style="width: 57px;" />
                </td>
            </tr>
        </table>
        <table id="JqGridStyleWise"></table>
        <div id="JqGridStyleWisePagging"></div>
    </div>
    <div id="wait">
        <div>
            <br />
            <br />

            <img src='/images/updateProgress.gif' />
            <br />
            Please Wait While Loading Data ...
        </div>
    </div>


</asp:Content>

