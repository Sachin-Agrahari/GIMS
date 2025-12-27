<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Entry_IssueChallan_Default" Codebehind="IssueChallan.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link href="../../../css/IssueChallan/IssueChallan_1.0.css" rel="stylesheet" type="text/css" />
    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="../../../JS/IssueChallan/IssueChallanFab_1.0.js" type="text/javascript"></script>
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    &nbsp;&nbsp;&nbsp;
    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HMatType" />
    <input type="hidden" id="HChallanCompcode" />
    <input type="hidden" id="HLoginName" />
    <input type="hidden" id="HCompname" />
    <input type="hidden" id="HIPAddress" />
    <input type="hidden" id="HComPID" />
    <input type="hidden" id="HIssueType" />
    <input type="hidden" id="HSelAllTypeIds" />
    <input type="hidden" id="HSelAllGRNs" />
    <input type="hidden" id="HSelAllStyles" />
    <input type="hidden" id="grnID" />
    <input type="hidden" id="GRNID" />
    <input type="hidden" id="EditID" value="1" />

    <div>
        <table style="width: 1061px">

            <tr>
                <td style="text-align: left; font-family: Calibri;" colspan="3">
                    <table>
                        <tr>
                            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 18px; width: 350px">Issue Challan</td>
                            <td style="text-align: left; width: 0px;" class="HeadTD"></td>
                            <td style="text-align: left; width: 0px;"></td>
                            <td style="text-align: left; width: 220px" class="HeadTD"></td>
                            <td style="width: 250px; text-align: left; padding-left: 2px; font-family: Calibri;">Bar Code :                                 
                                    <input type="password" id="TxtScanedChallan" style="width: 150px; font-family: Calibri; font-size: 14px;" class="textNormal" autocomplete="off" />
                            </td>
                            <td style="width: 50px">
                                <input type="button" id="btnPrint" style="display: none" class="Button" value="Print" />
                            </td>

                            <td style="width: 50px">
                                <input type="button" id="btn_Edit" class="Button" value="Edit" />
                            </td>
                            <td>
                                <input type="button" id="BtnNew" class="Button" value="New" />
                            </td>
                            <td>
                                <input type="button" id="btn_Save" class="Button" value="Save" />
                                 <input type="button" id="btn_Update" class="Button" value="Update" style="display:none" />
                            </td>
                           
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="3">
                    <hr />
                </td>
            </tr>
            <tr>
                <td style="text-align: right; font-family: Calibri; padding-right: 0px">

                    <table id="TblDet" style="padding-left: 0px; width: 100%">
                        <tr>
                            <td class="HeadTD">Challan No: </td>
                            <td style="text-align: left">
                                <label id="LblChallanNo" style="font-family: Calibri; color: red; font-size: 14px"></label>
                            </td>
                            <td class="HeadTD">Challan Date: </td>
                            <td align="left">
                                <input type="text" id="TxtChallanDate" disabled="disabled" class="textNormal" style="text-align: left;" readonly="readonly" />
                            </td>

                            <td class="HeadTD">Type</td>
                            <td style="float: left">
                                <select id="DDLStatus" class="MDropDown" disabled="disabled" name="D4">
                                    <option value="0" selected="selected">Fresh</option>
                                    <option value="1">Reprocessing</option>
                                    <option value="2">Returned</option>
                                    <option value="3">Reject</option>
                                    <option value="4">Inter Transfer</option>
                                </select></td>
                            <td class="HeadTD" style="width: 80px">Party </td>
                            <td style="float: left">
                                <select id="DDLVendor" class="MDropDown" name="D1" style="width: 168px">
                                    <option value="0">-Select-</option>
                                </select></td>
                            <td>
                                <input type="button" id="BtnAdd" value="Add" class="Button" style="width: 102px;" />
                            </td>
                        </tr>

                    </table>

                </td>
            </tr>
            <tr>
                <td style="width: 100%" align="center" colspan="8">
                    <table id="GrdIssueChallan"></table>
                    <div id="GrdIssueChallanpaging"></div>
                </td>
            </tr>
        </table>

        <div id="DVAddGRNItemPopUp" class="modalbg" style="display: none;">

            <table>
                <tr>
                    <td colspan="8">
                        <input type="button" value="Edit" id="btnEdit" style="float: right" class="btnview" />
                    </td>
                </tr>
                <tr>
                    <td class="PopupHeadTD">Type</td>
                    <td>
                        <div id="DVTypeHideShow">
                            <div class="select-editable" style="width: 118px; border-radius: 3px;">
                                <select id="DDLMType" name="D2" style="width: 120px; border-radius: 3px;">
                                    <option style="display: none"></option>
                                </select>
                                <input id="txtType" type="text" readonly="readonly" value="-Select-" />
                            </div>
                            <div id="DDL_Type" class="Typemultiselect" style="width: 119px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                                <div id="DDLType" style="width: 120px; height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px">
                                    <input id="TypeSelAll" onchange="CheckedTypeAll();" type="checkbox" />
                                    Select All<br />

                                    <input id="TypeAssorted" type="checkbox" value="1" checked="checked" class='cType' onchange="ChangeTypeItem();" />
                                    Assorted<br />

                                    <input id="TypeSample" type="checkbox" value="5" class='cType' onchange="ChangeTypeItem();" />
                                    Sample<br />

                                    <input id="TypeLiability" type="checkbox" value="3" class='cType' onchange="ChangeTypeItem();" />
                                    Liability<br />
                                </div>
                            </div>
                        </div>

                    </td>

                    <td class="PopupHeadTD">Fabric</td>
                    <td>
                        <select id="DDLFabric" class="MDropDown">
                            <option value="0">-Select-</option>
                        </select></td>
                    <td class="PopupHeadTD">Print</td>
                    <td>
                        <select id="DDLPrint" class="MDropDown">
                            <option value="0">-Select-</option>
                        </select></td>

                    <td class="PopupHeadTD">Colour</td>
                    <td>
                        <select id="DDLColour" class="MDropDown">
                            <option value="0">-Select-</option>
                        </select></td>


                </tr>

                <tr>
                    <td class="PopupHeadTD">Quality</td>
                    <td>
                        <select id="DDLQuality" class="MDropDown">
                            <option value="0">-Select-</option>
                        </select></td>
                    <td class="PopupHeadTD">Process</td>
                    <td>
                        <select id="DDLProcess" class="MDropDown">
                            <option value="0">-Select-</option>
                        </select></td>
                    <td class="PopupHeadTD">
                        <label class="PopupGRn" id="PopupGrn">GRN No</label></td>
                    <td>
                        <div id="DVGRNHideShow">
                            <div class="select-editable" style="width: 118px; border-radius: 3px;">
                                <select id="DDLMGRN_no" name="DDLGRN" style="width: 120px; border-radius: 3px;">
                                    <option style="display: none"></option>
                                </select>
                                <input id="txtGRNNo" type="text" readonly="readonly" value="-Select-" />
                            </div>
                            <div id="DDLGRN_no" class="Typemultiselect" style="width: 119px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                                <div id="DDLGRNno" style="width: 120px; height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px">
                                </div>
                            </div>
                        </div>

                    </td>
                    <td class="PopupHeadTD">Style</td>
                    <td>


                        <div id="DVStyleHideShow">
                            <div class="select-editable" style="width: 118px; border-radius: 3px;">
                                <select id="DDLMStyle" name="DDLGRN" style="width: 120px; border-radius: 3px;">
                                    <option style="display: none"></option>
                                </select>
                                <input id="txtStyle" type="text" readonly="readonly" value="-Select-" />
                            </div>
                            <div id="DDL_Style" class="Typemultiselect" style="width: 119px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                                <div id="DDLStyle" style="width: 120px; height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px">
                                </div>
                            </div>
                        </div>
                    </td>


                    <td></td>
                    <td></td>
                </tr>

                <tr>
                    <td style="width: 100%" align="center" colspan="8">
                        <table id="GrdBalItem"></table>
                        <div id="GrdBalItempaging"></div>

                    </td>

                </tr>
            </table>
        </div>

        <div id="DVAddGRNItemPopUpEdit" class="modalbg" style="display: none;">
            <input type="hidden" id="HCheckBeackAddEdit" value="1" />
            <table>
                <tr>
                    <td class="PopupHeadTD">GRN No</td>

                    <td>
                        <div class="select-editable" style="width: 118px; border-radius: 3px;">
                            <select id="DDLMGRN_noEdit" name="DDLGRN" style="width: 120px; border-radius: 3px;">
                            </select>
                            <input id="txtGRNNoEdit" type="text" readonly="readonly" value="-Select-" />
                        </div>
                    </td>
                    <td>
                        <input type="button" value="Edit" id="btnEditt" style="float: right" class="btnview" /></td>
                </tr>

                <tr>
                    <td style="width: 100%" align="center" colspan="8">
                        <table id="GrdBalItemEdit"></table>
                        <div id="GrdBalItempagingEdit"></div>

                    </td>

                </tr>
            </table>
        </div>

        <div id="DialogRackBin" style="display: none; height: 100%; width: 100%;">

            <center>

                <table id="TblRackBin" width="100%">
                    <tr></tr>
                </table>
            </center>
        </div>



    </div>

</asp:Content>

