<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_New_Entry_Order_Production_Order_Style_Wise_Entry_ProductionOrderNew" CodeBehind="ProductionOrderNew.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">

    <script src="../../../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="../../../../JS/Production/Order/ProductionOrder_StyleWise-4.8.js"></script>

    <link href="../../../../css/Production/Order/Order.css" rel="stylesheet" />
    <link href="../../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <script src="../../../../JS/CommnUserControl/grid.locale-en.js"></script>
    <link href="../../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/jquery.jqGrid.min.js"></script>

    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/scripts/jquery-1.11.1.min.js"></script>

    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>

    <script src="/JS/CommnUserControl/CommonControl-1.0.js"></script>

    <title></title>
    <style type="text/css">
        .auto-style1 {
            height: 22px;
            font-size: 13px;
            font-family: Verdana;
            vertical-align: top;
            color: #757575;
            font-weight: 700;
        }

        .auto-style2 {
            height: 22px;
        }

        .auto-style3 {
            height: 22px;
            font-size: 13px;
            font-family: Verdana;
            vertical-align: top;
            padding-left: 25px;
            color: #757575;
            font-weight: 700;
        }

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
                color: #757575;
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
    </style>
</head>

<body>
    <form id="form1" runat="server">
        <div id="DvWidthdetail" style="width: 1215px; padding-left: 0px;">
            <input id="HSelectMultiRequiredfor" type="hidden" />

            <label id="HlblCompCode" style="display: none;"></label>
            <label id="HlblMode" style="display: none;"></label>
            <label id="HlblDeptId" style="display: none;"></label>
            <label id="HlblProcessNameChange" style="display: none;"></label>
            <label id="HlblPremises" style="display: none;"></label>
            <label id="HlblChallanNo" style="display: none;"></label>
            <label id="HlblStyleID" style="display: none;"></label>
            <label id="HlblKey_Number" style="display: none;"></label>
            <label id="HlblDate" style="display: none;"></label>
            <label id="HsoftUserName" style="display: none;"></label>
            <label id="HLoginName" style="display: none;"></label>
            <label id="HDaysDelay" style="display: none;"></label>
            <label id="Hrecieve" style="display: none;"></label>
            <label id="HAvgChk" style="display: none;"></label>



            <table>
                <tr>
                    <td colspan="6" style="height: 16px; width: 1205px">
                        <table align="center" style="width: 100%;">
                            <tr>

                                <td colspan="2" style="150px;">
                                    <label id="LblOrderName" class="MainHeader">Cutting Order</label>
                                    <label id="LblAddEdit" class="MainHeader" style="display: none"></label>


                                    <label id="LblCompcode" style="display: none"></label>
                                    <label id="LblStyleId" style="display: none"></label>
                                    <label id="LblBuyerID" style="display: none"></label>
                                    <label id="LblSizeType" style="display: none"></label>


                                </td>
                                <td></td>
                                <td></td>
                                <td align="Center"></td>
                                <td style="width: 40%" align="right"></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td colspan="6">
                        <table style="margin-left: 9px; width: 100%;">
                            <tr>

                                <td style="font-family: Calibri; font-weight: bold; color: #2E6E9E; vertical-align: top; width: 150px">Challan Number</td>
                                <td style="font-family: Calibri; font-weight: bold; color: red; width: 166px;">
                                    <label id="LblChallanNo" class="lblcsschhln"></label>
                                </td>
                                <td style="font-family: Calibri; font-weight: bold; color: #2E6E9E; vertical-align: top; width: 150px">Challan  Date</td>
                                <td style="padding-left: 7px; vertical-align: top;">

                                    <input type="text" id="TxtOrderDate" style="background-color: white; color: #2E6E9E; border: none;" />
                                    <input type="text" id="checkdate" style="background-color: white; color: #2E6E9E; border: none; display: none" />
                                </td>
                                <td></td>
                                <td style="width: 500px; text-align: right;">
                                    <input type="button" class="btnCssPage" id="BtnDelete" style="width: 100px" value="Delete" />
                                    <input type="button" class="btnCssPage" id="BtnChangePartyDialog" style="width: 100px" value="Change Party" />
                                    <input type="button" class="btnCssPage" id="BtnPrint" value="Print" />
                                    <input type="button" id="BtnNext" value="Next >>" class="btnCssPage" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>

            </table>



        </div>
        <div id="DVProdDetail">
            <table style="width: 1220px; padding-left: 9px;">


                <tr>
                    <td colspan="7" style="height: 5px;">
                        <hr />
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">Jobber/Alias Name</td>
                    <td class="auto-style2">
                        <select id="DDJobber" class="NormalDDL"></select>
                    </td>
                    <td class="SecondTitle">Delivery Date</td>
                    <td class="auto-style2">
                        <input type="text" id="TxtDeliveryDate" class="TxtDate" /></td>
                    <td class="auto-style3" colspan="2">
                        <label style="visibility: hidden">Form Party</label>

                        <%--  </td><td class="SecondTitle" >--%>
                        <input type="radio" id="RDSamling" name="RDSampBulk" value="1" checked="checked" />
                        Sampling
                                   <input type="radio" id="RDBulk" name="RDSampBulk" value="0" />
                        Bulk
                        <select id="DDJFromParty" class="NormalDDL" name="D1" style="visibility: hidden"></select></td>
                    <td></td>
                    <td></td>
                </tr>
                <tr>
                    <td class="NormalTitle">Buyer</td>
                    <td>
                        <label id="LblBuyer" class="lblcss"></label>
                    </td>
                    <td class="SecondTitle">Key Number/Style</td>
                    <td>
                        <label id="LblKey_Number" class="lblcss"></label>
                        <label id="LblStyle" class="lblcss"></label>
                    </td>
                    <td class="SecondTitle">BO Qty with Extra %</td>
                    <td>
                        <label id="LblBoQtyWithExtra" class="lblcss"></label>
                    </td>
                    <td></td>
                    <td></td>
                </tr>

                <tr>
                    <%--  <td class="NormalTitle">BO Quantity</td>
                    <td>
                        <label id="LblBoQty" class="lblcss"></label>
                    </td>--%>
                    <td class="NormalTitle">Mode</td>
                    <td>
                        <select id="DDLDayNightMode" class="NormalDDL">
                            <option value="Day">Day</option>
                            <option value="Night">Night</option>
                        </select>
                    </td>
                    <td class="SecondTitle ">
                        <label class="MRequired">Process to be Done</label>
                    </td>
                    <td style="border: 1px solid; border-color: red;">
                        <div id="dvProcessFor" class="MRequired" style="float: left;"></div>
                    </td>
                    <td class="SecondTitle">Enter Remark</td>
                    <td colspan="3"><%--style="width: 410px;"--%>
                        <textarea placeholder="Enter Remarks" cols="30" rows="1" name="TxtRemarks" id="txtRemarks" class="TxtRemarks" title="Enter Remarks"></textarea>
                        <label id="LblTotalQty" class="lblcss" style="visibility: hidden"></label>
                    </td>

                </tr>

                <tr>
                    <td class="NormalTitle" style="width: 165px;">TaxInvoice /JobWork
                    </td>
                    <td>
                        <select id="ddlReq_TaxInvoice" class="NormalDDL" style="width: 60px;">
                            <option value="N">No</option>
                            <option value="Y">Tax Invoice</option>
                            <option value="J">Job Work</option>
                        </select>
                    </td>

                    <td style="padding-left: 15px">
                        <div class="select" id="DvMisc">
                            <span class="arr"></span>
                            <select id="DDLGSTChallanHead" title="Select GST HEAD" disabled="disabled">
                            </select>
                        </div>
                    </td>
                    <td>
                        <input id="txtBillHeadValue" class="TxtRemarks" type="text" /></td>

                    <td class="SecondTitle" style="width: 150px;">Approx Value</td>
                    <td>
                        <input id="ApproxValue" class="TxtRemarks" onkeypress="return RestrictAndFocus(1,1,this, event, integerOnly);" type="text" style="text-align: right; width: 70px;" />
                    </td>
                    <td class="NormalTitle"></td>
                    <td></td>

                </tr>

            </table>

            <table style="margin-top: 0px;">
                <tr>
                    <td colspan="6">
                        <%-- <table align="center" style="margin-top: 0px; display: none;">
                            <tr>
                                <td colspan="6">
                                    <table class="tblsizegrid" id="tblMainTotal">
                                        <tr>
                                            <td style="width: 100px; color: #2E6E9E; text-align: right">
                                                <label id="lblnamessize">Size:</label></td>
                                            <td class="lblsize">
                                                <label id="lblnames1">S1</label></td>
                                            <td class="lblsize">
                                                <label id="lblnames2">S2</label></td>
                                            <td class="lblsize">
                                                <label id="lblnames3">S3</label></td>
                                            <td class="lblsize">
                                                <label id="lblnames4">S4</label></td>
                                            <td class="lblsize">
                                                <label id="lblnames5">S5</label></td>
                                            <td class="lblsize">
                                                <label id="lblnames6">S6</label></td>
                                            <td class="lblsize">
                                                <label id="lblnames7">S7</label></td>
                                            <td class="lblsize">
                                                <label id="lblnames8">S8</label></td>
                                            <td class="lblsize">
                                                <label id="lblnames9">S9</label></td>
                                            <td class="lblsize">
                                                <label id="lblnames10">S10</label></td>
                                            <td class="lblsize">
                                                <label id="lblnames11">S11</label></td>
                                            <td class="lblsize">
                                                <label id="lblnames12">S12</label></td>
                                            <td class="lblsize">
                                                <label id="lblnames13">S13</label></td>
                                            <td class="lblsize">
                                                <label id="lblnames14">S14</label></td>
                                            <td class="lblsize">
                                                <label id="lblnames15">S15</label></td>
                                            <td class="lblsize">
                                                <label id="lbltotal">Total</label></td>
                                        </tr>
                                        <tr>
                                            <td style="width: 100px; color: #2E6E9E; text-align: right">
                                                <label>Grand Total:</label></td>
                                            <td class="lblsize">
                                                <label id="lbls1">0</label>
                                              
                                            </td>
                                            <td class="lblsize">
                                                <label id="lbls2">0</label>
                                            </td>
                                            <td class="lblsize">
                                                <label id="lbls3">0</label>
                                            </td>
                                            <td class="lblsize">
                                                <label id="lbls4">0</label>
                                            </td>
                                            <td class="lblsize">
                                                <label id="lbls5">0</label>
                                            </td>
                                            <td class="lblsize">
                                                <label id="lbls6">0</label>
                                            </td>
                                            <td class="lblsize">
                                                <label id="lbls7">0</label>
                                            </td>
                                            <td class="lblsize">
                                                <label id="lbls8">0</label>
                                            </td>
                                            <td class="lblsize">
                                                <label id="lbls9">0</label>
                                            </td>
                                            <td class="lblsize">
                                                <label id="lbls10">0</label>
                                            </td>
                                            <td class="lblsize">
                                                <label id="lbls11">0</label>
                                            </td>
                                            <td class="lblsize">
                                                <label id="lbls12">0</label>
                                            </td>
                                            <td class="lblsize">
                                                <label id="lbls13">0</label>
                                            </td>
                                            <td class="lblsize">
                                                <label id="lbls14">0</label>
                                            </td>
                                            <td class="lblsize">
                                                <label id="lbls15">0</label>
                                            </td>
                                            <td class="lblsize">
                                                <label id="lbltl" style="color: red">0</label>
                                            </td>
                                        </tr>

                                    </table>
                                </td>
                            </tr>
                        </table>--%>
                        <table style="width: 1220px; margin-left: 0px">
                            <tr>
                                <td style="width: 1220px">
                                    <table id="GridProdOrder"></table>
                                    <div id="GridProdOrderpaging"></div>
                                </td>
                            </tr>
                        </table>
                    </td>


                </tr>
            </table>

            <%--   <div id="DialogApproxRate" title="Enter Rate Detail" style="display:none">
                <table style="width: 100%">
                  
                    <tr>
                        <td style="font-family: Calibri; font-weight: bold; font-size: 12px; text-underline-position: below" colspan="2"><u>Sewing Job Work Cost</u></td>

                    </tr>
                    <tr>
                        <td></td>
                        <td></td>
                    </tr>
                    <tr>
                        <td></td>
                        <td></td>
                    </tr>
                    <tr>
                        <td style="font-family: Calibri; font-weight: bold; font-size: 11px">Work Type</td>
                        <td>
                            <asp:DropDownList ID="DDLWorkType" runat="server" CssClass="DropDownCost">
                                <asp:ListItem Text="Job Work" Value="Job Work"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td style="font-family: Calibri; font-weight: bold; font-size: 11px">Cost Type</td>
                        <td>
                            <asp:DropDownList ID="DDLCostType" runat="server" CssClass="DropDownCost">
                                <asp:ListItem Text="Approx" Value="Approx"></asp:ListItem>
                                <asp:ListItem Text="Fixed" Value="Fixed"></asp:ListItem>
                                <asp:ListItem Text="No Billing" Value="No Billing"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td style="font-family: Calibri; font-weight: bold; font-size: 11px">Job Work Cost</td>
                        <td>
                            <asp:TextBox ID="TxtCost" runat="server" Text="0" CssClass="textCost" onKeyup="checkNumeric(this);"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td></td>
                    </tr>
                    <tr>
                        <td></td>
                        <td style="text-align: right; padding-right: 20px">
                            <asp:Button ID="BtnsaveAppRate" runat="server" Text="Save" />
                        </td>
                    </tr>
                </table>
            </div>--%>
        </div>


        <div id="DVChangeParty" title="Change Party" style="display: none">
            <table style="width: 100%">

                <tr>
                    <td style="font-family: Calibri; font-weight: bold;">New Party</td>
                    <td>
                        <select id="ddlChangeParty">
                            <option value="--Select--">--Select--</option>
                        </select>
                    </td>
                </tr>
                <tr>
                    <td></td>
                    <td style="text-align: right; padding-right: 20px">
                        <input type="button" class="btnCssPage" id="BtnChangeParty" value="Update" />
                    </td>
                </tr>
            </table>
        </div>


        <div id="DvProdAvg" style="visibility: hidden; vertical-align: top">
            <table style="margin-left: 11px; height: 28px;">
                <tr>
                    <td style="height: 16px">
                        <table style="width: 1202px;">
                            <tr>
                                <td></td>
                                <td></td>
                                <td></td>
                                <td align="Center"></td>
                                <td style="width: 40%" align="right">

                                    <input type="button" class="btnCssPage" id="BtnAdd" value="Add" />
                                    <%--  <input type="button" class="btnCssPage" id="BtnEdit" value="Edit" />--%>
                                    <input type="button" class="btnCssPage" id="BtnSave" value="Save" />

                                    <label id="LblDept_Id" style="display: none"></label>
                                </td>
                            </tr>
                        </table>
                    </td>

                    <tr>
                        <td style="width: 100%" align="center">
                            <table id="grd_ProductionAvg"></table>
                            <div id="grd_ProductionAvgpaging"></div>
                        </td>
                    </tr>
            </table>
        </div>

        <div id="dialog" title="Confirmation Required" style="display: none; font-size: 12px;">
            Are you sure to Delete current Challan ?
        </div>
        <div id="alertBox">
            <div id="LblalertMsg" style="font-size: 15px"></div>
        </div>
    </form>
</body>
</html>
