<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Entry_TestingReport_Default" Codebehind="Default.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <%-- <link href="../../bootstrap/css/bootstrap.min.css" rel="stylesheet" />--%>
    <%--  <link href="../../bootstrap/css/bootstrap.css" rel="stylesheet" />--%>

    <%--    <link href="../../../JS/bootstrap.css" rel="stylesheet" />--%>

    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.lob.js"></script>
    <script src="../../../JS/TestingRequest_Js/TestingRequest-1.0.js"></script>

    <style>
        input {
            display: inline-block;
            height: 20px;
            padding: 4px 6px;
            margin-bottom: 9px;
            font-size: 14px;
            line-height: 20px;
            color: #555;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input id="HCompCode" type="hidden" />
    <input id="HLoginName" type="hidden" />

    <%--<div class="container">
        <div class="row  justify-content-sm-start">
            <div class="col-sm" style="text-align: left;">
                <h3>TESTING REQUEST </h3>
            </div>
            <div class="col-sm">
                <input type="button" id="BtnNew" class="btnNew" value="New" style="float: right;" />
                <input type="button" id="BtnSave" class="btnNew" value="Save" style="float: right;" />
                <input type="button" id="BtnOpen" class="btnNew" value="Open" style="float: right;" />
                <input type="button" id="BtnPrint" class="btnNew" value="Print" style="float: right;" />
            </div>
        </div>
        <div class="row justify-content-sm-start">
            <div class="col-sm" style="text-align: left;">
                Request # <span style="color: red">*</span> :
            </div>
            <div class="col-sm">
                <input id="txtRequestNo" type="text" disabled="disabled" />
            </div>
            <div class="col-sm" style="text-align: left;">
                Request Date <span style="color: red">*</span> :
            </div>
            <div class="col-sm">
                <input id="txtRequestdate" type="text" disabled="disabled" />
            </div>
        </div>
        <div class="row justify-content-sm-start">
            <div class="col-sm" style="text-align: left;">
                <hr>
            </div>
        </div>

    </div>--%>

    <table style="width: 80%">

        <tr>
            <td colspan="3" style="text-align: left; font-size: 20px">
                <b>TESTING REQUEST </b>
            </td>
            <td colspan="3">
                <input type="button" id="BtnNew" class="btnNew" value="New" style="float: right;" />
                <input type="button" id="BtnSave" class="btnNew" value="Save" style="float: right;" />
                <input type="button" id="BtnOpen" class="btnNew" value="Open" style="float: right;" />
                <input type="button" id="BtnPrint" class="btnNew" value="Print" style="float: right;" />
            </td>
        </tr>
        <tr style="height: 10px">
            <td class="HeadClass">Report Type</td>
            <td>:</td>
            <td>
                <div id="dvReportType"></div>
            </td>
            <td class="HeadClass"></td>
            <td></td>
            <td></td>
        </tr>

        <tr style="height: 10px">
            <td class="HeadClass">Request # <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtRequestNo" type="text" disabled="disabled" />
            </td>
            <td class="HeadClass">Request Date <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtRequestdate" type="text" disabled="disabled" />
            </td>
        </tr>

        <tr>
            <td colspan="6">
                <hr>
            </td>
        </tr>
        <tr style="height: 10px">
            <td class="HeadClass">BUYER <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <div id="Dv_Buyer">
                </div>
            </td>
            <td class="HeadClass">STYLE <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <div id="Dv_Style">
                </div>
            </td>
        </tr>
        <tr style="height: 10px">
            <td class="HeadClass">KEY NUMBER <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <div id="Dv_KeyNo">
                </div>
            </td>
            <td class="HeadClass">BRAND</td>
            <td>:</td>
            <td>
                <input id="txtBand" disabled="disabled" type="text" />
            </td>
        </tr>

        <tr style="height: 10px">
            <td class="HeadClass">DIVISION <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtDivision" type="text" disabled="disabled" />
            </td>
            <td class="HeadClass">SERVICE REQUIRED</td>
            <td>:</td>
            <td>
                <div id="Dv_ServiceRequired">
                </div>
            </td>
        </tr>

        <tr class="Class_JCREW">
            <td colspan="6">
                <hr>
            </td>
        </tr>

        <tr class="Class_JCREW">
            <td colspan="6">
                <b>REPORT EXTENSION APPLICATION REQUEST:</b>
                (Applicable to Trim, Material or Fabric reports only. If approved, the extension will be 1 year from the report’s original expiry date)
            </td>
        </tr>

        <tr class="Class_JCREW">
            <td colspan="6">
                <span style="float: left">
                    <input type="checkbox" id="ChkREPORT_EXTENSION_APPLICATION" value="1" />
                </span>
                <span style="float: left; margin-top: 4px; margin-left: 5px;">Yes, apply for a report validity extension (No Sample Submitted, Documents only) 
                </span>
            </td>
        </tr>

        <tr class="Class_JCREW">
            <td colspan="6">
                <span style="float: left; margin-top: 4px; margin-left: 5px;">Please provide related BV Report #: 
                </span>
                <span style="float: left">
                    <input type="text" id="ChkREPORT_EXTENSION_APPLICATION_NO" />
                </span>
            </td>
        </tr>


        <tr style="height: 10px" class="Class_Chico Class_JCREW">

            <td class="HeadClass" colspan="3">
                <span style="float: left">
                    <input type="checkbox" id="ChkReturnSample" value="1" />
                </span>
                <span style="float: left; margin-top: 4px; margin-left: 5px;">Return Sample(s) (shipping and handling charges apply)
                </span>

            </td>
            <td></td>
            <td></td>
            <td style="text-align: right;">*available for certain tests only          </td>
        </tr>

        <tr class="Class_JILL">
            <td colspan="6">
                <hr>
            </td>
        </tr>

        <tr style="height: 10px" class="Class_JILL">
            <td class="HeadClass">J. JILL CONTACT <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtJillContact" type="text" />
            </td>
            <td class="HeadClass">LAB NO</td>
            <td>:</td>
            <td>
                <input id="txtLab_No" type="text" />
            </td>
        </tr>
        <tr style="height: 10px" class="Class_JILL">
            <td class="HeadClass">DATE IN <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtDateIn" type="text" />
            </td>
            <td class="HeadClass">DUE DATE</td>
            <td>:</td>
            <td>
                <input id="txtDue_Date" type="text" />
            </td>
        </tr>
        <tr class="Class_Chico">
            <td colspan="6">
                <hr>
            </td>
        </tr>


        <tr class="Class_Chico">
            <td colspan="6">
                <b>SUBMITTER RECIPIENTS </b>
            </td>
        </tr>


        <tr style="height: 10px" class="Class_Chico Class_JCREW">
            <td class="HeadClass">SUBMITTER / REPORT RECIPIENTS <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtSubmitter" type="text" />
            </td>
            <td class="HeadClass">EMAIL ADDRESS</td>
            <td>:</td>
            <td>
                <input id="txtSubmitter_Email" type="text" />
            </td>
        </tr>
        <tr style="height: 10px" class="Class_Chico Class_JCREW">
            <td class="HeadClass">COMPLETE ADDRESS 1 <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtSubmitter_Address1" type="text" />
            </td>
            <td class="HeadClass">COMPLETE ADDRESS 2</td>
            <td>:</td>
            <td>
                <input id="txtSubmitter_Address2" type="text" />
            </td>
        </tr>
        <tr style="height: 10px" class="Class_Chico Class_JCREW">
            <td class="HeadClass">TELEPHONE <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtSubmitter_telephone" type="text" />
            </td>
            <td class="HeadClass">FAX</td>
            <td>:</td>
            <td>
                <input id="txtSubmitter_FAX" type="text" />
            </td>
        </tr>
        <tr style="height: 10px" class="Class_JCREW">
            <td class="HeadClass">Phone</td>
            <td>:</td>
            <td>
                <input id="txtSubmitter_Phone" type="text" />
            </td>

            <td class="HeadClass">Address (Chinese, if address is in China)</td>
            <td>:</td>
            <td>
                <input id="txtSubmitter_Chinese_Address" type="text" />
            </td>

        </tr>


        <tr class="Class_JCREW">
            <td colspan="6">
                <hr>
            </td>
        </tr>

        <tr class="Class_JCREW">
            <td colspan="6">
                <b>QUOTATION REQUEST: (Check One Only If Applicable)</b>
            </td>
        </tr>

        <tr style="height: 10px" class="Class_JCREW">
            <td class="HeadClass" colspan="2">
                <span style="float: left">
                    <input type="checkbox" id="ChkQUOTATION_Request1" value="Quotation requested1" onchange="ChangeControlTopen(this,'txtQuotationReq_Test');"  />
                </span>
                <span style="float: left; margin-top: 4px; margin-left: 5px;">Test in accordance with: Quotation #: 
                </span>
            </td>
            <td>
                <input id="txtQuotationReq_Test" type="text" style="display:none" /></td>
            <td></td>
            <td>Dated: </td>
            <td>
                <input id="txtQuotationReq_Date" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="Class_JCREW">
            <td class="HeadClass" colspan="4">
                <span style="float: left">
                    <input type="checkbox" id="ChkQUOTATION_Request2" value="Quotation requested2" />
                </span>
                <span style="float: left; margin-top: 4px; margin-left: 5px;">Quotation requested prior to initiation of testing
                </span>
            </td>

            <td></td>
            <td></td>
        </tr>

        <tr class="Class_JCREW">
            <td colspan="6">
                <hr>
            </td>
        </tr>

        <tr style="height: 10px" class="Class_JCREW">
            <td class="HeadClass">
                <span style="float: left; margin-top: 4px; margin-left: 5px;">Category
                </span>
            </td>
            <td colspan="5">
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chkCategory" value="Boys" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Boys
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chkCategory" value="Girls" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Girls
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chkCategory" value="Mens" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Mens
                            </span>
                        </td>
                        <td></td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chkCategory" value="Womens" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Womens
                            </span>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>

        <tr class="Class_JCREW">
            <td colspan="6">
                <hr>
            </td>
        </tr>

        <tr style="height: 10px" class="Class_JCREW">
            <td class="HeadClass">
                <span style="float: left; margin-top: 4px; margin-left: 5px;">SubCategory
                </span>
            </td>
            <td colspan="5">
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chksubCategory" value="Accessories" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Accessories
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chksubCategory" value="Dress" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Dress
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chksubCategory" value="Footwear" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Footwear
                            </span>
                        </td>
                        <td></td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chksubCategory" value="Home" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Home
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chksubCategory" value="Intimates" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Intimates
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chksubCategory" value="Jacket / Blazer" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Jacket / Blazer
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chksubCategory" value="Knit Fabric" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Knit Fabric
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chksubCategory" value="Lounge" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Lounge
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chksubCategory" value="Outerwear" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Outerwear
                            </span>
                        </td>
                        <td></td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chksubCategory" value="Pants" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Pants
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chksubCategory" value="Shirt" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Shirt
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chksubCategory" value="Shorts" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Shorts
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chksubCategory" value="Skirt" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Skirt
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chksubCategory" value="Sleepwear" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Sleepwear
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chksubCategory" value="Sportcoat" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Sportcoat
                            </span>
                        </td>
                        <td></td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chksubCategory" value="Sweaters" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Sweaters
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chksubCategory" value="Swim" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Swim
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chksubCategory" value="T-Shirt" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">T-Shirt
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chksubCategory" value="Underwear" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Underwear
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chksubCategory" value="Vest" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Vest
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chksubCategory" value="Woven Fabric" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Woven Fabric
                            </span>
                        </td>
                        <td></td>
                        <td></td>
                        <td></td>
                        <td></td>
                    </tr>
                </table>
            </td>
        </tr>

        <tr style="height: 10px" class="Class_JCREW">
            <td class="HeadClass">
                <span style="float: left; margin-top: 4px; margin-left: 5px;">Stage
                </span>
            </td>
            <td colspan="5">
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chkStage" value="Development" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Development
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chkStage" value="Bulk" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Bulk 
                            </span>
                        </td>
                        <td></td>
                        <td></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr class="Class_JCREW">
            <td colspan="6">
                <hr>
            </td>
        </tr>
        <tr style="height: 10px" class="Class_JCREW">
            <td class="HeadClass">
                <span style="float: left; margin-top: 4px; margin-left: 5px;">Bulk-Before Wash Denim
                </span>
            </td>
            <td colspan="5">
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="radio" name="rdCategory" value="YES" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">YES
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="radio" name="rdCategory" value="NO" checked="checked" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">NO 
                            </span>
                        </td>
                        <td></td>
                        <td></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr class="Class_JCREW">
            <td colspan="6">
                <hr>
            </td>
        </tr>
        <tr style="height: 10px" class="Class_JCREW">
            <td class="HeadClass">
                <span style="float: left; margin-top: 4px; margin-left: 5px;">Product Line
                </span>
            </td>
            <td colspan="5">
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chkProductLine" value="Apparel, Accessories, Footwear" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Apparel, Accessories, Footwear
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chkProductLine" value="Hardlines" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Hardlines 
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chkProductLine" value="Cosmetics" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Cosmetics 
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chkProductLine" value="Toys (Full Testing, No Document Review)" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Toys (Full Testing, No Document Review)
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="chkProductLine" value="Toys (Document Review + Testing)" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Toys (Document Review + Testing) 
                            </span>
                        </td>
                        <td></td>
                    </tr>

                </table>
            </td>
        </tr>


        <tr>
            <td colspan="6">
                <hr>
            </td>
        </tr>
        <tr>
            <td colspan="6">
                <input type="checkbox" id="ChkInvoice_To_YesNo" value="0" />
                <b>INVOICE TO SUBMITTER</b>
            </td>
        </tr>

        <tr style="height: 10px">
            <td class="HeadClass">COMPANY NAME <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtInvoice_Submitter" type="text" />
            </td>
            <td class="HeadClass">EMAIL ADDRESSES</td>
            <td>:</td>
            <td>
                <input id="txtInvoice_Submitter_Email" type="text" />
            </td>
        </tr>
        <tr style="height: 10px">
            <td class="HeadClass">CONTACT PERSON <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtInvoice_Contact_Person" type="text" />
            </td>
            <td class="HeadClass">COMPLETE ADDRESS</td>
            <td>:</td>
            <td>
                <input id="txtInvoice_Submitter_Address" type="text" />
            </td>
        </tr>
        <tr style="height: 10px">
            <td class="HeadClass">TELEPHONE <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtInvoice_Submitter_telephone" type="text" />
            </td>
            <td class="HeadClass">FAX</td>
            <td>:</td>
            <td>
                <input id="txtInvoice_Submitter_FAX" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="Class_JCREW">
            <td class="HeadClass">CITY <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtInvoice_Submitter_CITY" type="text" />
            </td>
            <td class="HeadClass">ZIP</td>
            <td>:</td>
            <td>
                <input id="txtInvoice_Submitter_ZIP" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="Class_JCREW">
            <td class="HeadClass">STATE <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtInvoice_Submitter_STATE" type="text" />
            </td>
            <td class="HeadClass"></td>
            <td></td>
            <td></td>
        </tr>

        <tr>
            <td colspan="6">
                <hr>
            </td>
        </tr>

        <tr style="height: 10px" class="Class_Chico Class_Chico">
            <td class="HeadClass">FACTORY NAME <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtFactory_Name" type="text" />
            </td>
            <td class="HeadClass">FACTORY ID #</td>
            <td>:</td>
            <td>
                <input id="txtFactory_ID" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="Class_Chico Class_Chico Class_JCREW">
            <td class="HeadClass">VENDOR NAME <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtVendor_Name" type="text" />
            </td>
            <td class="HeadClass">VENDOR ID #</td>
            <td>:</td>
            <td>
                <input id="txtVendor_ID" type="text" />
            </td>
        </tr>
        <tr style="height: 10px" class="Class_JILL Class_JCREW">
            <td class="HeadClass">VENDOR CONTACT <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtVendor_Contact" type="text" />
            </td>
            <td class="HeadClass">VENDOR EMAIL</td>
            <td>:</td>
            <td>
                <input id="txtVendor_Email" type="text" />
            </td>
        </tr>
        <tr style="height: 10px" class="Class_JILL Class_JCREW">
            <td class="HeadClass">VENDOR PHONE <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtVendor_Phone" type="text" />
            </td>
            <td class="HeadClass">VENDOR ADDRESS</td>
            <td>:</td>
            <td>
                <input id="txtVendor_Address" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="Class_Chico Class_Chico Class_JCREW">
            <td class="HeadClass">AGENT NAME (IF AVAILABLE) <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtAgent_Name" type="text" />
            </td>
            <td class="HeadClass">AGENT ID # (if available)</td>
            <td>:</td>
            <td>
                <input id="txtAgent_ID" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="Class_JILL Class_JCREW">
            <td class="HeadClass">AGENT CONTACT <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtAgent_Contact" type="text" />
            </td>
            <td class="HeadClass">AGENT EMAIL</td>
            <td>:</td>
            <td>
                <input id="txtAgent_Email" type="text" />
            </td>
        </tr>
        <tr style="height: 10px" class="Class_JILL Class_JCREW">
            <td class="HeadClass">AGENT PHONE <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtAgent_Phone" type="text" />
            </td>
            <td class="HeadClass">AGENT ADDRESS</td>
            <td>:</td>
            <td>
                <input id="txtAgent_Address" type="text" />
            </td>
        </tr>

        <tr class="Class_Chico Class_Chico Class_JCREW">
            <td colspan="6">
                <hr>
            </td>
        </tr>
        <tr style="height: 10px" class="Class_Chico Class_Chico Class_JCREW">
            <td class="HeadClass">SAMPLE DESCRIPTION <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtSample_desc" type="text" />
            </td>
            <td class="HeadClass">FABRIC SUPPLIER</td>
            <td>:</td>
            <td>
                <input id="txtFabric_supplier" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="Class_JCREW">
            <td class="HeadClass">MANUFACTURER <span style="color: red">*</span> </td>
            <td>:</td>
            <td>
                <input id="txtManufacturer" type="text" />
            </td>
            <td class="HeadClass"></td>
            <td>:</td>
            <td></td>
        </tr>

        <tr style="height: 10px" class="Class_JCREW">
            <td class="HeadClass" colspan="6">
                <span style="float: left">CONTAINS NON-TEXTILE PARTS OF ANIMAL ORIGIN :
                    <div id="dv_Part_of_Animal_Origin"></div>
                    Party Name
                    <input id="txtPart_of_Animal_Origin_PartyName" type="text" />
                    Material
                    <input id="txtPart_of_Animal_Origin_Material" type="text" />
                </span>
            </td>
        </tr>


        <tr style="height: 10px" class="Class_Chico Class_Chico Class_JCREW">
            <td class="HeadClass">FIBER CONTENT</td>
            <td>:</td>
            <td>
                <input id="txtFiber_Content" type="text" />
            </td>
            <td class="HeadClass">FABRIC ID/ARTICLE #:</td>
            <td>:</td>
            <td>
                <input id="txtFabric_Id" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="Class_JILL">
            <td class="HeadClass">FIBER CONTENT(LINING)</td>
            <td>:</td>
            <td>
                <input id="txtFiber_Content_Lining" type="text" />
            </td>
            <td class="HeadClass">FIBER CONTENT(TRIM/ORNAMENTATION)</td>
            <td>:</td>
            <td>
                <input id="txtFiber_Content_Trim" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="Class_JCREW">
            <td class="HeadClass">END USE<span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtEndUse" type="text" />
            </td>
            <td class="HeadClass">SHIPMENT DATE</td>
            <td>:</td>
            <td>
                <input id="txtShipmentDate" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="Class_JCREW">
            <td class="HeadClass">SUBMITTED CARE LABEL<span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtSubmittedCareLabel" type="text" />
            </td>
            <td class="HeadClass">WASH TYPE</td>
            <td>:</td>
            <td>
                <div id="dvWashType">
                </div>
                <input id="txtWashType" type="text" style="width: 80px;" />
            </td>
        </tr>


        <tr style="height: 10px" class="Class_Chico Class_JILL Class_JCREW">
            <td class="HeadClass">COLOR(S)<span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtColor" type="text" />
            </td>
            <td class="HeadClass">FABRIC/GARMENT WEIGHT</td>
            <td>:</td>
            <td>
                <input id="txtFabric_garment_weight" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="Class_Chico Class_JILL Class_JCREW">
            <td class="HeadClass">COUNTRY OF ORIGIN</td>
            <td>:</td>
            <td>
                <input id="txtCountry_of_origin" type="text" />
            </td>
            <td class="HeadClass">THREAD COUNT</td>
            <td>:</td>
            <td>
                <input id="txtThread_Count" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="Class_Chico Class_JILL">
            <td class="HeadClass">GARMENT COUNTRY OF ORIGIN</td>
            <td>:</td>
            <td>
                <input id="txtGarment_Country_of_Origin" type="text" />
            </td>
            <td class="HeadClass"></td>
            <td></td>
            <td></td>
        </tr>

        <tr style="height: 10px" class="Class_Chico">
            <td class="HeadClass">CARE CODE</td>
            <td>:</td>
            <td>
                <input id="txtCare_code" type="text" />
            </td>
            <td class="HeadClass">FINISHING</td>
            <td>:</td>
            <td>
                <div id="dv_Finishing">
                </div>
            </td>
        </tr>

        <tr style="height: 10px" class="Class_Chico">
            <td class="HeadClass">MATERIAL TYPE</td>
            <td>:</td>
            <td>
                <div id="dv_Material_type">
                </div>
            </td>
            <td class="HeadClass">DEPARTMENT</td>
            <td>:</td>
            <td>
                <input id="txtDepatment" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="Class_Chico Class_Chico Class_JCREW">
            <td class="HeadClass">SEASON</td>
            <td>:</td>
            <td>
                <input id="txtSeason" type="text" disabled="disabled" />
            </td>
            <td class="HeadClass">PURCHASE ORDER #</td>
            <td>:</td>
            <td>
                <input id="txtPurchase_Order" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="Class_JILL Class_JCREW">
            <td class="HeadClass">FABRIC FINISH</td>
            <td>:</td>
            <td>
                <input id="txtFabric_Finish" type="text" />
            </td>
            <td class="HeadClass">GARMENT FINISH</td>
            <td>:</td>
            <td>
                <input id="txtGarment_Finish" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="Class_JILL Class_JCREW">
            <td class="HeadClass">DYE TYPE</td>
            <td>:</td>
            <td>
                <input id="txtDye_Type" type="text" />
            </td>
            <td class="HeadClass">DYE PRINT METHOD</td>
            <td>:</td>
            <td>
                <input id="txtDye_Print_Method" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="Class_JILL">
            <td class="HeadClass">YARN SIZE</td>
            <td>:</td>
            <td>
                <input id="txtYarn" type="text" />
            </td>
            <td class="HeadClass">CONTRACT WEIGHT</td>
            <td>:</td>
            <td>
                <input id="txtContract_Weight" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="Class_JILL">
            <td class="HeadClass">MILL</td>
            <td>:</td>
            <td>
                <input id="txtMILL" type="text" />
            </td>
            <td class="HeadClass">ARTICLE QUALITY</td>
            <td>:</td>
            <td>
                <input id="txtArticleQuality" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="Class_JCREW">
            <td class="HeadClass">SPECIAL CLAIMS</td>
            <td>:</td>
            <td>
                <div id="dvSpecialClaims">
                </div>
                <input id="txtSpecialClaims" type="text" />
            </td>
            <td class="HeadClass">Fabric Type<span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <div id="dvFabricType">
                </div>
            </td>
        </tr>

        <tr class="Class_Chico">
            <td colspan="6">
                <hr>
            </td>
        </tr>
        <tr class="Class_Chico">
            <td colspan="6">
                <b>END USE </b>
            </td>
        </tr>
        <tr style="height: 100px" class="Class_Chico">
            <td class="HeadClass" colspan="3">
                <table style="width: 100%">
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkEndUse" value="ACTIVEWEAR" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">ACTIVEWEAR
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkEndUse" value="Intimates" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">INTIMATES
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkEndUse" value="Sweaters" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">SWEATERS
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkEndUse" value="Black Label" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">BLACK LABEL
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkEndUse" value="Jackets" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">JACKETS
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkEndUse" value="Swimwear" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">SWIMWEAR
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkEndUse" value="Denim" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">DENIM
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkEndUse" value="Knit Tops" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">KNIT TOPS
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkEndUse" value="Travelers" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">TRAVELERS
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkEndUse" value="Dresses" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">DRESSES
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkEndUse" value="Outerwear" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">OUTERWEAR
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkEndUse" value="Woven Tops" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">WOVEN TOPS
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkEndUse" value="Easywear" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">EASYWEAR
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkEndUse" value="Pant/Legging" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">PANT/LEGGING
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" id="ChkEndUseOther" value="1" onchange="ChangeControlTopen(this,'txtEnduse');" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Other   
                                   <input type="text" id="txtEnduse" value="" style="width: 100px;display:none" />
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkEndUse" value="Foundations" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">FOUNDATIONS
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkEndUse" value="Skirts" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">SKIRTS
                            </span>
                        </td>
                        <td></td>
                    </tr>
                </table>
            </td>
            <td colspan="3" style="vertical-align: top;">
                <table style="width: 100%;">
                    <tr>
                        <td><b>TRIMS</b></td>
                        <td><b>LABELS</b></td>
                    </tr>
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkTrims" value="Metal Trim" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">METAL TRIM
                            </span>

                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkLabel" value="HEAT SEAL LABELS" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">HEAT SEAL LABELS
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkTrims" value="NON-METAL TRIM" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">NON-METAL TRIM
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkLabel" value="WOVEN / PRINT LABELS" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">WOVEN / PRINT LABELS
                            </span>
                        </td>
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
                        <td></td>
                        <td></td>
                    </tr>

                </table>
            </td>
        </tr>

        <tr class="Class_JCREW">
            <td colspan="6">
                <hr>
            </td>
        </tr>
        <tr class="Class_JCREW">
            <td colspan="6">
                <b>TEST PACKAGE TO BE CONDUCTED </b>
            </td>
        </tr>

        <tr style="height: 100px" class="Class_JCREW">
            <td class="HeadClass" colspan="6">
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkTestingConducted" value="Trim Full Test" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Trim Full Test
                            </span>
                        </td>

                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkTestingConducted" value="Fabric Full Test" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Fabric Full Test
                            </span>
                        </td>

                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkTestingConducted" value="Garment Full Test" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Garment Full Test
                            </span>
                        </td>

                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkTestingConducted" value="Additional Colorway" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Additional Colorway
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkTestingConducted" value="Retest" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Retest
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkTestingConducted" value="Accessories" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Accessories
                            </span>
                        </td>

                        <td colspan="4">
                            <span style="float: left">
                                <input type="text" id="txtAccessories" style="width: 100%" value="" />
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td colspan="6">
                            For Garment Full test, Additional Colorway and retest request, Please provide previous report no.: 
                                 <input type="text" id="txtTEST_PACKAGE_TOBE_CONDUCTED_REPORTNO" style="width: 100%" value="" />
                        </td>
                    </tr>
                      <tr>
                        <td colspan="6">
                           For other test(s) request, please specify:
                                 <input type="text" id="txtTEST_PACKAGE_TOBE_CONDUCTED_OTHERTEST" style="width: 100%" value="" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>

        <tr class="Class_JCREW">
            <td colspan="6">
                <hr>
            </td>
        </tr>
        <tr class="Class_JCREW">
            <td colspan="6">
                <b>SUBMITTED J.CREW CARE INSTRUCTION</b>
            </td>
        </tr>
        <tr style="height: 100px" class="Class_JCREW">
            <td class="HeadClass" colspan="6">
                <table style="width: 100%;">
                    <tr>
                        <td>(A) Basic Care Code
                        </td>
                        <td colspan="3"></td>
                    </tr>

                    <tr>
                        <td>
                            <b>Machine Wash</b>
                        </td>
                        <td>
                            <b>Hand Wash</b>
                        </td>
                        <td>
                            <b>Dry Clean</b>
                        </td>
                        <td></td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSubmittedInstruction" value="MW-TD" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">MW-TD
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSubmittedInstruction" value="HW-1" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">HW-1
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSubmittedInstruction" value="DC-O" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">DC-O
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSubmittedInstruction" value="DC" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">DC
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSubmittedInstruction" value="MW-LD" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">MW-LD
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSubmittedInstruction" value="HW-2" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">HW-2
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSubmittedInstruction" value="DC-L" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">DC-L
                            </span>
                        </td>
                        <td></td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSubmittedInstruction" value="MW-LF" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">MW-LF
                            </span>
                        </td>
                        <td></td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSubmittedInstruction" value="DC-P" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">DC-P
                            </span>
                        </td>
                        <td></td>
                    </tr>

                    <tr>
                        <td>(B) Other/Options (If applicable)
                        </td>
                        <td colspan="3"></td>
                    </tr>

                    <tr>
                        <td colspan="4">
                            <span style="float: left">
                                <input type="checkbox" name="ChkSubmittedInstruction" value="OtherOptions" onchange="ChangeControlTopen(this,'txtOtherOptions');"  />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">
                                <input type="text" id="txtOtherOptions" value="" style="display:none" />
                            </span>
                        </td>
                    </tr>

                </table>

            </td>
        </tr>

        <tr class="Class_JCREW">
            <td colspan="6">
                <hr>
            </td>
        </tr>
        <tr class="Class_JCREW">
            <td colspan="6">
                <b>TESTS TO BE CONDUCTED (For Additional or Individual Test Requests If Appropriate) </b>
            </td>
        </tr>

        <tr class="Class_JCREW">
            <td colspan="6">

                <table style="width: 100%;">
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Colorfastness" value="Colorfastness" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Colorfastness
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="Testing_ToBe_Conduct_FiberComposition" value="FiberComposition" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Fiber Composition & Micro Analysis
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Analytical" value="Analytical" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Analytical 
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Colorfastness" value="Bleach, Chlorine" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Bleach, Chlorine
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_FiberComposition" value="DamageDefectAnalysis" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Damage/ Defect Analysis
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Analytical" value="Fabric pH" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Fabric pH 
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Colorfastness" value="Bleach, Non-Chlorine" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Bleach, Non-Chlorine
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_FiberComposition" value="Fiber Composition" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Fiber Composition
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Analytical" value="Formaldehyde" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Formaldehyde
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Colorfastness" value="Chlorinated Pool Water" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Chlorinated Pool Water
                            </span>
                        </td>
                        <td>
                            <span style="float: left;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Flammability" value="Flammability" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Flammability
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Analytical" value="Chromium VI" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Chromium VI
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Colorfastness" value="Crocking" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Crocking
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Flammability" value="Blankets" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Blankets
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Analytical" value="Azo" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Azo
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Colorfastness" value="Drycleaning" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Drycleaning
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Flammability" value="Carpets" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Carpets
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Analytical" value="Nickel Release" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Nickel Release
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Colorfastness" value="Laundering" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Laundering
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Flammability" value="Children’s Sleepwear" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Children’s Sleepwear
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Analytical" value="Lead In Paint and Surface Coating" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Lead In Paint and Surface Coating
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Colorfastness" value="Domestic" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Domestic
                            </span>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Colorfastness" value="Accelerated" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Accelerated
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Flammability" value="Mattress Pads" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Mattress Pads
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Analytical" value="Total Lead Content (Metals and all Substrate)" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Total Lead Content (Metals and all Substrate)
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Colorfastness" value="Light" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Light
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Flammability" value="Wearing Apparel" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Wearing Apparel
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Analytical" value="Cadmium" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Cadmium
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Colorfastness" value="Perspiration" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Perspiration
                            </span>
                        </td>
                        <td>
                            <span style="float: left;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Construction" value="Construction" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Construction
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Analytical" value="Phthalates" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Phthalates
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Colorfastness" value="Sea Water" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Sea Water
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Construction" value="Fabric Weigh" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Fabric Weigh
                            </span>
                        </td>
                        <td>
                            <span style="float: left;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Miscellaneous" value="Miscellaneous" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Miscellaneous
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Colorfastness" value="Water" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Water
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Construction" value="Seam Type" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Seam Type
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Miscellaneous" value="Abrasion Resistance" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Abrasion Resistance
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td></td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Colorfastness" value="Stitch Count" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Stitch Count
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Miscellaneous" value="Pile Retention" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Pile Retention
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Laundering" value="LaunderingDrycleaning" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Laundering/ Drycleaning
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Construction" value="Thread Count" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Thread Count
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Miscellaneous" value="Pilling Resistance" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Pilling Resistance
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Laundering" value="Dimensional Stability" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Dimensional Stability
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Construction" value="Yarn Size" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Yarn Size
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Miscellaneous" value="Soil Release" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Soil Release
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Laundering" value="General Appearance" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">General Appearance
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Construction" value="Yarn Twist" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Yarn Twist
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Miscellaneous" value="Water Absorption" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Water Absorption
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td></td>
                        <td>
                            <span style="float: left;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Strength" value="Strength" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Strength
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Miscellaneous" value="Water Repellency" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Water Repellency
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Laundering" value="Smoothness Appearance" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Smoothness Appearance
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Strength" value="Bursting Strength" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Bursting Strength
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Miscellaneous" value="Water Resistance" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Water Resistance
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td></td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Strength" value="Seam Strength" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Seam Strength
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Laundering" value="Others" onchange="ChangeControlTopen(this,'txtTTBC_Other');"   />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Others
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td></td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Strength" value="Tear Strength" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Tear Strength
                            </span>
                        </td>
                        <td>
                            <input id="txtTTBC_Other" type="text" style="display:none" />
                        </td>
                    </tr>

                    <tr>
                        <td></td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="Testing_ToBe_Conduct_Strength" value="Tensile Strength" onchange="ChangeControlTopen(this,'txtTTBC_SpecialInstrucation');" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Tensile Strength
                            </span>
                        </td>
                        <td></td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left;">
                                <input type="checkbox" name="ChkTestingToBeConducted" value="SpecialInstruction" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Special Instruction(s):
                            </span>
                        </td>
                        <td>
                            <input id="txtTTBC_SpecialInstrucation" type="text" style="display:none" />
                        </td>
                        <td></td>
                    </tr>

                </table>

            </td>
        </tr>

        <tr class="Class_Chico">
            <td colspan="6">
                <hr>
            </td>
        </tr>
        <tr class="Class_Chico">
            <td colspan="6">
                <b>TESTING TO BE CONDUCTED </b>
            </td>
        </tr>

        <tr style="height: 100px" class="Class_Chico">
            <td class="HeadClass" colspan="6">
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkTestingConducted" value="Fabric, Development" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Fabric, Development
                            </span>
                        </td>
                        <td colspan="2">
                            <span style="float: left">
                                <input type="checkbox" name="ChkTestingConducted" value="Fabric, Colorblock Initial Test" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Fabric, Colorblock Initial Test
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkTestingConducted" value="Leather, Development" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Leather, Development
                            </span>
                        </td>
                        <td colspan="2">
                            <span style="float: left">
                                <input type="checkbox" name="ChkTestingConducted" value="Fabric, Colorblock Mock-Up Appearance after Care" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Fabric, Colorblock Mock-Up Appearance after Care
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkTestingConducted" value="Fabric, Production" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Fabric, Production
                            </span>
                        </td>

                        <td colspan="2">
                            <span style="float: left">
                                <input type="checkbox" name="ChkTestingConducted" value="Fabric, Colorblock Bulk Test" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Fabric, Colorblock Bulk Test
                            </span>
                        </td>

                    </tr>

                    <tr>
                        <td colspan="3">
                            <hr>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left">
                                <input id="chkTesting_Conducted_1" type="checkbox" value="Fabric, Additional Colorway" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Fabric, Additional Colorway
                            </span>
                        </td>

                        <td class="HeadClass">Provide Full Fabric Test Report No.2
                        </td>
                        <td>
                            <input id="txtAdditionalColorway" type="text" style="width: 100px;" />
                        </td>

                    </tr>

                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" id="chkTesting_Conducted_2" value="Fabric, On Going Bulk / Repeat Orders" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Fabric, On Going Bulk / Repeat Orders
                            </span>
                        </td>

                        <td class="HeadClass">Provide Full Fabric Test Report No.2
                        </td>
                        <td>
                            <input id="txtRepeatOrders" type="text" style="width: 100px;" />
                        </td>

                    </tr>
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" id="chkTesting_Conducted_3" value="Garment, Development (Soma only)" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Garment, Development (Soma only)
                            </span>
                        </td>
                        <td class="HeadClass"></td>
                        <td></td>
                    </tr>
                    <tr>
                        <td colspan="3">
                            <hr>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" id="chkTesting_Conducted_4" value="Garment, Production" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Garment, Production
                            </span>
                        </td>

                        <td class="HeadClass">Provide Full Fabric Test Report No.2
                        </td>
                        <td>
                            <input id="txtGarmentProduction" type="text" style="width: 100px;" />
                        </td>

                    </tr>


                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" id="chkTesting_Conducted_5" value="Garment, Additional Colorway" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Garment, Additional Colorway
                            </span>
                        </td>

                        <td class="HeadClass">Provide Full Garment Test Report No.2
                        </td>
                        <td>
                            <input id="txtGarmentAdditionalColorway" type="text" style="width: 100px;" />
                        </td>

                    </tr>

                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" id="chkTesting_Conducted_6" value="Garment, Outlet Order" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Garment, Outlet Order
                            </span>
                        </td>
                        <td class="HeadClass">Provide Full Fabric Test Report No.2
                        </td>
                        <td>
                            <input id="txtGarmentOutletOrder" type="text" style="width: 100px;" />
                        </td>

                    </tr>

                    <tr>
                        <td colspan="3">
                            <hr>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" id="ChkFabricGarmentTesting" value="Fabric + Garment Testing" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Fabric + Garment Testing
                            </span>
                        </td>
                        <td class="HeadClass" colspan="2" style="text-align: right;">Chico’s Certified Labs only (must provide copy of internal test report)
                        </td>
                        <%--  <td></td>--%>
                    </tr>

                    <tr>

                        <td>
                            <span style="float: left">
                                <input type="checkbox" id="ChkDComExclusive" value="DCom Exclusive" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">DCom Exclusive 
                            </span>
                        </td>

                        <td class="HeadClass" colspan="2">
                            <span style="float: right">
                                <input type="checkbox" id="ChkCertifiedLabPackage_2" value="1" />
                            </span>
                            <span style="float: right; margin-top: 4px; margin-left: 5px;">Certified Lab Package 2
                            </span>
                            <span style="float: right">
                                <input type="checkbox" id="ChkCertifiedLabPackage_1" value="1" />
                            </span>
                            <span style="float: right; margin-top: 4px; margin-left: 5px;">Certified Lab Package 1
                            </span>
                        </td>

                    </tr>

                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" id="ChkRecommendCareInstruction" value="Recommend Care Instruction" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Recommend Care Instruction
                            </span>
                        </td>
                        <td class="HeadClass"></td>
                        <td></td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" id="ChkFullPackageTrimTesting" value="Full Package Trim Testing" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Full Package Trim Testing
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" id="ChkFullPackageLabelTesting" value="Full Package Label Testing" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Full Package Label Testing
                            </span>
                        </td>
                        <td></td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" id="ChkRetestSpecifyTests" value="Retest, Specify Tests" onchange="ChangeControlTopen(this,'txtRetestSpecifyTests');"  />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Retest, Specify Tests
                            </span>
                        </td>
                        <td>
                            <input id="txtRetestSpecifyTests" type="text" style="width: 100px;display:none" />
                        </td>
                        <td>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Report No
                            </span>
                            <span style="float: left">
                                <input id="txtRetestReportNo" type="text" style="width: 100px;" />
                            </span>

                        </td>
                    </tr>

                    <tr>
                        <td colspan="2">
                            <span style="float: left">
                                <input type="checkbox" id="ChkOtherTestsSpecialInstructions" value="Other Tests / Special Instructions"
                                    onchange="ChangeControlTopen(this,'txtOther_Tests_Special_Instruction_Remark');" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Other Tests / Special Instructions
                            </span>
                            <input id="txtOther_Tests_Special_Instruction_Remark" type="text" style="width: 100px;display:none" />

                        </td>

                        <td></td>
                    </tr>

                </table>
            </td>

        </tr>

        <tr class="Class_JILL">
            <td colspan="6">
                <hr>
            </td>
        </tr>
        <tr class="Class_JILL">
            <td colspan="6">
                <b>TEST REQUEST </b>
            </td>
        </tr>
        <tr style="height: 100px" class="Class_JILL">
            <td class="HeadClass" colspan="6">
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" id="ChkTestingRequest_1" value="PHASE I DEVELOPMENT" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">PHASE I DEVELOPMENT  
                            </span>
                        </td>
                        <td colspan="2">
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">PROTOCOL #
                            </span>
                            <span style="float: left">
                                <input type="text" id="txtProtocol1" value="" />
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" id="ChkTestingRequest_2" value="PHASE II PRE-BULK/PHOTO SAMPLE" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">PHASE II PRE-BULK/PHOTO SAMPLE  
                            </span>
                        </td>
                        <td colspan="2">
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">PROTOCOL #
                            </span>
                            <span style="float: left">
                                <input type="text" id="txtProtocol2" value="" />
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" id="ChkTestingRequest_3" value="PHASE III BULK PRODUCTION FABRIC /GARMENT/PRODUCT" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">PHASE III BULK PRODUCTION FABRIC /GARMENT/PRODUCT   
                            </span>
                        </td>
                        <td colspan="2">
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">PROTOCOL #
                            </span>
                            <span style="float: left">
                                <input type="text" id="txtProtocol3" value="" />
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" id="ChkTestingRequest_4" value="FABRIC EVALUATION ONLY" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">FABRIC EVALUATION ONLY 
                            </span>
                        </td>
                        <td colspan="2">
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">PROTOCOL #
                            </span>
                            <span style="float: left">
                                <input type="text" id="txtProtocol4" value="" />
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" id="ChkTestingRequest_5" value="GARMENT ONLY" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">GARMENT ONLY
                            </span>
                        </td>
                        <td colspan="2">
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">PROTOCOL #
                            </span>
                            <span style="float: left">
                                <input type="text" id="txtProtocol5" value="" />
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" id="ChkTestingRequest_6" value="COLOR ONLY" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">COLOR ONLY
                            </span>
                        </td>
                        <td colspan="2"></td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" id="ChkTestingRequest_7" value="RE-TEST- Previous Test No" onchange="ChangeControlTopen(this,'txtProtocol7');"  />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">RE-TEST- Previous Test No
                            </span>
                            <span style="float: left; padding-left: 10px;">
                                <input type="text" id="txtProtocol7" value="" style="display:none" />
                            </span>
                        </td>
                        <td colspan="2"></td>
                    </tr>
                    <tr>
                        <td colspan="3">
                            <span style="float: left">
                                <input type="checkbox" id="ChkTestingRequest_8" value="OTHER" onchange="ChangeControlTopen(this,'txtProtocol8');"  />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">OTHER
                            </span>
                            <span style="float: left; padding-left: 10px; width: 76%;">
                                <input type="text" id="txtProtocol8" style="width: 100%;display:none" value="" />
                            </span>
                        </td>
                    </tr>

                </table>
            </td>
        </tr>

        <tr class="Class_JILL">
            <td colspan="6">
                <hr>
            </td>
        </tr>
        <tr class="Class_JILL">
            <td colspan="6">
                <b>CARE METHOD</b>
            </td>
        </tr>
        <tr style="height: 100px" class="Class_JILL">
            <td class="HeadClass" colspan="6">
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 20%;">
                            <span style="float: left">
                                <input type="checkbox" name="ChkCareMethod" value="MACHINE WASH" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">MACHINE WASH
                            </span>
                        </td>
                        <td style="width: 10%;">
                            <span style="float: left">
                                <input type="checkbox" name="ChkCareMethod" value="WARM" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">WARM
                            </span>
                        </td>
                        <td style="width: 20%;">
                            <span style="float: left">
                                <input type="checkbox" name="ChkCareMethod" value="NORMAL" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">NORMAL
                            </span>
                        </td>
                        <td style="width: 25%;">
                            <span style="float: left">
                                <input type="checkbox" name="ChkCareMethod" value="DO NOT BLEACH" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">DO NOT BLEACH
                            </span>
                        </td>
                        <td style="width: 25%;">
                            <span style="float: left">
                                <input type="checkbox" name="ChkCareMethod" value="TUMBLE DRY MEDIUM" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">TUMBLE DRY MEDIUM
                            </span>
                        </td>

                    </tr>
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkCareMethod" value="HAND WASH" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">HAND WASH
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkCareMethod" value="COLD" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">COLD
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkCareMethod" value="GENTLE" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">GENTLE
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkCareMethod" value="NON-CHLORINE BLEACH" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">NON-CHLORINE BLEACH
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkCareMethod" value="TUMBLE DRY LOW" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">TUMBLE DRY LOW
                            </span>
                        </td>

                    </tr>

                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkCareMethod" value="DRY CLEAN" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">DRY CLEAN
                            </span>
                        </td>
                        <td></td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkCareMethod" value="PERM. PRESS" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">PERM. PRESS
                            </span>
                        </td>
                        <td></td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkCareMethod" value="LINE DRY" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">LINE DRY
                            </span>
                        </td>

                    </tr>

                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkCareMethod" value="TURN GARMENT INSIDE OUT" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">TURN GARMENT INSIDE OUT
                            </span>
                        </td>
                        <td></td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkCareMethod" value="DO NOT TWIST OR WRING" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">DO NOT TWIST OR WRING
                            </span>
                        </td>
                        <td></td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkCareMethod" value="RESHAPE, LAY FLAT TO DRY" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">RESHAPE, LAY FLAT TO DRY
                            </span>
                        </td>

                    </tr>
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkCareMethod" value="WARM IRON" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">WARM IRON
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkCareMethod" value="COOL IRON" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">COOL IRON
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkCareMethod" value="ON REVERSE" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">ON REVERSE
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkCareMethod" value="DO NOT IRON DECORATION OR TRIM" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">DO NOT IRON DECORATION OR TRIM
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkCareMethod" value="PROFESSIONAL LEATHER CLEAN" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">PROFESSIONAL LEATHER CLEAN
                            </span>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>

    </table>

    <div id="DVOpenDialog" style="width: auto; min-height: 0px; height: 328px; display: none;" class="ui-dialog-content ui-widget-content" scrolltop="0" scrollleft="0">
        <table width="100%">
            <tbody>
                <tr>
                    <td>
                        <span class="HeadStyle">Search Request#</span> &nbsp;
                        <input type="text" id="TxtSearchReqEdit" placeholder="Search Req# here" class="textNormal" />
                        or
                        <span class="HeadStyle">Search Style#</span> &nbsp;
                        <input type="text" id="TxtSearchReqStyle" placeholder="Search Style# here" class="textNormal" />
                        <input type="button" id="BtnSearch" value="Search" class="btnNew" />
                    </td>
                    <td align="right">
                        <input type="button" id="BtnShow" value="Show" class="btnNew">
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <hr style="border: none; height: 1px; background-color: gray">
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <table id="TblTReqOpen"></table>
                    </td>
                </tr>
            </tbody>
        </table>
    </div>

</asp:Content>

