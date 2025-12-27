<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_Entry_Approval_Grn_Approval" Codebehind="Grn_Approval.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="../../../JS/Approval_Js/Approval-2.5.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <style type="text/css">
        /*.ui-jqgrid .ui-jqgrid-htable th div {
            overflow: hidden;
            position: relative;
            height: 39px !important;
        }*/

        /*th.ui-th-column div {
            white-space: normal !important;
            height: auto !important;
            padding: 2px;
            text-align: right !important;
        }*/

        #jqgh_GrdApproveRecord_grn_no, #jqgh_GrdApproveRecord_PO_NO, #jqgh_GrdApproveRecord_Vendor, #jqgh_GrdApproveRecord_buyer, #jqgh_GrdApproveRecord_StyleNo, #jqgh_GrdApproveRecord_Item, #jqgh_GrdApproveRecord_Process, #jqgh_GrdApproveRecord_UOM,
        #jqgh_GrdApproveRecord_Challanno, #jqgh_GrdApproveRecord_Buyer, #jqgh_GrdApproveRecord_STYLENO, #jqgh_GrdApproveRecord_FABRIC, #jqgh_GrdApproveRecord_Print, #jqgh_GrdApproveRecord_Colour, #jqgh_GrdApproveRecord_QUALITY, #jqgh_GrdApproveRecord_Remark, #jqgh_GrdApproveRecord_BUYER, #jqgh_GrdApproveRecord_ItemName, #jqgh_GrdApproveRecord_Req_no, #jqgh_GrdApproveRecord_StyleNO, #jqgh_GrdApproveRecord_Key_Number {
            text-align: left !important;
        }

        .txtNumeric {
            width: 90%;
            text-align: right;
            border: 1px solid gray;
        }

            .txtNumeric:focus {
                text-align: right;
                resize: none;
                text-transform: uppercase;
                border: 1px solid gray;
                border-radius: 5px;
                height: 25px;
                width: 60px;
                position: absolute;
                z-index: 110;
                margin-left: calc(7% - 150px);
                -webkit-animation: fadeIn 1s;
                animation: fadeIn 1s;
            }

        @-webkit-keyframes fadeIn {
            from {
                opacity: 0;
            }

            to {
                opacity: 1;
            }
        }

        @keyframes fadeIn {
            from {
                opacity: 0;
            }

            to {
                opacity: 1;
            }
        }

        /*.ui-jqgrid tr.jqgrow td {
            padding: 0 1px 0 0px !important;
        }*/

        .ui-jqgrid tr.jqgrow td {
            font-weight: normal;
            white-space: normal !important;
        }

        .txtNormal {
            width: 100%;
            text-align: left;
            resize: none;
            text-transform: uppercase;
            border: 1px solid gray;
            box-sizing: border-box;
        }

            .txtNormal:focus {
                text-align: left;
                resize: none;
                text-transform: uppercase;
                border: 1px solid gray;
                border-radius: 5px;
                height: 10em;
                width: 30em;
                position: absolute;
                z-index: 110;
                margin-left: calc(5% - 450px);
                -webkit-animation: fadeIn 1s;
                animation: fadeIn 1s;
            }

        .ExtraReason {
            width: 90%;
        }

        .Btn {
            background-color: #008CBA;
            border: medium none;
            color: #FFF;
            padding: 4px 4px;
            text-align: center;
            text-decoration: none;
            display: inline-block;
            font-size: 14px;
            font-family: Calibri;
            cursor: pointer;
            border-radius: 5px;
        }

        .tdHead1 {
            font-weight: bold;
            font-family: Calibri;
            width: 150px;
        }

        .select-editable {
            position: relative;
            background-color: white;
            border: 1px solid #D1C7AC;
            height: 21px;
        }

            .select-editable select {
                position: absolute;
                top: 0px;
                left: 0px;
                font-size: 12px;
                border: none;
                font-family: Calibri;
                margin: 0;
                height: 21px;
            }

            .select-editable input {
                position: absolute;
                top: 0px;
                left: 0px;
                width: 131px;
                padding: 1px;
                font-size: 12px;
                border: none;
                height: 19px;
            }

                .select-editable select:focus, .select-editable input:focus {
                    outline: none;
                }


        label.myLabel input[type="file"] {
            position: fixed;
            top: -1000px;
        }

        /***** Example custom styling *****/
        .myLabel {
            border: 2px solid #AAA;
            border-radius: 4px;
            padding: 2px 5px;
            margin: 2px;
            background: #DDD;
            display: inline-block;
        }

            .myLabel:hover {
                background: #CCC;
            }

            .myLabel:active {
                background: #CCF;
            }

            .myLabel :invalid + span {
                color: #555;
            }

            .myLabel :valid + span {
                color: #555;
            }

        .ui-jqgrid .ui-jqgrid-htable th div {
            overflow: hidden;
            position: relative;
            height: 34px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HUserName" />
    <input type="hidden" id="HMattype" />
    <input type="hidden" id="HCompName" />
    <input type="hidden" id="HCUserName" />

    <input type="hidden" id="HKeyNo" />
    <table style="min-height: 300px">
        <tr>
            <td style="text-align: left; font-weight: bold; font-size: 15px;">
                <label id="lblHeader">Approve(REQ /PO / GRN / ISSUE)</label>
            </td>
            <td></td>
            <td></td>
            <td></td>
            <td></td>
        </tr>
        <tr>
            <td class="align" ><span style="display:none" >Approval Type :</span>

                <select class="DropSelection" id="DDLSelectItem" style="display:none">
                    <option value="-1">-Select-</option>
                    <option value="0">Accessory Requsition Approval</option>
                    <option value="1">Accessory Purchase Order Approval</option>
                    <option value="2">Fabric Purchase Order Approval</option>
                    <option value="3">Accessory GRN Approval</option>
                    <option value="4">Fabric GRN Approval</option>
                    <option value="5">BOM Rate Updation </option>
                    <option value="6">Fabric Requsition Approval </option>
                    <option value="7">Accessory Requsition Approval Extra</option>
                    <option value="10">Accessory Req. Approval Budgeting</option>
                    <option value="8">Accessory Issue Approval Extra</option>
                    <option value="9">Fabric Issue Approval Extra</option>
                    <option value="11">Accessory PO Approval</option>
                    <option value="12">Fabric PO Approval</option>
                    <option value="13">Accessory Liability Approval</option>
                    <option value="14">Fabric Liability Approval</option>
                </select>

            </td>
            <td></td>
            <td></td>
            <td></td>
            <td align="right">
                <input type="button" value="Approve" id="btnApprove1" class="Btn btnApprove" />
                <input type="button" value="Refresh" id="btnQuitRefresh1" class="Btn Refresh" />
            </td>
        </tr>
        <tr>
            <td colspan="5">
                <table id="GrdApproveRecord"></table>
                <div id="GrdApproveRecordPagging"></div>

            </td>
        </tr>
        <tr>
            <td></td>
            <td></td>
            <td></td>
            <td></td>
            <td align="right">
                <input type="button" value="Approve" id="btnApprove" class="Btn btnApprove" />
                <input type="button" value="Refresh" id="btnQuitRefresh" class="Btn Refresh" />

            </td>

        </tr>
    </table>

    <div id="dv_PO_popup" style="display: none">
        <table id="GrdPOLock"></table>
        <div id="GrdPOLockpaging"></div>
    </div>

    <div id="DialogDebitDetail" style="display: none">
        <table>
            <tr>
                <td class="tdHead1">Qty Return</td>
                <td>
                    <select id="DDLQtyReturn" style="width: 150px">
                        <option value="0" selected="selected">No</option>
                        <option value="1">Yes</option>
                    </select></td>
            </tr>

            <tr>
                <td class="tdHead1">Debit Challan#</td>
                <td>
                    <div class="select-editable" style="width: 148px;">
                        <select id="DDlChallano" style="width: 150px" disabled="disabled">
                        </select>
                        <input type="text" id="TxtChallano" disabled="disabled" value="-Select-"
                            onfocus="if(this.value.trim()=='-Select-') this.value='';"
                            onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" />
                    </div>

                </td>
            </tr>

            <tr>
                <td class="tdHead1">Debit Challan Dt.</td>
                <td>
                    <input type="text" id="txtChallandate" style="width: 145px" disabled="disabled" readonly="readonly" />

                </td>
            </tr>

            <tr>
                <td class="tdHead1">Debit Note#</td>
                <td>
                    <input type="text" id="txtDebitnoteno" style="width: 145px" />

                </td>
            </tr>

            <tr>
                <td class="tdHead1">Debit Note Dt.</td>
                <td>
                    <input type="text" id="txtDebitnotedate" style="width: 145px" readonly="readonly" />

                </td>
            </tr>

            <tr>
                <td></td>
                <td align="right">
                    <input type="button" id="BtnOk" value="Ok" class="Btn" style="width: 60px" />
                    <input type="button" id="BtnCancel" value="Cancel" class="Btn" style="width: 60px" />

                </td>
            </tr>

        </table>
    </div>

    <div id="DialogSearchDebitNote" style="display: none" align="center">
        <table id="GrdSearchDebitNote"></table>
    </div>

    <div id="ConfirmDialog">
        <label id="LblConfirm"></label>
    </div>
</asp:Content>

