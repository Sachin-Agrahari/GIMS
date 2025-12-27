<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Report_LeftOverMarking_LeftOverNew" Codebehind="leftOver.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="../../../JS/LeftOver/LeftOver-2.7.js" type="text/javascript"></script>
    <link href="../../../css/LeftOver/LeftOver.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>

    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <%--    <link href="../../../JS/CommnUserControl/jqgrid.css" rel="stylesheet" />--%>
    <link href="../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>

    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/scripts/jquery-1.11.1.min.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>    

    <script type="text/javascript" src="/JS/jqwidgets/jqxdropdownlist.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdropdownbutton.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcolorpicker.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxwindow.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxeditor.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxtooltip.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcheckbox.js"></script>

    <style>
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
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HGroupCompcode" />
    <input type="hidden" id="HUserProfile" />
    <input type="hidden" id="HLoginName" />
    <input type="hidden" id="HRowID" />
    <input type="hidden" id="HOcrPending" />
    <table style="">
        <tr>
            <td colspan="9" style="font-family: Calibri; font-size: 21px; font-weight: bold">Left Over</td>
        </tr>
        <tr>

            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;">Premises</td>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;">Status</td>
            <td style="text-align: center; font-family: Calibri; font-weight: bold; font-size: 13px; text-align: left">

                <input type="radio" id="RdDelDate" name="DelExfactory" value="0" checked="checked" />
                <label id="LblDelDate">Del Date </label>
                <input type="radio" id="RdEx-factDate" name="DelExfactory" value="1" />
                <label id="LblExDate">Ex-Factory Date  </label>
                From       
            </td>
            <td style="text-align: center; font-family: Calibri; font-weight: bold; font-size: 13px; text-align: left">TO</td>
            <td style="text-align: center; font-family: Calibri; font-weight: bold; font-size: 13px;">
                <input type="radio" id="RdBuyer" name="BuyerMerchat" checked="checked" value="0" />
                Buyer
            <input type="radio" id="RdMerchant" name="BuyerMerchat" value="1" />
                <label id="LblMerchant">Merchant</label>
            </td>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;">Brand</td>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;">Style 
            </td>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;">Key Number
            </td>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;"></td>
        </tr>
        <tr>
            <td style="text-align: left; font-family: Calibri;">

                <div id="dvCombo_Premises">
                </div>

                <%--    <div id="DivPremises">
                    <div class="select-editable" style="width: 137px; border-radius: 3px;">                       
                         <select id="DDLpcom" style="width: 137px;border: 1px solid #D1C7AC;font-size: 12px;font-size: 12px;">
                              <option style="display: none"></option>
                         </select>     
                        <input type="text" id="TxtPremises" style="position: absolute; width: 116px; height: 15px;" readonly="readonly" />              
                    </div>
                    <div id="DDL_Premise" class="Typemultiselect" style="background-color:white; width: 136px; height: 145px; margin-top: 0px; z-index: 9990; position: absolute; display: none;border: 1px solid #C5C5E3;">
                        <div id="DDLPremises" style="width: 133px; height: 144px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px; background-color: white;">
                            <input type="checkbox" id="PremisesSelAll" class="txtPremises" />
                            Select All<br />
                        </div>
                    </div>
                </div>--%>
                

            </td>
            <td align="left" style="">
                <select id="DDLShippedStatus" class="DropDown" style="width: 80px; height: 22px">
                    <option value="0">UnShipped</option>
                    <option value="1" selected="selected">Shipped </option>
                </select>
            </td>
            <td style="text-align: left;">
                <input type="text" id="Txt_DateFrom" class="DateTextBox" style="width: 65px; height: 19px" />
            </td>
            <td style="text-align: left;">
                <input type="text" id="Txt_DateTo" class="DateTextBox" style="width: 65px; height: 19px" />
            </td>
            <td style="text-align: left;">

                <div id="DivBuyer">
                    <div class="select-editable" style="width: 137px; border-radius: 3px;">
                        <select id="DDLBuy" style="width: 137px; border: 1px solid #D1C7AC; font-size: 12px; font-size: 12px;">
                            <option style="display: none"></option>
                        </select>
                        <input type="text" id="TxtBuyer" style="position: absolute; width: 116px; height: 15px;" readonly="readonly" />
                    </div>
                    <div id="DDL_Buyer" class="Typemultiselect" style="background-color: white; width: 136px; height: 145px; margin-top: 0px; z-index: 9990; position: absolute; display: none; border: 1px solid #C5C5E3;">
                        <div id="DDLBuyer" style="width: 133px; height: 144px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px; background-color: white;">
                            <input type="checkbox" id="BuyerSelAll" class="txtPremises" />
                            Select All<br />
                        </div>
                    </div>
                </div>





            </td>
            <td style="text-align: left;">

                <select id="DDLBrand" class="DropDown" style="height: 23px"></select>
            </td>
            <td style="text-align: left;">

                <input type="text" id="TxtStyleNo" class="TextBoxStyle" title="Enter or select  Style" />
                <select id="DDLStyle" class="selectstyle" style="width: 124px; height: 23px; border: 1px solid #D1C7AC" onchange="Stylechange(this)" name="DDLStyle"></select>
            </td>
            <td style="text-align: left;">
                <input type="text" id="TxtKeyNo" style="width: 84px" class="TextBoxKey" title="Enter or select  keyNumber" />
                <select id="DDLKey_Number" class="selectstyle" style="width: 106px; height: 23px; border: 1px solid #D1C7AC" onchange="KeyChange(this)" name="DDLKeyNumber"></select>
            </td>
            <td>
                <input type="button" value="Execute" id="BtnExecute" class="btn" /></td>
        </tr>
        <tr>
            <td style="width: 100%" align="center" colspan="9">
                <table id="GrdLeftOver"></table>
                <div id="GrdLeftOverpaging"></div>
            </td>

        </tr>
    </table>

    <div id="DVOCRRemark" style="display: none">
        <table style="width:100%">            
            <tr>
                <td>
                    <textarea id="TxtOcrRemark" cols="96" rows="10" style="resize: none; font-family: cursive; font-size: 12px; border: 1px solid skyblue" placeholder="Enter OCR Remark .."></textarea>
                </td>
            </tr>
            <tr>
                <td align="right">
                    <input type="button" id="BtnSaveOCRRemark" value="Save"  class="btnNew" style="border: 1px solid #a6c9e2;"/>
                </td>
            </tr>
        </table>
    </div>

</asp:Content>

