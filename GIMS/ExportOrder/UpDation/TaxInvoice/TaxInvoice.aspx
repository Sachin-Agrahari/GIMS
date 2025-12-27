<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_Updation_Taxinvoice" CodeBehind="TaxInvoice.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <link href="/css/SampleBuyerOrder/SampleBuyerOrder.css" rel="stylesheet" />
    <script src="/JS/TaxInvoice/TaxInvoice-6.4.js" type="text/javascript"></script>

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
    <input type="hidden" id="HViewRights" />

    <table cellspacing="0" cellpadding="0">
        <tr>
            <td>
                <table>
                    <tr>

                        <td id="tdHeader" class="MainHeading" width="200px">
                            <label id="lblHead">Tax Invoice</label>
                            <select class="dropdown-Sketch" id="DDLHead">
                            </select>
                        </td>

                        <td class="Heading" style="width: 100px;">
                            <select class="dropdown-Sketch" id="DDLCompany">
                            </select>
                        </td>
                        <td class="Heading" style="width: 240px;">
                            <select class="dropdown-Sketch" id="DDLChallanType">
                                <%-- <option value="1" selected="selected">Pending Tax Invoice</option>
                                <option value="2">Generated Tax Invoice</option>
                                <option value="3">Cancelled Tax Invoice</option>
                                <option value="4">Post GRN</option>
                                <option value="5" style="display:none;">Post GRN and Voucher</option>
                                <option value="6">Posted in A/C</option>
                                <option value="7">To Be Post in A/C</option>                                
                                <option value="8">Posted in Sales</option>
                                <option value="9">To Be Post in Sales</option>      --%>
                            </select>
                            <input id="chkJW" type="checkbox" />
                            Job Work
                        </td>

                        <td style="width: 150px" align="right" class="Heading DateClass">From Date:
                            <input type="text" class="Datetext DateClass" id="TxtFromDate" style="width: 75px;" placeholder="From Date" /></td>
                        <td style="width: 136px" align="left" class="Heading DateClass">To Date:  
                            <input type="text" class="Datetext DateClass" id="TxtTodate" style="width: 75px;" placeholder="To Date" />
                            <input type="text" id="TxtUniversalSearch" class="Normaltext" style="display: none;" placeholder="Enter Challan No" />
                        </td>

                        <td align="right">
                            <input type="button" id="BtnPrint" value="Print" class="Button" style="width: 70px" />
                            <input type="button" id="BtnExport" value="Export" class="Button" style="width: 70px; display: none;" />
                            <input type="button" id="BtnView" value="View" class="Button" style="width: 70px" />
                            <input type="button" id="BtnUpdate" value="Save" class="Button" style="width: 70px" />
                            <input type="button" id="BtnGenerateGRN" value="Create GRN" class="Button" style="width: 100px" />
                            <input type="button" id="BtnPostVoucher" value="Post" class="Button" style="width: 70px" />
                            <input type="button" id="BtnEwayBill" value="Save" class="Button" style="width: 100px; display: none;" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="6" align="center">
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

    <div id="DV_TaxInvoice" style="display: none">
        <%--style="display: none"--%>
        <table style="width: 100%">
            <tr style="display: none;">
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Challan No</td>
                <td>:</td>
                <td style="font-family: Calibri; font-size: 12px">
                    <label id="LblChallanNo"></label>
                </td>

                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Challan date</td>
                <td>: </td>
                <td style="font-family: Calibri; font-size: 12px">
                    <label id="LblChallanDt"></label>
                </td>


            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Party</td>
                <td>: </td>
                <td style="font-family: Calibri; font-size: 12px">
                    <label id="LblParty"></label>
                </td>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Invoice Type</td>
                <td>: </td>
                <td style="font-family: Calibri; font-size: 12px">
                    <div class="Gselect-editable" style="width: 142px; border-radius: 3px;">
                        <select id="ddlInvoiceType" style="width: 143px; border-radius: 3px;">
                            <option value="0">For Sale </option>
                            <option value="1">For Sale of License  </option>
                            <option value="2">For Rent </option>
                            <option value="3">AGREEING TO TOLERANCE ACT  </option>
                            <option value="4">For Fixed Asset  </option>

                        </select>
                    </div>
                </td>

                <td></td>

            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Tax Invoice No.</td>
                <td>:</td>
                <td style="font-family: Calibri; font-size: 12px">
                    <input id="txtTaxInvoice" type="text" disabled="disabled" />
                </td>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Tax Invoice Dt.</td>
                <td>:</td>
                <td style="font-family: Calibri; font-size: 12px">
                    <input id="txtTaxInvoiceDt" type="text" readonly="readonly" />
                </td>

            </tr>

            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Bill To</td>
                <td>:</td>
                <td>
                    <input type="hidden" id="HAllSelBillToId" />
                    <div class="Gselect-editable" style="width: 142px; border-radius: 3px;">
                        <select id="_ddlBillTo" name="D2" style="width: 143px; border-radius: 3px;">
                            <option style="display: none"></option>
                        </select>
                        <input id="_txtBillTo" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" style="width: 122px" />
                    </div>


                </td>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Ship. To</td>
                <td>:</td>
                <td>
                    <input type="hidden" id="HAllSelShipToId" />
                    <div class="Gselect-editable" style="width: 142px; border-radius: 3px;">
                        <select id="_ddlShipTo" name="D2" style="width: 143px; border-radius: 3px;">
                            <option style="display: none"></option>
                        </select>
                        <input id="_txtShipTo" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" style="width: 122px" />
                    </div>

                    <%--  <select id="ddlShipTo" style="width: 143px;">
                    </select>--%>
                </td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold"> </td>
                <td></td>
                <td><label id="lblBillToAddress"></label></td>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold"> </td>
                <td></td>
                <td><label id="lblShipToAddress"></label></td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Transportation Mode</td>
                <td>:</td>
                <td>
                    <input id="txtTransportation_mode" type="text" />
                </td>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Vehicle No.</td>
                <td>:</td>
                <td>
                    <input id="txtVehicle_No" type="text" />
                </td>
            </tr>

            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Driver Name</td>
                <td>:</td>
                <td>
                    <input id="TxtDrivername" type="text" /></td>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">&nbsp;</td>
                <td>&nbsp;</td>
                <td></td>
            </tr>



            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Date of Supply</td>
                <td>:</td>
                <td>
                    <input id="txtDateOfSupply" type="text" />
                </td>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Place of Supply</td>
                <td>:</td>
                <td>
                    <input id="txtPlaceOfSupply" type="text" />
                </td>
            </tr>



            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">
                    <div class="select" id="DvMisc" style="margin-left: -9px;">
                        <span class="arr"></span>
                        <select id="ddlGST_Bill_Type" title="Select GST HEAD">
                        </select>
                    </div>
                </td>
                <td>:</td>
                <td style="font-family: Calibri; font-size: 12px">
                    <input id="GST_BillNo" type="text" />
                </td>
                <td id="TdAproxHSN1" style="font-family: Calibri; font-size: 12px; font-weight: bold">HSN Code                     
                </td>
                <td id="TdAproxHSN2">:</td>
                <td id="TdAproxHSN3">
                    <input id="txtHSN_Code" type="text" /></td>
            </tr>

            <tr id="TrAproxGST">
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Rate                   
                </td>
                <td>:</td>
                <td>
                    <input id="txtRate" type="text" style="text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" /></td>

                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">GST%                   
                </td>
                <td>:</td>
                <td>
                    <select id="ddlGSTPer" style="width: 143px;">
                        <option value="0">0</option>
                        <option value="5">5</option>
                        <option value="12">12</option>
                        <option value="18">18</option>
                        <option value="28">28</option>
                    </select>

                </td>
            </tr>

            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Amount                     
                </td>
                <td>:</td>
                <td>
                    <input id="txtGST_ApproxVal" type="text" style="text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" /></td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
                <td>&nbsp</td>
                <td></td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Freight  Charge (Taxable)
                    <input id="txtOtherTaxable" type="text" style="width: 60px; text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" onchange="Calval();" />
                </td>
                <td>:</td>
                <td>
                    <input id="txtOtherTaxPer" type="text" style="width: 30px; text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" onchange="Calval();" />
                    <input id="txtOtherCost" type="text" style="width: 100px; text-align: right" disabled onchange="Calval();" /></td>

                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Freight Charge (Non Taxable)</td>
                <td>:</td>
                <td>
                    <input id="txtOtherNonTaxable" type="text" onkeypress="return restrictInput(this, event, integerOnly);" onchange="Calval();" /></td>
                <td>&nbsp;</td>
            </tr>

            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Discount</td>
                <td>:</td>
                <td>
                    <input id="txtDiscount" type="text" onkeypress="return restrictInput(this, event, integerOnly);" onchange="Calval();" /></td>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">TCS </td>
                <td>:</td>
                <td>
                    <input id="txtTCSPer" type="text" style="width: 40px" onchange="Calval();" />
                    <input id="txtTCSValue" type="text" style="width: 88px" disabled onkeypress="return restrictInput(this, event, integerOnly);" /></td>
                <td>&nbsp;</td>
            </tr>

            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Total Amount </td>
                <td>:</td>
                <td>
                    <input id="txtTotalAmount" type="text" disabled /></td>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">&nbsp;</td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>

            </tr>



            <tr id="RowSavelId">
                <td style="font-family: Calibri; font-size: 11px" colspan="6" align="center">
                    <input type="button" id="BtnUpdateChallan" value="Save" class="btnNew" />
                </td>

            </tr>

        </table>
    </div>

    <div id="DV_UpdateTaxInvoiceDate" style="display: none">
        <table style="width: 100%">
            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Tax Invoice No.</td>
                <td>:</td>
                <td style="font-family: Calibri; font-size: 12px">
                    <input id="txtTaxInvNo" type="text" disabled="disabled" />
                </td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Tax Invoice Dt.</td>
                <td>:</td>
                <td style="font-family: Calibri; font-size: 12px">
                    <input id="txtTaxInvdt" type="text" />
                    <input id="hTaxMatType" type="hidden" />
                </td>
            </tr>
            <tr>
                <td></td>
                <td></td>
                <td></td>
            </tr>
            <tr>
                <td></td>
                <td></td>
                <td>
                    <input type="button" id="BtnUpdateTaxInvoiceNo" value="Update" class="btnNew" />
                </td>

            </tr>
        </table>
    </div>

    <div id="DV_PostInAccount" style="display: none">
        <table style="width: 100%">
            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Tax Invoice No.</td>
                <td>:</td>
                <td style="font-family: Calibri; font-size: 12px">
                    <input id="txtTaxInvoiceNo" type="text" disabled="disabled" />
                </td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Tax Invoice Dt.</td>
                <td>:</td>
                <td style="font-family: Calibri; font-size: 12px">
                    <input id="txtTaxInvoicedt" type="text" disabled="disabled" /></td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Party</td>
                <td>:</td>
                <td>
                    <div class="Gselect-editable" style="width: 142px; border-radius: 3px;">
                        <select id="_ddlParty" name="D2" style="width: 143px; border-radius: 3px;">
                            <option style="display: none"></option>
                        </select>
                        <input id="_txtParty" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" style="width: 122px" />
                    </div>
                </td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Voucher Dt.</td>
                <td>:</td>
                <td style="font-family: Calibri; font-size: 12px">
                    <input id="txtVoucherDate" type="text" /></td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Voucher Type</td>
                <td>:</td>
                <td>
                    <select id="ddlVoucherType" disabled="disabled">
                        <option value="Fabric" selected="selected">Fabric</option>
                        <option value="Accessory">Accessory</option>
                    </select>
                </td>
            </tr>

            <tr>
                <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Expense Head</td>
                <td>:</td>
                <td>
                    <div class="Gselect-editable" style="width: 142px; border-radius: 3px;">
                        <select id="_ddlExpenseHead" name="D2" style="width: 143px; border-radius: 3px;">
                            <option style="display: none"></option>
                        </select>
                        <input id="_txtExpenseHead" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" style="width: 122px" />
                    </div>

                </td>

            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 11px" colspan="3" align="center"></td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-size: 11px" colspan="3" align="center">
                    <input type="button" id="BtnVoucher" value="Save" class="btnNew" />
                </td>
            </tr>

        </table>
    </div>


    <div id="dialog" title="Confirmation Required" style="display: none;">
        Are you sure remove selected challan from below list ?
    </div>

    <div id="GRNdialog" title="<b>Confirmation Required</b>" style="display: none;">
        Do you want to Generate GRN selected TaxInvoices ?
    </div>

    <div id="DV_JobberToBePrint">
        <label id="lbl_JobberToBePrint"></label>
    </div>

    <div id="DV_Export">
    </div>

</asp:Content>

