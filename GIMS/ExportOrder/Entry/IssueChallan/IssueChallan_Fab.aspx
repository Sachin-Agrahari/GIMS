<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Entry_IssueChallan_IssueChallan_Fab" Codebehind="IssueChallan_Fab.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link href="../../../css/IssueChallan/IssueChallan_1.0.css" rel="stylesheet" type="text/css" />
    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="../../../JS/IssueChallan/IssueChallanFab_4.5.js" type="text/javascript"></script>
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <style>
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
                color: black;
                line-height: normal;
                font-family: inherit;
                font-size: inherit;
                line-height: inherit;
                font-weight: bold;
                font-size: 13px;
                width: 131px;
                text-align: left;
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

        th.ui-th-column div {
            white-space: normal !important;
            height: auto !important;
            padding: 2px;
        }
    </style>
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
    <input type="hidden" id="HAllChallano" />
    <input type="hidden" id="upDate" />
    <input type="hidden" id="HUserRights" />
    <input type="hidden" id="HUserEdit" />
    <input type="hidden" id="ScanChallno" />
    <input type="hidden" id="MScanChallno" />

    <input type="hidden" id="HallAddedUnqData" />
    <input type="hidden" id="HYarnType" />

    <div>
        <table style="width: 1061px">
            <tr>
                <td style="text-align: left; font-family: Calibri;" colspan="3">
                    <table>
                        <tr>
                            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 18px; width: 350px">
                                <label id="LblMainHeading">Issue Challan Fabric</label>

                            </td>

                                  <td class="HeadTD" style="vertical-align: top;width:150px;">Challan No/Date: </td>
                            <td style="text-align: left; vertical-align: top;width: 300px;">
                                <label id="LblChallanNo" style="font-family: Calibri; color: red; font-size: 14px"></label>
                                /<input type="text" id="TxtChallanDate" disabled="disabled" class="textNormal" style="text-align: left; width: 68px" readonly="readonly" />
                            </td>

                            <td style="text-align: left; width: 0px;" class="HeadTD"></td>
                            <td style="text-align: left; width: 0px;"></td>
                            <td style="text-align: left; width: 220px" class="HeadTD"></td>
                            <td style="width: 250px; text-align: left; padding-left: 2px; font-family: Calibri;"></td>
                            <td style="width: 50px">
                                <input type="button" id="btnPrint" style="display: none; width: 60px" class="Button" value="Print" />
                            </td>

                            <td style="width: 50px">
                                <input type="button" id="btn_Edit" class="Button" value="Edit" style="width: 60px" />
                            </td>
                            <td>
                                <input type="button" id="BtnNew" class="Button" value="New" style="width: 60px" />
                            </td>
                            <td>
                                <input type="button" id="btn_Save" class="Button" value="Save" style="width: 60px" />
                                <input type="button" id="btn_Update" class="Button" value="Update" style="display: none; width: 60px" />
                            </td>

                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    <hr />
                </td>
            </tr>
            <tr>
                <td style="text-align: right; font-family: Calibri; padding-right: 0px">
                    <table id="TblDet" style="padding-left: 0px; width: 100%">
                        <tr>
                      

                            <td class="HeadTD" style="vertical-align: top;">Type</td>
                            <td style="float: left; vertical-align: top;">
                                <select id="DDLStatus" class="MDropDown"  name="D4" style="width:100px;">
                                    <option value="0" selected="selected">Fresh</option>
                                    <option value="5">Debit Note</option>                              
                                </select></td>
                            <td class="HeadTD" style="width: 125px;">                               
                                <label>Party <input type="checkbox" id="chkAssorted" value="1" /> Assorted</label>
                            </td>

                            <td style="float: left; vertical-align: top;width: 292px;">
                                <select id="DDLVendor" class="MDropDown" name="D1" style="width: 290px">
                                    <option value="0">-Select-</option>
                                </select></td>

                            <td class="HeadTD" style="vertical-align: top;">
                                <div class="select" id="DvMisc">
                                    <span class="arr"></span>
                                    <select id="DDLGSTChallanHead" title="Select GST HEAD">
                                    </select>
                                </div>
                            </td>
                            <td style="width: 80px; vertical-align: top;">
                                <input id="txtGSTChallanValue" style="width: 80px;" type="text" onkeypress="return restrictInput(this, event, integerOnly);" />
                            </td>

                                 <td class="HeadTD" style="vertical-align: top;">TCS</td>
                            <td class="HeadTD" style="vertical-align: top;">
                                <input id="TxtTCSPer" type="text" style="width: 30px; text-align: right;" onkeypress="return restrictInput(this, event, integerOnly);" value="0" />
                                <input id="TxtTotalTCS" type="text" style="width: 80px;text-align:right" disabled="disabled" value="0"/>
                            </td>

                            <td style="vertical-align: top;">
                                <input type="button" id="BtnAdd" value="Add" class="Button" style="width: 60px;" />
                            </td>
                        </tr>

                    </table>

                </td>
            </tr>
            <tr>
                <td style="width: 100%" align="center">
                    <table id="GrdIssueChallan"></table>
                    <div id="GrdIssueChallanpaging"></div>
                </td>
            </tr>
        </table>

        <div id="DVAddGRNItemPopUp" class="modalbg" style="display: none;">

            <table>
                <tr>
                    <td colspan="8">
                        <input type="button" value="Add" id="btnEdit" style="float: right" class="btnview" />
                        <input type="password" id="TxtScanedChallan" style="width: 140px; float: right; font-family: Calibri; margin-right: 65px; font-size: 14px;" class="textNormal" />
                        <span style="font-size: 14px; font-family: Calibri; float: right; font-weight: bold; padding-right: 9px;">Bar Code : </span>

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
                                    <input id="TypeDead" type="checkbox" value="2" class='cType' onchange="ChangeTypeItem();" />
                                    Dead<br />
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
                    <td class="PopupHeadTD">From Date</td>
                    <td>
                        <input type="text" id="txtFDate" class="Edittxt" />
                    </td>
                    <td class="PopupHeadTD">To Date</td>
                    <td>
                        <input type="text" id="txtTDate" class="Edittxt" />
                    </td>
                    <td class="PopupHeadTD">Challan No:</td>

                    <td>
                        <div class="select-editable" style="width: 118px; border-radius: 3px;">
                            <select id="DDLMGRN_noEdit" name="DDLGRN" style="width: 120px; border-radius: 3px;">
                            </select>
                            <input id="txtGRNNoEdit" type="text" value="-Select-" onkeyup="ChallaNoFilter(this)" />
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

    <div id="DvDialogGST" style="display: none">
        <table>
            <tr>
                <td style="font-family: Calibri; font-size: 11px; font-weight: bold">GST %</td>

                <td>
                    <select id="DDLGSTPer" class="DropDown">
                        <option value="0">-Select-</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 11px; font-weight: bold">Total Value</td>

                <td>
                    <input type="text" id="TxtTotalValue" class="textNumeric" disabled="disabled" />
                </td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 11px; font-weight: bold">HSN Code</td>

                <td>
                    <input type="text" id="TxtHSNCode" class="textNormal" />
                </td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 11px; font-weight: bold">SAC Code</td>

                <td>
                    <input type="text" id="TxtSACCode" class="textNormal" />
                </td>
            </tr>
            <tr>
                <td colspan="2" align="right">
                    <input type="button" id="BtnAddGSTDetail" class="btnNew" value="Add GST" />
                </td>
            </tr>

        </table>

        <div id="DvConfirm" style="display: none">
            <label id="LblConfirm">Are you sure to Save ?</label>
        </div>
    </div>

</asp:Content>

