<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_Entry_Import_licence_Import_licence" Codebehind="Fabric_Library.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="../../../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="../../../JS/Fabric_Library_JS/Fabric_library_JS.js" type="text/javascript"></script>
    <link href="../../../../css/IssueChallan/ChallanJobber.css" rel="stylesheet" />
    <link href="../../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="../../../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="../../../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <link href="../../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <style type="text/css">
        th.ui-th-column div {
            white-space: normal !important;
            height: 40px !important;
            padding: 2px;
        }
        .Gselect-editable {
            position: relative;
            background-color: white;
            border: 1px solid #CCC;
            width: 120px;
            height: 18px;
            height: 24px;
        }
            .Gselect-editable select {
                position: absolute;
                top: 0px;
                left: 0px;
                font-size: 13px;
                border: none;
                width: 120px;
                margin: 0;
                height: 24px;
            }
            .Gselect-editable input {
                border-style: none;
                border-color: inherit;
                border-width: medium;
                position: absolute;
                top: 0px;
                left: 0px;
                width: 101px;
                padding: 1px;
                font-size: 12px;
                height: 22px;
            }
            .Gselect-editable select:focus, .select-editable input:focus {
                outline: none;
            }
        #jqgh_GrdFabricDet_SrNo, #jqgh_GrdFabricDet_Count, #jqgh_GrdFabricDet_Full_Width, #jqgh_GrdFabricDet_Cuttable_Width, #jqgh_GrdFabricDet_Bulk_LeadTime, #jqgh_GrdFabricDet_Bulk_Min, #jqgh_GrdFabricDet_Sampling_LeadTime, #jqgh_GrdFabricDet_Sampling_Min, #jqgh_GrdFabricDet_Approx_Price {
            text-align: right;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HLoginName" />
    <input type="hidden" id="HCompanyName" />
    <input type="hidden" id="HsoftUserName" />
    <input type="hidden" id="HCompID" />
    <input type="hidden" id="HMode" value="0" />

    <table style="margin-bottom: 0px" class="tableshadow">
        <tr style="box-shadow: 1px 1px 5px #CCC; border-radius: 2px; border: 1px solid #CCC;">
            <td colspan="2">
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 745px;">
                            <span>
                                <label class="lblTnaGen" style="font-size: 17px; font-family: Calibri; font-weight: bold">Fabric Library</label>
                            </span>
                            <span style="padding-left: 20px; font-weight: bold;">Ref.No. :  
                            <label id="LblRefNo">XXXXXXXXX</label>
                            </span>

                            <span style="padding-left: 20px; font-weight: bold;">Ref. Date :  
                            <input type="text" id="txtRefDate" style="width: 75px; font-family: Calibri; background-color: #e6f7fc; border: 1px solid #d4f5ff;" readonly="readonly" disabled="disabled" />
                            </span>
                        </td>
                        <td>
                            <table>
                                <tr>
                                    <td style="width: 292px; text-align: right" colspan="2">
                                        <input type="button" id="btnView" class="ButtonNormal" value="View" style="height: 32px;" />
                                        <input type="button" id="btnADD" class="ButtonNormal" value="Add" style="height: 32px;" />
                                        <input type="button" id="btnEDIT" class="ButtonNormal" value="Modify" style="height: 32px;" />

                                        <input type="button" id="btnPrint" class="ButtonNormal" value="Print" hidden="hidden" />
                                        <input type="button" id="btnSave" class="ButtonNormal" value="Save" />
                                        <input type="button" id="btnUpdate" style="display: none" class="ButtonNormal" value="Update" />


                                    </td>

                                </tr>
                            </table>

                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td style="vertical-align: top">
                <table style="height: 100%; width: 100%; border-right: 2px solid #b8c6b8">

                    <tr style="height:36px;">
                        <td colspan="4" align="right" >
                            <input type="button" id="BtnaddMore" value="Add Item" class="ButtonNormal" style="width: 120px" />
                        </td>

                    </tr>

                    <tr>
                        <td colspan="4">
                            <table id="GrdFabricDet"></table>
                            <div id="GrdFabricDetpaging"></div>

                        </td>

                    </tr>

                </table>
            </td>
        </tr>
    </table>
    <div id="AddItemDialog" style="display: none">
        <table style="width: 100%">
            <tr>
                <td colspan="6" align="right">
                    <input type="button" id="BtnAppend" value="Add" class="ButtonNormal" style="width: 120px; height: 28px" />
                    <%--  <hr style="display: block; border: none; color: white; height: 1px; background: lightgray;" />--%>
                </td>
            </tr>

            <tr>
                <td colspan="6">
                    <fieldset>
                        <legend id="Legend1">Search Criteria</legend>
                        <table style="width: 100%">
                            <tr>
                                <td class="lblTnaGen">Buyer</td>
                                <td>
                                    <div class="Gselect-editable" style="width: 250px; border-radius: 3px;">
                                        <select id="DDLBuyer" style="height: 24px; width: 250px;">
                                            <option value="0">-Select-</option>
                                        </select>
                                    </div>
                                </td>
                                <td class="lblTnaGen">Style</td>
                                <td>
                                    <div class="Gselect-editable" style="width: 250px; border-radius: 3px;">
                                        <select id="DDLStyle" style="height: 24px; width: 250px;">
                                            <option value="0">-Select-</option>
                                        </select>
                                    </div>
                                </td>


                            </tr>
                        </table>
                    </fieldset>

                </td>
            </tr>
            <tr>
                <td colspan="6">
                    <fieldset style="border: 1px solid gray">
                        <legend id="Legend2">Select or Enter items  </legend>
                        <table style="width: 100%">
                            <tr>
                                <td class="lblTnaGen">Supplier Name</td>
                                <td>
                                    <div class="Gselect-editable" style="width: 118px; border-radius: 3px;">
                                        <select id="DDLSupplierName" name="D2" style="width: 120px; border-radius: 3px;">
                                            <option style="display: none"></option>
                                        </select>
                                        <input type="text" id="TxtSupplierName" class="TextNormal" style="border-color: #CCC; border-radius: 4px" placeholder="-Select-" />
                                    </div>

                                    <%--<input id="_txtBuyer" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" tabindex="0" />--%>



                                </td>

                                <td class="lblTnaGen">Construction</td>
                                <td>
                                    <div class="Gselect-editable" style="width: 118px; border-radius: 3px;">
                                        <select id="DDLConstruction" name="D2" style="width: 120px; border-radius: 3px;">
                                            <option style="display: none"></option>
                                        </select>
                                        <input type="text" id="TxtConstruction" class="TextNormal" style="border-color: #CCC; border-radius: 4px" placeholder="-Select-" />

                                    </div>


                                </td>

                                <td class="lblTnaGen">Content</td>
                                <td>
                                    <div class="Gselect-editable" style="width: 118px; border-radius: 3px;">
                                        <select id="DDLContent" name="D2" style="width: 120px; border-radius: 3px;">
                                            <option style="display: none"></option>
                                        </select>
                                        <input type="text" id="TxtContent" class="TextNormal" style="border-color: #CCC; border-radius: 4px" placeholder="-Select-" />
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td class="lblTnaGen">Full Width</td>
                                <td>
                                    <div class="Gselect-editable" style="width: 118px; border-radius: 3px;">
                                        <select id="DDLFullWidth" name="D2" style="width: 120px; border-radius: 3px;">
                                            <option style="display: none"></option>
                                        </select>
                                        <input type="text" id="TxtFullWidth" class="TextNormal" style="border-color: #CCC; border-radius: 4px" placeholder="-Select-" />
                                    </div>


                                </td>
                                <td class="lblTnaGen">Cuttable Width</td>
                                <td>
                                    <div class="Gselect-editable" style="width: 118px; border-radius: 3px;">
                                        <select id="DDLCuttableWidth" name="D2" style="width: 120px; border-radius: 3px;">
                                            <option style="display: none"></option>
                                        </select>
                                        <input type="text" id="TxtCuttableWidth" class="TextNormal" style="border-color: #CCC; border-radius: 4px" placeholder="-Select-" />
                                    </div>

                                </td>

                                <td class="lblTnaGen">Approx Price</td>
                                <td>
                                    <input type="text" id="TxtApproxPrice" class="textNumeric" style="width: 100px" onkeypress="return restrictInput(this, event,  integerOnly,5);" />
                                </td>

                            </tr>
                            <tr>
                                <td class="lblTnaGen">Contact @Group</td>
                                <td>
                                    <div class="Gselect-editable" style="width: 118px; border-radius: 3px;">
                                        <select id="DDLContactGroup" name="D2" style="width: 120px; border-radius: 3px;">
                                            <option style="display: none"></option>
                                        </select>
                                        <input type="text" id="TxtContactGroup" class="TextNormal" style="border-color: #CCC; border-radius: 4px" placeholder="-Select-" />
                                    </div>



                                </td>
                                <td class="lblTnaGen">Bulk Lead Time</td>
                                <td>
                                    <div class="Gselect-editable" style="width: 118px; border-radius: 3px;">
                                        <select id="DDLBulkLeadTime" name="D2" style="width: 120px; border-radius: 3px;">
                                            <option style="display: none"></option>
                                        </select>
                                        <input type="text" id="TxtBulkLeadTime" class="TextNormal" style="border-color: #CCC; border-radius: 4px" placeholder="-Select-" />
                                    </div>
                                </td>

                                <td class="lblTnaGen">Bulk Min</td>
                                <td>
                                    <div class="Gselect-editable" style="width: 118px; border-radius: 3px;">
                                        <select id="DDLBulkMin" name="D2" style="width: 120px; border-radius: 3px;">
                                            <option style="display: none"></option>
                                        </select>
                                        <input type="text" id="TxtBulkMin" class="TextNormal" style="border-color: #CCC; border-radius: 4px" placeholder="-Select-" />
                                    </div>

                                </td>

                            </tr>
                            <tr>
                                <td class="lblTnaGen">Sampling Lead Time</td>
                                <td>
                                    <div class="Gselect-editable" style="width: 118px; border-radius: 3px;">
                                        <select id="DDLSamplingLeadTime" name="D2" style="width: 120px; border-radius: 3px;">
                                            <option style="display: none"></option>
                                        </select>
                                        <input type="text" id="TxtSamplingLeadTime" class="TextNormal" style="border-color: #CCC; border-radius: 4px" placeholder="-Select-" />
                                    </div>
                                </td>
                                <td class="lblTnaGen">Sampling Min.</td>
                                <td>
                                    <div class="Gselect-editable" style="width: 118px; border-radius: 3px;">
                                        <select id="DDLSamplingMin" name="D2" style="width: 120px; border-radius: 3px;">
                                            <option style="display: none"></option>
                                        </select>
                                        <input type="text" id="TxtSamplingMin" class="TextNormal" style="border-color: #CCC; border-radius: 4px" placeholder="-Select-" />
                                    </div>

                                </td>

                                <td class="lblTnaGen">Unit</td>
                                <td>
                                    <div class="Gselect-editable" style="width: 118px; border-radius: 3px;">
                                        <select id="DDLUnit" name="D2" style="width: 120px; border-radius: 3px;">
                                            <option style="display: none"></option>
                                        </select>
                                        <input type="text" id="TxtUnit" class="TextNormal" style="border-color: #CCC; border-radius: 4px" placeholder="-Select-" />
                                    </div>
                                </td>

                            </tr>
                            <tr>
                                <td class="lblTnaGen">CallOut</td>
                                <td colspan="5">
                                    <input type="text" id="TxtCallOut" class="TextNormal" style="border-color: #CCC; border-radius: 4px; width: 530px; text-transform: uppercase" /></td>
                            </tr>
                        </table>
                    </fieldset>
                </td>
            </tr>

        </table>
    </div>
    <div id="DialogOpen" style="display: none">
        <table style="width: 100%">
            <tr>
                <td>
                    <input id="txtSearchRefNo" type="text" value="" placeholder="Enter  Ref#  for Search" class="TextNormal" style="width: 150px; height: 26px; border-radius: 4px;" />
                    <input type="button" id="BtnShowChallan" class="ButtonNormal " value="Show" style="width: 140px;" />
                    <hr style="display: block; border: none; color: white; height: 1px; background: lightgray;" />
                </td>
                <td align="right"></td>
            </tr>
            <%--<tr>
                <td colspan="2">
                    <hr style="display: block; border: none; color: white; height: 1px; background: lightgray;" />
                </td>
            </tr>--%>

            <tr>
                <td colspan="2">
                    <table id="GrdOpenGrid"></table>
                    <div id="GrdOpenGridpaging"></div>
                </td>
            </tr>
        </table>
    </div>
    <div id="ConfirmDialog">
        <label id="LblConfirm"></label>
    </div>
</asp:Content>

