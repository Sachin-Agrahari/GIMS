<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_New_View_Palla_MultiStyleReceiving" Codebehind="MultiStyleReceiving.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">


    <script type="text/javascript" src="/JS/scripts/jquery-1.11.1.min.js"></script>
    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>
    <script src="/JS/CommonProduEntry/Palla_JS/ProductionMultiStyle.js"></script>

    <link href="../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js" type="text/javascript"></script>
    <script src="../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <link href="../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <link href="../../../JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="../../../JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="../../../JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="../../../JS/CommnUserControl/igCombo/infragistics.lob.js"></script>
     <style>
        .btnCssPage {
            font: bold 11px Arial, Helvetica, sans-serif;
            color: green;
            text-align: center;
            width: 63px;
            height: 24px;
            cursor: pointer;
            border: 1px solid grey;
        }

        .Tdhead {
            font-family: Calibri;
            font-weight: bold;
            font-size: 12px;
        }

        .TdItem {
            font-family: Calibri;
            font-size: 12px;
        }

        .jqx-fill-state-normal {
            -moz-box-sizing: content-box;
            box-sizing: content-box;
            -ms-touch-action: none;
            font-family: Verdana,Arial,sans-serif;
            font-style: normal;
            font-size: 13px;
            border-color: #aaa;
            background: #dfeffc;
        }

    

        .ui-igcombo-list {
            max-height: 250px !important;
        }

        .DDLigCombo {
            border: 1px solid #c5dbec;
            background: #efefef url(images/ui-bg_glass_85_dfeffc_1x400.png) 50% 50% repeat-x !important;
            font-weight: bold;
            color: #2e6e9e;
            width: 205px;
            height: 25px;
        }

        .ui-igcombo-wrapper {
            position: relative;
            display: inline-block;
            overflow: visible;
            width: 203px !important;
            height: 29px !important;
        }

        .TheadNameStyle {
            font-family: Calibri;
            font-weight: bold;
            font-size: 12px;
        }

        .txtgrid {
            border: 1px solid #6bbad7;
            border-radius: 3px;
            height: 15px;
            box-shadow: 1px 1px 5px #6bbad7;
            text-align: center;
            width: 32px;
        }
    </style>



</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    
    <input type="hidden" id="Hdept_id" />
    <input type="hidden" id="Hedit" />
    <input type="hidden" id="HDept" />
    <input type="hidden" id="HDate" />
    <input type="hidden" id="HStyleID" />
    <input type="hidden" id="HPremises" />
    <input type="hidden" id="HKeyNo" />
    <input type="hidden" id="HStyleName" />
    <input type="hidden" id="HProcessName" />
    <input type="hidden" id="HBuyer" />
    <input type="hidden" id="HJobber" />
    <input type="hidden" id="HchallanNo" />
    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HEdpNumber" />
    <input type="hidden" id="HtextRate" />
    <input type="hidden" id="HLoginname" />
    <input type="hidden" id="HPrint" />
    <input type="hidden" id="HOrderType" />
    <input type="hidden" id="HSizeType" />
    <input type="hidden" id="HProcessType" />
    <input type="hidden" id="HSpecialPer" />
    
    <label id="LblAddEdit" style="display: none"></label>

    <div style="width: 100%; max-width: 1300px">

        <div style="width: 100%;min-width: 1000px;">
            <table >
                <tr>
                    <td colspan="6">
                        <h1>
                            <label id="LblMainHeading"></label>
                        </h1>
                    </td>
                </tr>
                <tr>
                    <td class="TheadNameStyle">Challan Number</td>
                    <td class="TheadNameStyle">
                        <label id="lblGenchallaneno"></label>
                    </td>
                    <td class="TheadNameStyle">Date</td>
                    <td>
                        <select id="DDLChallanDate">
                            <option value="0">-Select-</option>

                        </select>
                    </td>
                    <td></td>
                    <td style="float: right">
                        <input type="button" id="btnEdit" value="Edit" class="btnCssPage">
                        <input type="button" id="btnAdd" value="Add" class="btnCssPage" />
                        <input type="button" id="btnSaveRateCheck" value="Save" class="btnCssPage" />
                        <input type="button" id="btnPrint" value="Print" class="btnCssPage">
                    </td>
                          
                </tr>
                <tr>
                    <td class="TheadNameStyle">From Party</td>
                    <td id="TdDvFromParty">
                        <div id="DvFromParty"></div>
                    </td>
                    <td class="TheadNameStyle">To Party</td>
                    <td>
                        <div id="DvToParty"></div>
                    </td>
                    <td></td>
                    <td></td>
                </tr>
                <tr>
                    <td class="TheadNameStyle">Enter Remark </td>
                    <td colspan="5">
                        <input id="txtEnterRemark" type="text" style="width: 98%; border: 1px solid #efefef" />
                    </td>


                </tr>
                <tr>
                    <td colspan="6">
                        <div style="width: 100%">
                            <table id="BindGridPallaOrder"></table>
                            <div id="Pagging"></div>
                        </div>
                    </td>
                </tr>
            </table>
        </div>

    </div>
    <div id="DvSearch" style="width: 200px; display: none;">
        <table>
            <tr>
                <td class="Tdhead">Buyer</td>
                <td class="TdItem">
                    <div id="DvBuyer"></div>
                </td>
            </tr>
            <tr>
                <td class="Tdhead">Style</td>
                <td class="TdItem">
                    <input id="ddlStyle" />

              <%--      <select id="ddlStyle" class="ui-igcombo-wrapper"></select>--%>

                    <%--<div id="ddlStyle"></div>--%>
                </td>
            </tr>

            <tr>
                <td class="Tdhead">Key Number</td>
                <td class="TdItem">
                        <input id="ddlKeyNo" />
                  <%--  <select id="ddlKeyNo" class="ui-igcombo-wrapper"></select>--%>

                </td>
            </tr>

            <tr>
                <td class="Tdhead" colspan="2" style="text-align: center; color: red; font-weight: bold">Or </td>

            </tr>
            <tr>
                <td class="Tdhead">Challan No</td>
                <td class="TdItem">
                    <div id="DvChallanNo"></div>
                </td>
            </tr>

                <tr>
                <td class="Tdhead" colspan="2" align="center">
                    <br /><br />
                    <input type="button" id="BtnShowData" class="btnNew" value="Add" />
                </td>
                
            </tr>

        </table>

    </div>
    <div id="dialog" title="Confirmation Required" style="display: none; font-size: 12px;">
    </div>

    <div id="DvEditChallanSearch" style="width: 200px; display: none;">
        <center>
        <table style="width:100%">
             <tr>
                <td class="TheadNameStyle" style="width:130px;">Party
                </td>
                <td>
                    <div id="DvPartyEdit"></div>
                </td>
            </tr>

            <tr>
                <td class="TheadNameStyle">Buyer
                </td>
                <td>
                    <div id="DvBuyerEdit"></div>
                </td>
            </tr>
            <tr>
                <td class="TheadNameStyle">Style
                </td>
                <td>
                    <div id="DvStyleEdit"></div>
                </td>
            </tr>
            <tr>
                <td class="TheadNameStyle">Key Number
                </td>
                <td>
                    <div id="DvKey_numberEdit"></div>
                </td>
            </tr>
            <tr>
                <td class="TheadNameStyle">Challan #
                </td>
                <td>
                    <div id="DvChallanNoEdit"></div>
                </td>
            </tr>
        </table>
            </center>
    </div>
  
</asp:Content>

