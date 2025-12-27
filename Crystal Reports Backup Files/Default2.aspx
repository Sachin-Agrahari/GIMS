<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Entry_TestingReport_Default2" CodeBehind="Default2.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

      
    <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />


    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js" type="text/jscript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js" type="text/jscript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js" type="text/jscript"></script>
    <script src="/JS/TestingRequest_Js/TestingRequest2.js" type="text/jscript"></script>

    <style type="text/css">
        input {
            display: inline-block;
            height: 20px;
            padding: 4px 6px;
            margin-bottom: 9px;
            font-size: 14px;
            line-height: 20px;
            color: #555;
        }

        .auto-style1 {
            height: 33px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input id="HCompCode" type="hidden" />
    <input id="HLoginName" type="hidden" />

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

        <tr style="height: 10px">
            <td class="HeadClass">IS THIS ORDER FOR A & F OUTLET?</td>
            <td colspan="2">
                <label>
                    <input type="radio" name="ChkAandFOutlet" value="1" style="height: 10px;">
                    Yes
                </label>

                <label>
                    <input type="radio" name="ChkAandFOutlet" value="0" checked="checked" style="height: 10px;">
                    No         
                </label>

            </td>


            <td class="HeadClass">ANF or HCo US Test or Web Ex Order Only?</td>
            <td colspan="2">
                <label>
                    <input type="radio" name="ChkANF_or_HCo_US_Test_or_Web_Ex_Order" value="1" style="height: 10px;">
                    Yes
                </label>

                <label>
                    <input type="radio" name="ChkANF_or_HCo_US_Test_or_Web_Ex_Order" value="0" checked="checked" style="height: 10px;">
                    No         
                </label>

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
            <td class="HeadClass">SUPPLIER</td>
            <td>:</td>
            <td>
                <input id="txtSupplier" type="text" />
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

        <tr style="height: 10px" class="Class_JILL Class_JCREW">
            <td class="HeadClass">VENDOR MOBILE</td>
            <td>:
            </td>
            <td>
                <input id="txtVendor_Mobile" type="text" /></td>
            <td class="HeadClass">VENDOR FAX</td>
            <td>:</td>
            <td>
                <input id="txtVendor_Fax" type="text" /></td>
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

        <tr style="height: 10px" class="Class_JILL Class_JCREW">
            <td class="HeadClass">SAMPLE DESCRIPTION <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtSampleDescription" type="text" />
            </td>
            <td class="HeadClass"></td>
            <td></td>
            <td></td>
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
        <tr class="Class_Chico">
            <td class="HeadClass" colspan="6">
                <table style="width: 100%">
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkEndUse" value="GRAPHICS" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">GRAPHICS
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
                                <input type="checkbox" name="ChkEndUse" value="Swim" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">SWIM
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
                                <input type="checkbox" name="ChkEndUse" value="DressSkirt" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">DRESS/SKIRT
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkEndUse" value="Shirts" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">SHIRTS
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkEndUse" value="Boxers" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">BOXERS
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkEndUse" value="Sleep" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">SLEEP
                            </span>
                        </td>

                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkEndUse" value="Woven Bottom" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">WOVEN BOTTOM
                            </span>
                        </td>

                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkEndUse" value="Woven Top" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">WOVEN TOP
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkEndUse" value="Knit BottomTop" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">KNIT BOTTOM/TOP
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkEndUse" value="Accessory" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">ACCESSORY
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
        <tr class="Class_Chico">
            <td class="HeadClass" colspan="6">
                <table style="width: 100%">
                    <tr>
                        <td>
                            <span style="float: left; margin-top: 4px; margin-left: 5px; width: 100px; font-weight: bold;">COLOR
                            </span>
                        </td>
                        <td>
                            <input type="text" id="txtColor1" value="" placeholder="Color 1" style="width: 100px;" />
                        </td>
                        <td>
                            <input type="text" id="txtColor2" value="" placeholder="Color 2" style="width: 100px;" />
                        </td>
                        <td>
                            <input type="text" id="txtColor3" value="" placeholder="Color 3" style="width: 100px;" />
                        </td>
                        <td>
                            <input type="text" id="txtColor4" value="" placeholder="Color 4" style="width: 100px;" />
                        </td>
                        <td>
                            <input type="text" id="txtColor5" value="" placeholder="Color 5" style="width: 100px;" />
                        </td>
                        <td>
                            <input type="text" id="txtColor6" value="" placeholder="Color 6" style="width: 100px;" />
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
        <tr class="Class_Chico">
            <td class="HeadClass" colspan="6">
                <table style="width: 100%">
                    <tr>
                        <td>
                            <span style="float: left; margin-top: 4px; margin-left: 5px; width: 180px; font-weight: bold;">Fabric Finishing
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkFabricFinishing" value="Fabric Spray Wash" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">FABRIC SPRAY WASH
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkFabricFinishing" value="Piled# Face" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">PILED# FACE
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkFabricFinishing" value="Piled# Back" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">PILED# BACK
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkFabricFinishing" value="Coated Fabric" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">COATED FABRIC
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkFabricFinishing" value="Printed Fabric" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">PRINTED FABRIC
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

        <tr class="Class_Chico">
            <td class="HeadClass" colspan="6">
                <table style="width: 100%">
                    <tr>
                        <td>
                            <span style="float: left; margin-top: 4px; margin-left: 5px; width: 100px; font-weight: bold;">Fabric Dyed
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkFabricDyed" value="Piece Dyed" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">PIECE DYED 
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkFabricDyed" value="Yarn Dyed" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">YARN DYED
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkFabricDyed" value="Top Dyed" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Top Dyed
                            </span>
                        </td>
                        <td></td>
                        <td></td>
                    </tr>

                    <tr>
                        <td colspan="6">
                            <hr />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <span style="float: left; margin-top: 4px; margin-left: 5px; width: 100px; font-weight: bold;">Dye Type
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkDyeType" value="Acid" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">ACID
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkDyeType" value="Disperse" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">DISPERSE
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkDyeType" value="Indigo" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">INDIGO 
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkDyeType" value="Pigment" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">PIGMENT 
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkDyeType" value="Reactive" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">REACTIVE 
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkDyeType" value="Sulphur" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">SULPHUR
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkDyeType" value="Vat" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">VAT
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkDyeType" value="Other" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">OTHER 
                            </span>
                        </td>
                        <td colspan="2">
                            <input id="txtDyeTypeOther" type="text" />
                        </td>
                    </tr>

                    <tr>
                        <td colspan="6">
                            <hr />
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left; margin-top: 4px; margin-left: 5px; width: 100px; font-weight: bold;">Claims
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkClaims" value="Recycled" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">RECYCLED
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkClaims" value="Water Proof" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">WATER PROOF
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkClaims" value="Water Repellent" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">WATER REPELLENT 
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkClaims" value="Water Resistant" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">WATER RESISTANT 
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkClaims" value="Wind Resistant" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">WIND RESISTANT 
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td></td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkClaims" value="OTHER" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">OTHER
                            </span>
                        </td>
                        <td colspan="2">
                            <input id="txtClaimsOther" type="text" />

                        </td>

                        <td></td>
                        <td></td>
                    </tr>

                    <tr>
                        <td colspan="6">
                            <hr />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <span style="float: left; margin-top: 4px; margin-left: 5px; width: 120px; font-weight: bold;">Garment Finishing
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkGarmentFinishing" value="Washed" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Washed
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkGarmentFinishing" value="Non-Washed" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Non-Washed
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkGarmentFinishing" value="Garment Burnout" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Garment Burnout
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkGarmentFinishing" value="Garment Dyed" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Garment Dyed
                            </span>
                        </td>
                        <td></td>
                    </tr>

                    <tr>
                        <td colspan="6">
                            <hr />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <span style="float: left; margin-top: 4px; margin-left: 5px; width: 185px; font-weight: bold;">Panel/Surface Print Technique
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkPanelSurface" value="Discharge" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">DISCHARGE
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkPanelSurface" value="Foil" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">FOIL
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkPanelSurface" value="Flock" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">FLOCK
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkPanelSurface" value="GLITTER" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">GLITTER
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkPanelSurface" value="High Density" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">HIGH DENSITY
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td></td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkPanelSurface" value="Metallic" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">METALLIC
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkPanelSurface" value="Plastisol" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">PLASTISOL
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkPanelSurface" value="Sublimation" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">SUBLIMATION 
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkPanelSurface" value="Water Base" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">WATER BASE
                            </span>
                        </td>
                        <td></td>
                    </tr>

                    <tr>
                        <td></td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkPanelSurface" value="Other" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Other
                            </span>
                        </td>
                        <td colspan="2">
                            <input id="txtPanelSurfaceOther" type="text" />
                        </td>

                        <td></td>
                        <td></td>
                    </tr>


                </table>
            </td>
        </tr>

        <tr class="Class_Chico Class_Chico Class_JCREW">
            <td colspan="6">
                <hr>
            </td>
        </tr>
        <tr style="height: 10px" class="">
            <td class="HeadClass">MAIN FABRIC/MATERIAL CODE</td>
            <td>:</td>
            <td>
                <input id="txtMaterial_Code" type="text" />
            </td>
            <td class="HeadClass">TECH PACK</td>
            <td>:</td>
            <td>
                <input id="txtTech_Pack" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="">
            <td class="HeadClass">OTHER FABRIC/MATERIAL CODE</td>
            <td>:</td>
            <td>
                <input id="txtOther_Fabric" type="text" />
            </td>
            <td class="HeadClass">KEY ITEM (KI)#</td>
            <td>:</td>
            <td>
                <input id="txtKey_Item" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="">
            <td class="HeadClass">COUNTRY OF ORIGIN</td>
            <td>:</td>
            <td>
                <input id="txtCountry_of_origin" type="text" />
            </td>
            <td class="HeadClass">DEPARTMENT #</td>
            <td>:</td>
            <td>
                <input id="txtDepartment" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="">
            <td class="HeadClass">FIBER CONTENT</td>
            <td>:</td>
            <td>
                <input id="txtFiber_Content" type="text" />
            </td>
            <td class="HeadClass">FABRIC CONSTRUCTION / FABRIC TYPE*</td>
            <td>:</td>
            <td>
                <input id="txtFabricType" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="">
            <td class="HeadClass">MATERIAL WEIGHT*</td>
            <td>:</td>
            <td>
                <input id="txtMaterial_Weight" type="text" />
            </td>
            <td class="HeadClass">FABRIC WIDTH* </td>
            <td>:</td>
            <td>
                <input id="txtFabric_Width" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="">
            <td class="HeadClass">YARN SIZE*</td>
            <td>:</td>
            <td>
                <input id="txtYarn_Size" type="text" />
            </td>
            <td class="HeadClass"># OF GARMENTS </td>
            <td>:</td>
            <td>
                <input id="txtGarments" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="">
            <td class="HeadClass">LAX LABEL ATTACHED?</td>
            <td>:</td>
            <td>
                <span style="float: left">
                    <input type="radio" name="ChkLAXLabel" value="1" />
                </span>
                <span style="float: left; margin-top: 4px; margin-left: 5px;">Yes
                </span>

                <span style="float: left">
                    <input type="radio" name="ChkLAXLabel" value="0" checked="checked" />
                </span>
                <span style="float: left; margin-top: 4px; margin-left: 5px;">No
                </span>

            </td>
            <td class="HeadClass">SEASON</td>
            <td>:</td>
            <td>
                <input id="txtSeason" type="text" disabled="disabled" />
            </td>


        </tr>

        <tr>
            <td colspan="6">
                <hr>
            </td>
        </tr>
        <tr>
            <td colspan="6">
                <b>TEST REQUIRED*: (PLEASE TICK APPROPRIATE BOXES)</b>
            </td>
        </tr>

        <tr>
            <td colspan="6">

                <table style="width: 100%;">
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="TESTREQUIRED1" value="DevelopmentSample Yardage" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Development/Sample Yardage (individual tests allowed)
                            </span>
                        </td>
                        <td colspan="2">
                            <span style="float: left">
                                <input type="checkbox" name="TESTREQUIRED2" value="Garment Full Test Package" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Garment Full Test Package 
                            </span>
                        </td>

                    </tr>
                    <tr>
                        <td>
                            <span style="float: left;">
                                <input type="checkbox" name="TESTREQUIRED1" value="Fabric Full Test Package" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Fabric Full Test Package 
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="TESTREQUIRED2" value="Woven" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Woven        
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="TESTREQUIRED2" value="Sweater" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Sweater 
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td class="auto-style1">
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="TESTREQUIRED1" value="Woven" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Woven
                            </span>
                        </td>
                        <td class="auto-style1">
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="TESTREQUIRED2" value="Knit" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Knit        
                            </span>
                        </td>
                        <td class="auto-style1">
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="TESTREQUIRED2" value="LeatherFaux Leather Suede" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Leather/Faux Leather Suede 
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="TESTREQUIRED1" value="Knit" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Knit
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="TESTREQUIRED2" value="Denim" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Denim        
                            </span>
                        </td>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="TESTREQUIRED2" value="Accessory" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Accessory 
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="TESTREQUIRED1" value="Rigid Denim" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Rigid Denim
                            </span>
                        </td>
                        <td colspan="2">
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">(Full Fabric Test Report #: 
                                <input id="txtTestingRequired_FullFabric" type="text" />
                                )
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left; padding-left: 20px;">
                                <input type="checkbox" name="TESTREQUIRED1" value="Fabric Additional Colorway Package" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Fabric Additional Colorway Package
                            </span>
                        </td>
                        <td colspan="2">
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">(Add Color Test Report #s: 
                                <input id="txtTestingRequired_AddColor" type="text" />
                                )
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td>

                            <span style="float: left; margin-top: 4px; margin-left: 5px;">(Full Fabric Test Report #: 
                                <input id="txtTestingRequired_Additional_FullFabric" type="text" />
                                )
                            </span>

                        </td>
                        <td colspan="2">
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">(Lining Test Report #s: 
                                <input id="txtTestingRequired_Lining_Test" type="text" />
                                )
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td>

                            <span style="float: left; margin-top: 4px; margin-left: 5px;">(Add Color Test Report #s: 
                                <input id="txtTestingRequired_Additional_AddColor" type="text" />
                                )
                            </span>

                        </td>
                        <td colspan="2">
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">((Trim Test Report #: 
                                <input id="txtTestingRequired_Trim_Test" type="text" />
                                )
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left;">
                                <input type="checkbox" name="TESTREQUIRED1" value="Sweater Knitting Yarn Full Test Package" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Sweater Knitting Yarn Full Test Package
                            </span>
                        </td>
                        <td colspan="2">
                            <span style="float: left;">
                                <input type="checkbox" name="TESTREQUIRED2" value="Garment Additional Colorway Package" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Garment Additional Colorway Package
                            </span>
                        </td>

                    </tr>
                    <tr>
                        <td></td>
                        <td colspan="2">
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">(Full Garment Test Report  #.:  
                                <input id="txtTestingFull_Garment_Test_Report" type="text" />
                                )
                            </span>
                        </td>

                    </tr>
                    <tr>
                        <td></td>
                        <td colspan="2">
                            <span style="float: left;">
                                <input type="checkbox" name="TESTREQUIRED2" value="Submit with full package" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Submit with full package 
                            </span>
                        </td>

                    </tr>

                    <tr>
                        <td>
                            <span style="float: left;">
                                <input type="checkbox" name="TESTREQUIRED1" value="Sweater Knitting Yarn Additional Colorway Package" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Sweater Knitting Yarn Additional Colorway Package
                            </span>
                        </td>
                        <td colspan="2">
                            <span style="float: left;">
                                <input type="checkbox" name="TESTREQUIRED2" value="Garment Trim Test Package" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Garment Trim Test Package
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td>

                            <span style="float: left; margin-top: 4px; margin-left: 5px;">(Full Yarn Test Report #: 
                                <input id="txtTestingFull_Yarn_Test_Report" type="text" />
                                )
                            </span>

                        </td>
                        <td colspan="2">
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Please specify: 
                                <input id="txtTesting_Please_specify" type="text" />

                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td>

                            <span style="float: left; margin-top: 4px; margin-left: 5px;">(Add Color Test Report #s: 
                                <input id="txtTestingAdd_Color_Test_Report" type="text" />
                                )
                            </span>

                        </td>
                        <td colspan="2"></td>
                    </tr>


                    <tr>
                        <td>
                            <span style="float: left;">
                                <input type="checkbox" name="TESTREQUIRED1" value="Male Denim Regulatory Garment Package" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Male Denim Regulatory Garment Package
                            </span>
                        </td>
                        <td colspan="2">
                            <span style="float: left;">
                                <input type="checkbox" name="TESTREQUIRED2" value="Regulatory Only" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Regulatory Only **
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td>

                            <span style="float: left; margin-top: 4px; margin-left: 5px;">(Full Fabric Test Report #:  
                                <input id="txtTestingFull_Fabric_Test_Report" type="text" />
                                )
                            </span>

                        </td>
                        <td colspan="2">
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">**Must attach written approval from A&F for Regulatory Only
                                
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left;">
                                <input type="checkbox" name="TESTREQUIRED1" value="Retest" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Retest
                            </span>
                        </td>
                        <td colspan="2">
                            <span style="float: left;">
                                <input type="checkbox" name="TESTREQUIRED2" value="Individual Tests" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Individual Tests (Need A&F QA Approval / For Development)
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td>

                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Please specify: 
                                <input id="txtTesting_Retest_Please_specify" type="text" />
                            </span>

                        </td>
                        <td colspan="2">
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Please specify: 
                                <input id="txtTesting_Individual_Tests_Please_specify" type="text" />
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td>

                            <span style="float: left; margin-top: 4px; margin-left: 5px;">(Previous Test Report no. (only fill in one report no.):
                                <input id="txtTesting_Previous_Test_Report_no" type="text" />
                                )
                            </span>

                        </td>
                        <td colspan="2">
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">FPU
                                <input id="txtTesting_FPU" type="text" />
                            </span>

                        </td>
                    </tr>
                    <tr>
                        <td>

                            <span style="float: left; margin-top: 4px; margin-left: 5px;">(Other Previous Fail Test Report no.:
                                <input id="txtTesting_Other_Previous_Fail_Test_Report_no" type="text" />
                                )
                            </span>

                        </td>
                        <td colspan="2">

                            <span style="float: left; margin-top: 4px; margin-left: 5px;">GPU
                                <input id="txtTesting_GPU" type="text" />
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3">
                            <hr />
                        </td>

                    </tr>
                    <tr>
                        <td colspan="3">

                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Comments/ Special Instructions:
                                <input id="txtTesting_Comments_Special_Instructions" type="text" style="width: 800px;" />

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

