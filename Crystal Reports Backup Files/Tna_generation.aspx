<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="TNA_TnaGeneration_Tna_Generetion" CodeFile="Tna_generation.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/scripts/jquery-1.11.1.min.js"></script>

    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>


    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <link href="/css/TnaGeneration/TnaGeneration_Css.css" rel="stylesheet" />
    <script src="/JS/TnaGeneration/TnaGeneration_Js-3.3.js" type="text/javascript"></script>
    <%--   <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script> --%>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js" type="text/javascript"></script>
    <script src="../../JS/CommnUserControl/Date.js" type="text/javascript"></script>

    <style>
        .ui-jqgrid .ui-jqgrid-htable th div {
            height: 37px !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HUName" />
    <input type="hidden" id="HCompanyName" />
    <input type="hidden" id="HsoftUserName" />
    <input type="hidden" id="HCompID" />
    <input type="hidden" id="HMultiCompcode" />
    <input type="hidden" id="HaddEdit" value="0" />
    <input type="hidden" id="HUId" />
    <input type="hidden" id="HDateCalculate" value="" />
    <input type="hidden" id="HDelPer" value="0" />
    <input type="hidden" id="HProdMerchant" value="0" />
    <input type="hidden" id="HPMerchant" value="0" />
    <input type="hidden" id="HDeleteColorFlag" value="0" />

    <input type="hidden" id="HTemp_Type" value="" />
    <input type="hidden" id="HKeyNo" value="" />
    <input type="hidden" id="HStyleID" value="" />
    <input type="hidden" id="HBuyerID" value="" />
    <input type="hidden" id="HTemp_Name" value="" />
    <input type="hidden" id="HAutoSave" value="" />

    <table style="margin-bottom: 0px" class="tableshadow">
        <tr style="box-shadow: 1px 1px 5px #CCC; border-radius: 2px; border: 1px solid #CCC;">
            <td colspan="2">
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 367px;">
                            <label class="lblTnaGen" style="font-size: 17px">Order Wise Time and Action</label></td>
                        <td>
                            <table>
                                <tr>
                                    <td style="width: 480px; text-align: right">
                                        <input type="button" id="btnADD" class="ButtonNormal" value="Add" />
                                        <input type="button" id="btnEDIT" class="ButtonNormal" value="Modify" />
                                        <input type="button" id="btnCopy" class="ButtonNormal" value="Copy" />
                                        <input type="button" id="btnSave" class="ButtonNormal" value="Save" />
                                        <input type="button" id="btnUpdate" style="display: none" class="ButtonNormal" value="Update" />
                                        <input type="button" id="btnDel" style="display: none" class="ButtonNormal" value="Delete" />
                                        <input type="button" id="btnPrint" style="display: none" class="ButtonNormal" value="Print" />
                                        <input type="button" id="btnRepresh" class="ButtonNormal" value="Refresh" /></td>
                                    <td>
                                        <input checked="checked" type="radio" id="Unshipped" value="0" name="shipped" />
                                        <span class="lblTnaGen">UN SHIPPED</span>
                                        <input type="radio" id="shipped" name="shipped" value="1" />
                                        <span class="lblTnaGen">SHIPPED</span>
                                    </td>
                                </tr>
                            </table>
                            <label class="lblTnaGen" style="display: none">Premises</label><div id="DivUnit" style="display: none">
                                <div class="select-editable" style="width: 188px; border-radius: 3px;">
                                    <input type="text" id="TxUnit" style="position: absolute; width: 188px; height: 15px;" readonly="readonly" />
                                </div>
                                <div id="DDL_Unit" class="Typemultiselect" style="background-color: white; width: 188px; height: 145px; margin-top: 0px; z-index: 9990; position: absolute; display: none; overflow: auto; border: 1px solid #C5C5E3;">
                                    <div id="DDUnit" style="margin-left: 2px; font-family: Calibri; font-size: 13px; background-color: white;">
                                    </div>
                                </div>
                            </div>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td style="vertical-align: top">
                <table style="height: 100%; width: 600px; border-right: 2px solid #b8c6b8">

                    <tr>
                        <td>
                            <label class="lblTnaGen">Buyer</label></td>
                        <td>
                            <label class="lblTnaGen">Style No</label></td>
                        <td>
                            <label class="lblTnaGen">Key No</label></td>
                        <td>
                            <label class="lblTnaGen">FR Style</label></td>

                    </tr>
                    <tr>
                        <td>
                            <label class="custom-select">
                                <select id="DDLBuyer" style="width: 132px;">
                                    <option value="0">-Select-</option>
                                </select>
                            </label>
                        </td>
                        <td>

                            <label class="custom-select">
                                <div id="DDLStyleNo"></div>

                            </label>
                        </td>
                        <td>
                            <label class="custom-select">
                                <select id="DDLKeyNo" style="width: 132px;">
                                    <option value="0">-Select-</option>
                                </select>
                            </label>
                        </td>
                        <td style="">
                            <div style="width: 130px; border: 1px solid grey">
                                <label class="lblTnaGen" id="lblfrStyle">XXXXXXXX</label>
                            </div>

                        </td>
                    </tr>
                    <tr>
                        <td>
                            <label class="lblTnaGen">Order Date(T&A Confirm)</label></td>
                        <td>
                            <label class="lblTnaGen">PCD Date</label></td>
                        <td>
                            <label class="lblTnaGen">Ex Factory Date</label>
                            <span style="float: right; margin-right: 21px;" class="lblTnaGen">Days</span>
                        </td>
                        <td>
                            <label class="lblTnaGen">Order Date</label></td>
                    </tr>
                    <tr>
                        <td>
                            <input type="text" class="txtTna" id="txtorderdttac" style="width: 100px; text-align: left" readonly="readonly" />
                            <img src="../../images/Edit1.png" style="width: 20px; height: 20px; vertical-align: top" id="ImgeditTNAOrderDate" hidden="hidden" />
                        </td>
                        <td>
                            <input type="text" class="txtTna" id="txtorderpcddt" style="width: 130px; text-align: left" readonly="readonly" /></td>
                        <td>
                            <input type="text" class="txtTna" id="txtexfactorydate" style="width: 92px; text-align: left" readonly="readonly" />
                            <input type="text" class="txtTna" id="txtDays" style="width: 30px; text-align: left" readonly="readonly" />
                        </td>
                        <td>
                            <input type="text" class="txtTna" id="txtorderdate" style="width: 130px; text-align: left" readonly="readonly" /></td>
                    </tr>
                    <tr>
                        <td>
                            <label class="lblTnaGen">Ex Country Date</label></td>
                        <td>
                            <label class="lblTnaGen">PCD Date For Bulk</label></td>
                        <td>
                            <label class="lblTnaGen">Ex Factory Date For Bulk</label></td>
                        <td>
                            <label class="lblTnaGen">Quantity</label></td>
                    </tr>
                    <tr>
                        <td>
                            <input type="text" class="txtTna" id="txtexcountrydate" style="width: 100px; text-align: left" readonly="readonly" /></td>
                        <td>
                            <input type="text" class="txtTna" id="txtpcddateforbulk" style="width: 130px; text-align: left" readonly="readonly" /></td>
                        <td>
                            <input type="text" class="txtTna" id="txtexfactorydateBulk" style="width: 130px; text-align: left" readonly="readonly" /></td>
                        <td>
                            <input type="text" class="txtTna" id="txtquantity" style="width: 130px; text-align: right" onkeypress="return restrictInput(this, event,  integerOnly,5);" readonly="readonly" /></td>
                    </tr>
                    <tr>
                        <td>
                            <label class="lblTnaGen">Template</label></td>
                        <td>
                            <label class="custom-select">
                                <select id="DDLTemplate" style="width: 132px"></select>
                            </label>
                        </td>
                        <td colspan="2" align="center">
                            <input type="button" id="btnViewSktch" style="width: 270px" class="ButtonNormal" value="View Sketch / Garments Pic" /></td>
                    </tr>
                    <tr>
                        <td>
                            <label class="lblTnaGen">Sampling Merchant</label></td>
                        <td>
                            <label class="custom-select">
                                <select id="DDLSampling" style="width: 132px;"></select>
                            </label>

                        </td>
                        <td>
                            <label class="lblTnaGen">Production Merchant</label></td>
                        <td>
                            <label class="custom-select">
                                <select id="DDLProduction" style="width: 132px"></select>
                            </label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <label class="lblTnaGen">Fabric Coordinator</label></td>
                        <td>
                            <label class="custom-select">
                                <select id="DDLFabcCordinator" style="width: 132px;"></select>
                            </label>

                        </td>
                        <td>
                            <label class="lblTnaGen">Accessory Coordinator</label></td>
                        <td>
                            <label class="custom-select">
                                <select id="DDLAccCordinator" style="width: 132px">
                                </select>

                            </label>
                        </td>
                    </tr>

                </table>
            </td>
            <td style="vertical-align: top">
                <div style="width: 420px; height: 220px">
                    <table id="tnaGenerationg">
                    </table>
                </div>
                <input type="button" id="btnAddnew" style="width: 415px" class="ButtonNormal" value="Add New Row" />
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <div style="width: 100%; box-shadow: 1px 1px 5px #CCC; border-radius: 2px; border: 1px solid #CCC; height: 250px">
                    <table id="tnaGeneration">
                    </table>
                    <div id="Pagging"></div>
                </div>
            </td>
        </tr>
    </table>

    <div id="DVOrderConfirmation" style="display: none">

        <table>
            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Buyer</td>
                <td>
                    <input type="text" id="TxtConfirmBuyer" style="font-family: Calibri; font-size: 12px; border: 1px solid gray" readonly="readonly" />
                </td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Style No</td>
                <td>
                    <input type="text" id="TxtConfirmStyleNo" style="font-family: Calibri; font-size: 12px; border: 1px solid gray" readonly="readonly" />
                </td>
            </tr>

            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Key Number</td>
                <td>
                    <input type="text" id="TxtConfirmKeyNo" style="font-family: Calibri; font-size: 12px; border: 1px solid gray" readonly="readonly" />
                </td>
            </tr>

            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Order Rec Date</td>
                <td>
                    <input type="text" id="TxtConfirmRecOrderdate" style="font-family: Calibri; font-size: 12px; border: 1px solid gray" readonly="readonly" />
                </td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Order Confirmation Date</td>
                <td>
                    <input type="text" id="TxtConfirmOrderdate" style="font-family: Calibri; font-size: 12px; border: 1px solid gray" />
                </td>
            </tr>

            <tr>
                <td colspan="2" align="right">
                    <input type="button" id="BtnSaveConfirm" value="Save" class="ButtonNormal" />
                    <input type="button" id="BtnQuitConfirm" value="Quit" class="ButtonNormal" />
                </td>
            </tr>
        </table>
    </div>
    <div id="DialogCopy" style="display: none">
        <table>
            <tr>
                <td>Buyer</td>
                <td>Style</td>
                <td>Key Number</td>
            </tr>
            <tr>
                <td>
                    <label class="custom-select">
                        <select id="DDLCopyBuyer" class="DDLStyleNo" style="width: 120px"></select>
                    </label>
                </td>
                <td>
                    <label class="custom-select">
                        <select id="DDLCopyStyle" class="DDLStyleNo" style="width: 120px">
                            <option value="0">-Select-</option>
                        </select>
                    </label>
                </td>
                <td>
                    <label class="custom-select">
                        <select id="DDLCopyKeyNUmber" class="DDLStyleNo" style="width: 120px">
                            <option value="0">-Select-</option>
                        </select>
                    </label>
                </td>
            </tr>
            <tr>
                <td colspan="3" align="right">
                    <input type="button" id="BtnCopyShow" value="Copy" class="ButtonNormal" />
                </td>
            </tr>

        </table>
    </div>

    <div id="wait">
        <div style="height: 300px">
            <br />
            <br />
            <img src='../../images/updateProgress.gif' />
            <br />
            Please Wait While Loading Data ...
        </div>
    </div>

    <div id="DivAddNewRow" style="display: none">
        <table>
            <tr>
                <td style="width: 100px; font-size: 11px; font-weight: bold">Activity Name</td>
                <td>
                    <label class="custom-select">
                        <select id="DDLActivity" style="width: 132px; border: 1px solid Grey;" class="DDLACt_Name">
                            <option value="0">-Select-</option>
                        </select>
                    </label>
                </td>
                <td style="width: 100px; font-size: 11px; font-weight: bold">Dependant</td>
                <td>
                    <label class="custom-select">
                        <select id="DDLDependant" style="width: 132px; border: 1px solid Grey;" class="DDLDependent">
                            <option value="0">-Select-</option>
                        </select>
                    </label>
                </td>
                <td style="width: 100px; font-size: 11px; font-weight: bold">Dept. Name</td>
                <td>
                    <label class="custom-select">
                        <select id="DDLDeptName" style="width: 132px; border: 1px solid Grey;" class="DDLDeptName">
                            <option value="0">-Select-</option>
                        </select>
                    </label>
                </td>

            </tr>
            <tr>
                <td style="font-size: 11px; font-weight: bold">Res. Per. Type </td>
                <td>
                    <label class="custom-select">

                        <select id="DDLResPersonType" style="width: 132px; border: 1px solid Grey;" class="PersonType">
                            <option value="0">-Select-</option>
                            <option value="PROD MERCHANT">PROD MERCHANT</option>
                            <option value="PD MERCHANT">PD MERCHANT</option>
                            <option value="FAB CORDINATOR">FAB CORDINATOR</option>
                            <option value="ACC CORDINATOR">ACC CORDINATOR</option>
                        </select>
                    </label>
                </td>
                <td style="font-size: 11px; font-weight: bold">Days</td>
                <td>
                    <input id="TxtDays" value="0" onkeypress="return restrictInput(this, event, integerOnly);" maxlength="5"
                        style="width: 31px; border: 1px solid Grey; text-align: right" type="text" />
                </td>
                <td style="font-size: 11px; font-weight: bold">Target Date</td>
                <td>
                    <input class="txttargetdate" id="TextTargetDate" onkeypress="return restrictInput(this, event, integerOnly);"
                        style="width: 80px; border: 1px solid Grey; font-size: 11px;" type="text" />
                </td>
            </tr>
            <tr>
                <td style="font-size: 11px; font-weight: bold">Default Status</td>
                <td>
                    <label class="custom-select">
                        <select id="DDLStatus" style="width: 132px; border: 1px solid Grey;" class="DDLStatus">
                            <option value="YES" selected="selected">YES</option>
                            <option value="NO">NO</option>
                        </select>
                    </label>
                </td>
                <td style="font-size: 11px; font-weight: bold">DaysType </td>
                <td>
                    <label class="custom-select">
                        <select id="DDLDaysType" style="width: 132px; border: 1px solid Grey;" class="DDLDaysType">
                            <option value="DAO">DAO </option> 
                            <option value="DAS">DAS</option>
                            <option value="DBS">DBS</option>
                            <option value="DAPCD">DAPCD</option>
                            <option value="DBPCD">DBPCD</option>
                            <option value="FDT">FDT</option>
                        </select>
                    </label>
                </td>
                <td style="font-size: 11px; font-weight: bold">Merchandiser</td>
                <td>
                    <label class="custom-select">
                        <select id="DDLMerchandiser" style="width: 132px; border: 1px solid Grey;" class="DDLPerson">
                            <option value="0">-Select-</option>
                        </select>
                    </label>
                </td>
            </tr>
            <tr>
                <td colspan="6" align="right">
                    <input type="button" id="BtnaddRow" value="Add" class="ButtonNormal" />
                </td>
            </tr>

        </table>
    </div>

</asp:Content>

