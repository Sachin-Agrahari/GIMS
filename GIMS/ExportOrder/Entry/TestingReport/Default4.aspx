<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Entry_TestingReport_Default4" Codebehind="Default4.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.lob.js"></script>
    <script src="../../../JS/TestingRequest_Js/TestingRequest4.js"></script>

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

        .auto-style1 {
            height: 33px;
        }

        .auto-style2 {
            color: #0000FF;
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
            <td class="HeadClass">SEASON </td>
            <td>:</td>
            <td>
                <input id="txtSeason" type="text" disabled="disabled" />
            </td>

            <td class="HeadClass">&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>

        <tr class="Class_Chico">
            <td colspan="6">
                <hr>
            </td>
        </tr>


        <tr class="Class_Chico">
            <td colspan="6">
                <b>MANUFACTURE INFORMATION </b>
            </td>
        </tr>


        <tr style="height: 10px" class="Class_Chico Class_JCREW">
            <td class="HeadClass">NAME <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtSupplierName" type="text" />
            </td>
            <td class="HeadClass">EMAIL ADDRESS</td>
            <td>:</td>
            <td>
                <input id="txtSubmitter_Email" type="text" />
            </td>
        </tr>
        <tr style="height: 10px" class="Class_Chico Class_JCREW">
            <td class="HeadClass">ADDRESS <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtSupplier_Address" type="text" />
            </td>
            <td class="HeadClass">PHONE</td>
            <td>:</td>
            <td>
                <input id="txtSubmitter_PHONE" type="text" />
            </td>
        </tr>
        <tr style="height: 10px" class="Class_Chico Class_JCREW">
            <td class="HeadClass">COUNTRY <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtSubmitter_Country" type="text" />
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

        <tr>
            <td>
                <b>VENDOR INFORMATION</b>
            </td>
            <td colspan="2">
                <span style="float: left">
                    <input type="checkbox" name="ChkVendor_Information" value="Belk International" />
                </span>
                <span style="float: left; margin-top: 4px; margin-left: 5px;">Belk International
                </span>
            </td>
            <td>
                <span style="float: left">
                    <input type="checkbox" name="ChkVendor_Information" value="Direct" />
                </span>
                <span style="float: left; margin-top: 4px; margin-left: 5px;">Direct
                </span>
            </td>
            <td colspan="2">
                <span style="float: left">
                    <input type="checkbox" name="ChkVendor_Information" value="Domestic" />
                </span>
                <span style="float: left; margin-top: 4px; margin-left: 5px;">Domestic
                </span>
            </td>
        </tr>

        <tr style="height: 10px" class="Class_Chico Class_Chico Class_JCREW">
            <td class="HeadClass">VENDOR NAME <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtVendor_Name" type="text" />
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
            <td class="HeadClass">VENDOR COUNTRY <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtVendor_Country" type="text" />
            </td>
            <td class="HeadClass"></td>
            <td></td>
            <td></td>
        </tr>

        <tr>
            <td>
                <input type="checkbox" id="ChkAgent" value="Agent" />
                <b>AGENT</b>
            </td>
            <td colspan="2">
                <span style="float: left">
                    <input type="checkbox" id="ChkIMPORTEROFRECORD" value="IMPORTER OF RECORD" />
                </span>
                <span style="float: left; margin-top: 4px; margin-left: 5px;">IMPORTER OF RECORD
                </span>
            </td>
            <td></td>
            <td colspan="2"></td>
        </tr>


        <tr style="height: 10px">
            <td class="HeadClass">AGENT NAME <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtAgent_Name" type="text" />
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
            <td class="HeadClass">AGENT COUNTRY <span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtAgent_Country" type="text" />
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
            <td class="HeadClass" colspan="6">
                <table style="width: 100%">
                    <tr>
                        <td>
                            <span style="float: left; margin-top: 4px; margin-left: 5px; width: 180px; font-weight: bold;">Bill Invoice To
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkBill_Invoice_To" value="Trim Supplier" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Manufacturer   
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkBill_Invoice_To" value="Vendor" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Vendor
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkBill_Invoice_To" value="Agent" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Agent
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkBill_Invoice_To" value="Importer of Record" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Importer of Record
                            </span>
                        </td>
                        <td></td>
                    </tr>

                    <%--      <tr>
                        <td>
                            <span style="float: left; margin-top: 4px; margin-left: 5px; font-weight: bold;">Testing for Nominated Trim Supplier Program
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="radio" name="rdTestingforNominated" value="1" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Yes
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="radio" name="rdTestingforNominated" value="0" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">No
                            </span>
                        </td>
                        <td></td>
                        <td></td>
                        <td></td>
                    </tr>--%>
                </table>
            </td>
        </tr>

        <tr class="Class_JCREW">
            <td colspan="6">
                <hr>
            </td>
        </tr>

        <tr>
            <td colspan="6">
                <b>TEST PACKAGE REQUIRED</b>
            </td>
        </tr>

        <tr class="Class_Chico">
            <td class="HeadClass" colspan="6">
                <table style="width: 100%">
                    <tr>
                        <td>
                            <span style="float: left; margin-top: 4px; margin-left: 5px; width: 155px; font-weight: bold;">Specification/Protocol No.
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSpecification" value="BSS-001:Knits" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">BSS-001:Knits           
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSpecification" value="BSS-002:Sweaters" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">BSS-002:Sweaters             
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSpecification" value="BSS-003:Wovens" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">BSS-003:Wovens           
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSpecification" value="BSS-004:DenimChambray" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">BSS-004:Denim/Chambray             

                            </span>
                        </td>

                    </tr>

                    <tr>
                        <td></td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSpecification" value="BSS-006:LeatherSuede" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">BSS-006: Leather /Suede            

                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSpecification" value="BSS-007:Lining" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">BSS-007:Lining
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSpecification" value="BSS-008:Cold Weather Accessories" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">BSS-008:Cold Weather Accessories          

                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSpecification" value="BSS-009:Textile BeltsScarves" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">BSS-009:Textile Belts/Scarves           

                            </span>
                        </td>

                    </tr>

                    <tr>
                        <td></td>
                        <td></td>
                        <td></td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSpecification" value="BSS-005:Outerwear" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">BSS-005:Outerwear             
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSpecification" value="BSS-010:High Performance Claims" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">BSS-010:High Performance Claims           

                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="5">
                            <hr />
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left; margin-top: 4px; margin-left: 5px; width: 180px; font-weight: bold;">Sample Type: 
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSampleType" value="Piecegoods" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Piecegoods</span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSampleType" value="Lining" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Lining
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSampleType" value="GarmentProduct" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Garment/Product 
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSampleType" value="Textile Trim" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Textile Trim
                            </span>
                        </td>

                    </tr>
                    <tr>
                        <td colspan="5">
                            <hr />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <span style="float: left; margin-top: 4px; margin-left: 5px; width: 100px; font-weight: bold;">Test Type
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkTestType" value="Initial Basic Pkg" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Initial Basic Pkg
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkTestType" value="Additional Colorway Pkg" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Additional Colorway Pkg
                            </span>
                        </td>

                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkTestType" value="Additional Design Pkg" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Additional Design Pkg
                            </span>
                        </td>

                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkTestType" value="Color & Fabric Block Gmt Pkg" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Color & Fabric Block Gmt Pkg
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td colspan="2">
                            <span style="float: left">
                                <input type="checkbox" name="ChkTestType" value="Retest" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;" class="auto-style2">Retest – Provide Corrective Action Plan in the next page. 
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkTestType" value="Other" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Other
                            </span>
                        </td>

                        <td colspan="2">
                            <input type="text" id="txtTestTypeOther" />
                        </td>
                    </tr>

                    <tr>
                        <td style="font-weight: bold;" colspan="2">Reference Original/Previous Test Rpt. No.
                        </td>
                        <td colspan="4">(Fabric/Garment etc.):  
                            <input type="text" id="txtReferenceOriginal" />
                        </td>
                    </tr>

                    <tr>
                        <td colspan="5">
                            <hr />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="5">
                            <b>SAMPLE INFORMATION (select ALL that apply)</b>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="5">
                            <table style="width: 100%;">
                                <tr>
                                    <td>
                                        <span style="float: left; margin-top: 4px; margin-left: 5px; width: 100px; font-weight: bold;">Testing Stage:
                                        </span>
                                    </td>
                                    <td>
                                        <span style="float: left">
                                            <input type="checkbox" name="ChkSizeGroup" value="Pre-test" />
                                        </span>
                                        <span style="float: left; margin-top: 4px; margin-left: 5px;">Pre-test   
                                        </span>
                                    </td>
                                    <td>
                                        <span style="float: left">
                                            <input type="checkbox" name="ChkSizeGroup" value="Production" />
                                        </span>
                                        <span style="float: left; margin-top: 4px; margin-left: 5px;">Production 
                                        </span>
                                    </td>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="5">
                            <hr />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="5">
                            <table style="width: 100%;">
                                <tr>
                                    <td>
                                        <span style="float: left; margin-top: 4px; margin-left: 5px; width: 100px; font-weight: bold;">Size Group
                                        </span>
                                    </td>
                                    <td>
                                        <span style="float: left">
                                            <input type="checkbox" name="ChkSizeGroup" value="Women’s" />
                                        </span>
                                        <span style="float: left; margin-top: 4px; margin-left: 5px;">Women’s
                                        </span>
                                    </td>
                                    <td>
                                        <span style="float: left">
                                            <input type="checkbox" name="ChkSizeGroup" value="Men’s" />
                                        </span>
                                        <span style="float: left; margin-top: 4px; margin-left: 5px;">Men’s 
                                        </span>
                                    </td>
                                    <td>
                                        <span style="float: left">
                                            <input type="checkbox" name="ChkSizeGroup" value="Children (size 0-4T)" />
                                        </span>
                                        <span style="float: left; margin-top: 4px; margin-left: 5px;">Children (size 0-4T)
                                        </span>
                                    </td>
                                    <td>
                                        <span style="float: left">
                                            <input type="checkbox" name="ChkSizeGroup" value="Children (size 4-6x)" />
                                        </span>
                                        <span style="float: left; margin-top: 4px; margin-left: 5px;">Children (size 4-6x)
                                        </span>
                                    </td>
                                    <td>
                                        <span style="float: left">
                                            <input type="checkbox" name="ChkSizeGroup" value="Children (size 7-20)" />
                                        </span>
                                        <span style="float: left; margin-top: 4px; margin-left: 5px;">Children (size 7-20)
                                        </span>
                                    </td>
                                    <td>
                                        <span style="float: left">
                                            <input type="checkbox" name="ChkSizeGroup" value="Intimates" />
                                        </span>
                                        <span style="float: left; margin-top: 4px; margin-left: 5px;">Intimates
                                        </span>
                                    </td>
                                    <td>
                                        <span style="float: left">
                                            <input type="checkbox" name="ChkSizeGroup" value="ALL" />
                                        </span>
                                        <span style="float: left; margin-top: 4px; margin-left: 5px;">ALL
                                        </span>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="5">
                            <hr />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="5">
                            <table style="width: 100%;">
                                <tr>
                                    <td>
                                        <span style="float: left; margin-top: 4px; margin-left: 5px; width: 100px; font-weight: bold;">Garment/Product Category:
                                        </span>
                                    </td>
                                    <td>
                                        <span style="float: left">
                                            <input type="checkbox" name="ChkGarmentProductCategory" value="Basic Apparel" />
                                        </span>
                                        <span style="float: left; margin-top: 4px; margin-left: 5px;">Basic Apparel
                                        </span>
                                    </td>
                                    <td>
                                        <span style="float: left">
                                            <input type="checkbox" name="ChkGarmentProductCategory" value="Activewear" />
                                        </span>
                                        <span style="float: left; margin-top: 4px; margin-left: 5px;">Activewear 
                                        </span>
                                    </td>
                                    <td>
                                        <span style="float: left">
                                            <input type="checkbox" name="ChkGarmentProductCategory" value="Outerwear" />
                                        </span>
                                        <span style="float: left; margin-top: 4px; margin-left: 5px;">Outerwear
                                        </span>
                                    </td>
                                    <td>
                                        <span style="float: left">
                                            <input type="checkbox" name="ChkGarmentProductCategory" value="Swimwear" />
                                        </span>
                                        <span style="float: left; margin-top: 4px; margin-left: 5px;">Swimwear
                                        </span>
                                    </td>

                                    <td>
                                        <span style="float: left">
                                            <input type="checkbox" name="ChkGarmentProductCategory" value="Intimates" />
                                        </span>
                                        <span style="float: left; margin-top: 4px; margin-left: 5px;">Intimates
                                        </span>
                                    </td>
                                    <td>
                                        <span style="float: left">
                                            <input type="checkbox" name="ChkGarmentProductCategory" value="Textile Accessories" />
                                        </span>
                                        <span style="float: left; margin-top: 4px; margin-left: 5px;">Textile Accessories
                                        </span>
                                    </td>
                                    <td></td>
                                </tr>


                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="5">
                            <table style="width: 100%;">
                                <tr>
                                    <td>
                                        <span style="float: left; margin-top: 4px; margin-left: 5px; font-weight: bold;">Secondary Style(s) :
                                        </span>
                                    </td>
                                    <td>
                                        <span style="float: left">
                                            <input type="text" id="txtSecondaryStyle" name="StyleType" />
                                        </span>

                                    </td>
                                    <td></td>
                                    <td>
                                        <span style="float: left">Colors Submitted:                                          
                                        </span>
                                    </td>
                                    <td>
                                        <span style="float: left">
                                            <input type="text" id="txtColors_Submitted" name="StyleType" />
                                        </span>
                                    </td>

                                </tr>
                                <tr>
                                    <td>
                                        <span style="float: left; margin-top: 4px; margin-left: 5px;">Dept. No.:
                                        </span>
                                    </td>
                                    <td>
                                        <span style="float: left">
                                            <input type="text" id="txtDeptNo" name="StyleType" />
                                        </span>
                                    </td>
                                    <td></td>

                                    <td>
                                        <span style="float: left; margin-top: 4px; margin-left: 5px;">Country of Origin :
                                        </span>
                                    </td>
                                    <td>
                                        <span style="float: left">
                                            <input type="text" id="txtCountryofOrigin" name="StyleType" />
                                        </span>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <span style="float: left; margin-top: 4px; margin-left: 5px; width: 100px;">Sourcing Manager:
                                        </span>
                                    </td>
                                    <td>
                                        <span style="float: left">
                                            <input type="text" id="TxtSourcingManager" name="StyleType" />
                                        </span>
                                    </td>
                                    <td></td>
                                    <td>
                                        <span style="float: left; margin-top: 4px; margin-left: 5px; width: 200px;">Brand Manager:
                                        </span>
                                    </td>
                                    <td>
                                        <span style="float: left">
                                            <input type="text" id="TxtBrandManager" name="StyleType" />
                                        </span>

                                    </td>




                                </tr>
                                <tr>
                                    <td>
                                        <span style="float: left; margin-top: 4px; margin-left: 5px; width: 100px;">Sample Description:
                                        </span>
                                    </td>
                                    <td>
                                        <span style="float: left">
                                            <input type="text" id="txtStyleDescription" name="StyleType" />
                                        </span>
                                    </td>

                                    <td></td>
                                    <td>
                                        <span style="float: left; margin-top: 4px; margin-left: 5px; width: 200px;">End Use:
                                        </span>
                                    </td>
                                    <td>
                                        <span style="float: left">
                                            <input type="text" id="TxtEndUse" name="StyleType" />
                                        </span>

                                    </td>


                                </tr>
                                <tr>

                                    <td>
                                        <span style="float: left; margin-top: 4px; margin-left: 5px; width: 200px;">Date of Manufacture: :
                                        </span>
                                    </td>
                                    <td>
                                        <span style="float: left">
                                            <input type="text" id="TxtDateofManufacture" name="StyleType" />
                                        </span>

                                    </td>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td colspan="6" style="border: 1px solid gray; width: 100%">
                <table style="width: 100%">
                    <tr>
                        <td colspan="3">


                            <table>
                                <tr>
                                    <td colspan="2">
                                        <span style="font-weight: bold">Primary Fabric Details</span>
                                    </td>
                                </tr>
                                <tr>
                                    <td>Fiber Content: </td>

                                    <td>
                                        <input type="text" id="txtFiberContent" name="TxtPrimaryFabricDetails" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Fabrication (knit/woven etc.):
                                    </td>
                                    <td>
                                        <input type="text" id="TxtPrimaryFabricationknitwovenetc" name="TxtPrimaryFabricDetails" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Fabric Type (1x1 Rib/jersey etc.):</td>
                                    <td>
                                        <input type="text" id="TxtPrimaryFabricType" name="TxtPrimaryFabricType" /></td>
                                </tr>
                                <tr>
                                    <td>Weight (g/m² or oz / yd2):   
                                    </td>
                                    <td>
                                        <input type="text" id="TxtPrimaryWeightgmorozyd2" name="TxtPrimaryFabricDetails" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Construction (EPI x PPI or WPI x CPI):     
                                    </td>
                                    <td>
                                        <input type="text" id="TxtPrimaryConstructionEPIPPIorWPICPI" name="TxtPrimaryFabricDetails" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Material/Article No.: 
                                    </td>
                                    <td>
                                        <input type="text" id="TxtPrimaryMaterialArticleNo" name="TxtPrimaryFabricDetails" />
                                    </td>
                                </tr>

                                <tr>
                                    <td colspan="2">
                                        <span style="font-weight: bold">Lining Fiber Content (if applicable):</span>
                                    </td>
                                </tr>
                                <tr>
                                    <td>Fabrication (knit/woven etc.):     
                                    </td>
                                    <td>
                                        <input type="text" id="TxtLiningFiberFabricationknitwovenetc" name="TxtLiningFiberContent" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Fabric Type (1x1 Rib/jersey etc.):     
                                    </td>
                                    <td>
                                        <input type="text" id="TxtLiningFabricType1x1Ribjerseyetc" name="TxtLiningFiberContent" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Weight (g/m² or oz / yd2):     
                                    </td>
                                    <td>
                                        <input type="text" id="TxtLiningFabricWeightgmorozyd" name="TxtLiningFiberContent" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Construction (EPI x PPI or WPI x CPI):     
                                    </td>
                                    <td>
                                        <input type="text" id="TxtLiningFabricConstructionEPIPPIorWPICPI" name="TxtLiningFiberContent" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Material/Article No.</td>
                                    <td>
                                        <input type="text" id="TxtLiningMaterialArticleNo" name="TxtLiningFiberContent0" /></td>
                                </tr>
                            </table>
                        </td>
                        <td colspan="3" style="border-left: 1px solid gray; width: 50%;">
                            <table>
                                <tr>
                                    <td colspan="2">
                                        <span style="font-weight: bold">Secondary Fabric Details (if applicable) </span>
                                    </td>
                                </tr>
                                <tr>
                                    <td>Fiber Content: 
                                    </td>
                                    <td>
                                        <input type="text" id="TxtSecondaryFiberContent" name="TxtSecondaryFabricDetails" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Fabrication (knit/woven etc.) :
                                    </td>
                                    <td>
                                        <input type="text" id="TxtSecondaryFabricationknitwovenetc" name="TxtSecondaryFabricDetails" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Fabric Type (1x1 Rib/jersey etc.)</td>
                                    <td>
                                        <input type="text" id="TxtSecondaryFabricType" name="TxtSecondaryFabricType" /></td>
                                </tr>
                                <tr>
                                    <td>Weight (g/m² or oz / yd2):   
                                    </td>
                                    <td>
                                        <input type="text" id="TxtSecondaryWeightgmorozyd2" name="TxtSecondaryFabricDetails" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Construction (EPI x PPI or WPI x CPI):     
                                    </td>
                                    <td>
                                        <input type="text" id="TxtSecondaryConstructionEPIPPIorWPICPI" name="TxtSecondaryFabricDetails" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Material/Article No.: 
                                    </td>
                                    <td>
                                        <input type="text" id="TxtSecondaryMaterialArticleNo" name="TxtSecondaryFabricDetails" />
                                    </td>
                                </tr>

                                <tr>
                                    <td colspan="2">
                                        <span style="font-weight: bold">Filling Fiber Content (if applicable):</span>
                                    </td>
                                </tr>
                                <tr>
                                    <td>Fill Weight (g/m² or oz / yd2):       
                                    </td>
                                    <td>
                                        <input type="text" id="TxtFillWeightgmorozyd" name="TxtFillingFiberContent" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Trim Article #/ Supplier (s):     
                                    </td>
                                    <td>
                                        <input type="text" id="TxtTrimArticleSupplier" name="TxtLiningFiberContent" />
                                    </td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td></td>
                                </tr>
                                <tr>
                                    <td>
                                        <span style="color: #0582b6">Care Instruction:</span>
                                    </td>
                                    <td>
                                        <input type="text" id="TxtCareInstruction" name="TxtCareInstruction" />
                                    </td>
                                </tr>

                            </table>
                        </td>
                    </tr>

                </table>
            </td>
        </tr>
        <tr>
            <td colspan="6">
                <span style="font-weight: bold">** NOTE: Attach Letter of Guarantee or Proof of Fiber Content If Applicable **
                </span>
            </td>
        </tr>
        <tr>
            <td>
                <span style="font-weight: bold">Wash/Dye/Printing/Finishing Process:</span>
            </td>
            <td colspan="5">
                <input type="text" id="TxtWashType_text" />
            </td>

        </tr>
        <tr>
            <td colspan="6">
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <span style="float: left; margin-top: 4px; margin-left: 5px; width: 100px; font-weight: bold;">Leather: 
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkLeatherNatural" value="Natural" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Natural   
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkLeatherNatural" value="Coated" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Coated 
                            </span>
                        </td>
                        <td><span style="float: left">
                            <input type="checkbox" name="ChkLeatherNatural" value="Synthetics (PU/PVC)" />
                        </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Synthetics (PU/PVC)  
                            </span></td>
                        <td><span style="float: left">
                            <input type="checkbox" name="ChkLeatherNatural" value="Metals  " />
                        </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Metals    
                            </span></td>
                        <td></td>
                        <td></td>
                        <td></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr style="height: 10px" class="">
            <td class="HeadClass">PLASTICS (TP/TPR/PU/PVC/EVA ETC)</td>
            <td>:</td>
            <td>
                <span style="float: left">
                    <input type="radio" name="ChkPlastics" value="1" />
                </span>
                <span style="float: left; margin-top: 4px; margin-left: 5px;">Yes
                </span>

                <span style="float: left">
                    <input type="radio" name="ChkPlastics" value="0" checked="checked" />
                </span>
                <span style="float: left; margin-top: 4px; margin-left: 5px;">No
                </span>

            </td>
            <td class="HeadClass">PAINTS/COATINGS/SURFACE PRINTS</td>
            <td>:</td>
            <td>
                <span style="float: left">
                    <input type="radio" name="ChkPaint" value="1" />
                </span>
                <span style="float: left; margin-top: 4px; margin-left: 5px;">Yes
                </span>

                <span style="float: left">
                    <input type="radio" name="ChkPaint" value="0" checked="checked" />
                </span>
                <span style="float: left; margin-top: 4px; margin-left: 5px;">No
                </span>
            </td>
        </tr>
        <%--       <tr style="height: 10px" class="">
            <td class="HeadClass">TRIM ARTCILE #(S)</td>
            <td>:</td>
            <td>
                <input id="txtTrimArtcile" type="text" />
            </td>
            <td class="HeadClass">TRIM DESCRIPTION</td>
            <td>:</td>
            <td>
                <input id="txtTrimDescription" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="">
            <td class="HeadClass">COLORS SUBMITTED </td>
            <td>:</td>
            <td>
                <input id="txtColors_Submitted" type="text" />
            </td>
            <td class="HeadClass"></td>
            <td></td>
            <td></td>
        </tr>

        <tr style="height: 10px" class="">
            <td class="HeadClass">FIBER CONTENT </td>
            <td>:</td>
            <td>
                <input id="txtFiberContent" type="text" />
            </td>
            <td class="HeadClass">MATERIAL CONTENT </td>
            <td>:</td>
            <td>
                <input id="txtMaterialContent" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="">
            <td class="HeadClass">SIZE </td>
            <td>:</td>
            <td>
                <input id="txtSize" type="text" />
            </td>
            <td class="HeadClass">WEIGHT</td>
            <td>:</td>
            <td>
                <input id="txtWeight" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="">
            <td class="HeadClass">LENGTH</td>
            <td>:</td>
            <td>
                <input id="txtLength" type="text" />
            </td>
            <td class="HeadClass">WIDTH</td>
            <td>:</td>
            <td>
                <input id="txtWidth" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="">
            <td class="HeadClass">THICKNESS</td>
            <td>:</td>
            <td>
                <input id="txtThickness" type="text" />
            </td>
            <td class="HeadClass"></td>
            <td></td>
            <td></td>
        </tr>
        <tr style="height: 10px" class="">
            <td class="HeadClass">ADDITIONAL TRIM INFORMATIOn</td>
            <td>:</td>
            <td>
                <input id="txtAdditionalTrimInformation" type="text" />
            </td>
            <td class="HeadClass"></td>
            <td></td>
            <td></td>
        </tr>--%>
        <%--        <tr>
            <td colspan="6">
                <hr>
            </td>
        </tr>

        <tr>
            <td colspan="6">
                <b>If trim is used for a specific garment/style, provide style information below</b>
            </td>
        </tr>

        <tr style="height: 10px" class="">
            <td class="HeadClass">SECONDARY STYLE</td>
            <td>:</td>
            <td>
                <input id="txtSecondaryStyle" type="text" />
            </td>
            <td class="HeadClass">STYLE DESCRIPTION</td>
            <td>:</td>
            <td>
                <input id="txtStyleDescription" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="">
            <td class="HeadClass">DEPT. NO.</td>
            <td>:</td>
            <td>
                <input id="txtDeptNo" type="text" />
            </td>
            <td class="HeadClass">COUNTRY OF ORIGIN</td>
            <td>:</td>
            <td>
                <input id="txtCountryofOrigin" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="">
            <td class="HeadClass">SOURCING MANAGER</td>
            <td>:</td>
            <td>
                <input id="txtSourcingManager" type="text" />
            </td>
            <td class="HeadClass">BRAND MANAGER</td>
            <td>:</td>
            <td>
                <input id="txtBrandManager" type="text" />
            </td>
        </tr>


        <tr style="height: 10px" class="">
            <td class="HeadClass">TECHNICAL DESIGNER</td>
            <td>:</td>
            <td>
                <input id="txtTechnicalDesigner" type="text" />
            </td>
            <td class="HeadClass"></td>
            <td></td>
            <td></td>
        </tr>--%>
        <tr style="height: 10px" class="">
            <td class="HeadClass">
                <span style="font-weight: bold">Requires Additional Testing to Confirm Performance Claims:</span></td>
            <td>:</td>
            <td>
                <span style="float: left">
                    <input type="radio" name="ChkRequiresAdditionalTestingtoConfirmPerformanceClaims" value="1" />
                </span>
                <span style="float: left; margin-top: 4px; margin-left: 5px;">Yes
                </span>

                <span style="float: left">
                    <input type="radio" name="ChkRequiresAdditionalTestingtoConfirmPerformanceClaims" value="0" checked="checked" />
                </span>
                <span style="float: left; margin-top: 4px; margin-left: 5px;">No
                </span>

            </td>
            <td class="HeadClass">If Yes, list all claims:</td>
            <td>:</td>
            <td>
                <input type="text" id="TxtRequiresAdditionalTestingtoConfirmPerformanceClaims_Test" value="" />
            </td>
        </tr>
        <tr>
            <td colspan="6">
                <hr>
            </td>
        </tr>

        <tr>
            <td colspan="6">
                <b>RETEST – CORRECTIVE ACTION PLAN (MUST provide corrective action used to improve the failure) </b>
            </td>
        </tr>

        <tr style="height: 10px" class="">
            <td class="HeadClass">RETEST FAILURE 1</td>
            <td>:</td>
            <td>
                <input id="txtRetestFailure1" type="text" />
            </td>
            <td class="HeadClass">CORRECTION 1</td>
            <td>:</td>
            <td>
                <input id="txtCorrection1" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="">
            <td class="HeadClass">RETEST FAILURE 2</td>
            <td>:</td>
            <td>
                <input id="txtRetestFailure2" type="text" />
            </td>
            <td class="HeadClass">CORRECTION 2</td>
            <td>:</td>
            <td>
                <input id="txtCorrection2" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="">
            <td class="HeadClass">RETEST FAILURE 3</td>
            <td>:</td>
            <td>
                <input id="txtRetestFailure3" type="text" />
            </td>
            <td class="HeadClass">CORRECTION 3 </td>
            <td>:</td>
            <td>
                <input id="txtCorrection3" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="">
            <td class="HeadClass">ADDITIONAL NOTES</td>
            <td>:</td>
            <td colspan="4">
                <input id="txtADDITIONALNOTES" type="text" style="width: 100%" />
            </td>
        </tr>

        <tr style="height: 10px" class="">
            <td class="HeadClass">REPORT DELIVERY SERVICES</td>
            <td>:</td>
            <td>
                <span style="float: left">
                    <input type="radio" name="ChkReportDeliveryServices" value="1" />
                </span>
                <span style="float: left; margin-top: 4px; margin-left: 5px;">Yes
                </span>

                <span style="float: left">
                    <input type="radio" name="ChkReportDeliveryServices" value="0" checked="checked" />
                </span>
                <span style="float: left; margin-top: 4px; margin-left: 5px;">No
                </span>

            </td>
            <td class="HeadClass">Return Remained Sample</td>
            <td>:</td>
            <td>
                <span style="float: left">
                    <input type="radio" name="ChkReturnRemainedSample" value="1" />
                </span>
                <span style="float: left; margin-top: 4px; margin-left: 5px;">Yes
                </span>

                <span style="float: left">
                    <input type="radio" name="ChkReturnRemainedSample" value="0" checked="checked" />
                </span>
                <span style="float: left; margin-top: 4px; margin-left: 5px;">No
                </span>
            </td>
        </tr>

        <tr class="Class_Chico">
            <td class="HeadClass" colspan="6">
                <table style="width: 100%">
                    <tr>
                        <td>
                            <span style="float: left; margin-top: 4px; margin-left: 5px; width: 180px; font-weight: bold;">Submitted By
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSubmittedBy" value="Trim Supplier" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Manufacture     
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSubmittedBy" value="Vendor" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Vendor
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSubmittedBy" value="Agent" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Agent
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSubmittedBy" value="Importer of Record" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Importer of Record
                            </span>
                        </td>
                        <td></td>
                    </tr>
                </table>
            </td>
        </tr>

        <tr style="height: 10px" class="">
            <td class="HeadClass">NAME OF SUBMITTER</td>
            <td>:</td>
            <td>
                <input id="txtNameofSubmitter" type="text" />
            </td>
            <td class="HeadClass">Email </td>
            <td>:</td>
            <td>
                <input id="txtEmail" type="text" />
            </td>
        </tr>

        <tr style="height: 10px" class="">

            <td class="HeadClass">Phone </td>
            <td>:</td>
            <td>
                <input id="txtPhone" type="text" />
            </td>

            <td class="HeadClass"></td>
            <td></td>
            <td></td>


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

