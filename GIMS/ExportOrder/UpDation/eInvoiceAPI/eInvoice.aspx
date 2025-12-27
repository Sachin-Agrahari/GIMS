<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_Update_eInvoice" CodeFile="eInvoice.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <link href="../../../css/SampleBuyerOrder/SampleBuyerOrder.css" rel="stylesheet" />
    <script src="../../../JS/eInvoice/eInvoice-2.6.js" type="text/javascript"></script>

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
                color: black;
                line-height: normal;
                font-family: inherit;
                font-size: inherit;
                line-height: inherit;
                font-weight: bold;
                font-size: 13px;
                width: 145px;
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
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HLoginName" />
    <input type="hidden" id="HMatType" />

    <input type="hidden" id="HCanceleInvoice" />

    <table cellspacing="0" cellpadding="0">
        <tr>
            <td>
                <table>
                    <tr>
                        <td colspan="7" align="left">
                            <label id="lblMainHeading" style="font-weight: bold; font-family: Calibri; font-size: 20px;">E-Invoice</label>
                        </td>
                    </tr>
                    <tr>

                        <td style="width: 100px;">
                            <select class="dropdown-Sketch" id="DDLChallanType">
                                <option value="0" selected="selected">Pending e-Invoice</option>
                                <option value="7">Pending E-wayBill Only</option>                             
                                <option value="2">Generated e-Invoice</option>
                                <option value="3">Cancelled e-Invoice</option>
                                <option value="4">Generate Eway Bill By IRN </option>
                                <option value="6">Generate Eway Bill (Part A Only) </option>
                                <option value="5">Generated Eway Bill</option>
                               <%-- <option value="8">IRN Confirmation</option>--%>
                            </select>
                        </td>

                        <td style="width: 100px;">
                            <select class="dropdown-Sketch" id="DDLCompany">
                            </select>
                        </td>

                        <td class="MainHeading" style="width: 150px">
                            <label id="lblHead" style="display: none">Tax Invoice</label>
                            <select class="dropdown-Sketch" id="DDLHead">
                            </select>
                        </td>

                        <td style="width: 80px" align="right" class="Heading DateClass">
                            <input type="text" class="Datetext DateClass" id="TxtFromDate" style="width: 75px;" placeholder="From Date" /></td>
                        <td style="width: 80px" align="left" class="Heading DateClass">
                            <input type="text" class="Datetext DateClass" id="TxtTodate" style="width: 75px;" placeholder="To Date" />
                            <input type="text" id="TxtUniversalSearch" class="Normaltext" style="display: none;" placeholder="Enter Challan No" />
                        </td>

                        <td style="width: 100px;">
                            <input id="txtSearchChallan" type="text" placeholder="Search Invoice" style="width: 200px;" />
                        </td>

                        <td align="right">
                            <input type="button" id="BtnUpdate" value="Update Status" class="Button" style="width: 100px" title="Require eInvoice Yes/No" />
                            <input type="button" id="BtnView" value="View" class="Button" style="width: 70px" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="7" align="center">
                            <div id="DivMainGrd">
                                <table id="GrdOrderDetail"></table>
                                <div id="GrdOrderDetailpaging"></div>
                            </div>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>

    <div id="dvCancel" title="Confirmation Required" style="display: none;font-size: 14px;
  font-weight: bold;">
        Please update status of e-invoices approaching for cancellation?
    </div>

    <div id="dialog" title="Confirmation Required" style="display: none;">
        Are you sure remove selected challan from below list ?
    </div>

    <div id="DvConfirmEwaybill" style="overflow: hidden; display: none">
        <h5 id="lblH">Are you sure to cancelled E-Invoice ?</h5>
    </div>

</asp:Content>

