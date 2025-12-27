<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Entry_TestingReport_Default3" Codebehind="Default3.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.lob.js"></script>
    <script src="../../../JS/TestingRequest_Js/TestingRequest3.js"></script>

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
            <td>
               :</td>
            <td>
                 <input id="txtSeason" type="text" disabled="disabled" />
            </td>
            
            <td class="HeadClass">&nbsp;</td>
            <td>&nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>

        <tr class="Class_Chico">
            <td colspan="6">
                <hr>
            </td>
        </tr>


        <tr class="Class_Chico">
            <td colspan="6">
                <b>SUPPLIER RECIPIENTS </b>
            </td>
        </tr>


        <tr style="height: 10px" class="Class_Chico Class_JCREW">
            <td class="HeadClass">SUPPLIER NAME <span style="color: red">*</span></td>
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
            <td  colspan="2">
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
             <td  colspan="2">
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
            <td  colspan="2">
                 <span style="float: left">
                     <input type="checkbox" id="ChkIMPORTEROFRECORD" value="IMPORTER OF RECORD" />
                 </span>
                 <span style="float: left; margin-top: 4px; margin-left: 5px;">IMPORTER OF RECORD
                 </span>
            </td>
            <td>
             
            </td>
             <td  colspan="2">
               
            </td>         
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
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Trim Supplier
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

                    <tr>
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
                    </tr>

             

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
                                <input type="checkbox" name="ChkSpecification" value="BSS-101:Interlinings" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">BSS-101:Interlinings 
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSpecification" value="BSS-102:Zippers" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">BSS-102:Zippers
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSpecification" value="BSS-103:Threads" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">BSS-103:Threads
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSpecification" value="BSS-104:Metal Hardware" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">BSS-104:Metal Hardware
                            </span>
                        </td>
                        <td></td>
                    </tr>

                    <tr>
                        <td></td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSpecification" value="BSS-105:Non-Metal Hardware" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">BSS-105:Non-Metal Hardware
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSpecification" value="BSS-106:Elastics" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">BSS-106:Elastics
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSpecification" value="0 BSS-107:Non-Textile Belts" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">0 BSS-107:Non-Textile Belts
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSpecification" value="BSS-108:Labels" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">BSS-108:Labels
                            </span>
                        </td>
                        <td></td>
                    </tr>

                    <tr>
                        <td></td>
                        <td></td>
                        <td></td>
                        <td></td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSpecification" value="10 Washes" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">10 Washes
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="ChkSpecification" value="25 washes" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">25 washes
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td colspan="6">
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
                                <input type="checkbox" name="ChkTestType" value="Other" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Other 
                            </span>
                        </td>
                       
                        <td colspan="2"><input id="txtTestTypeOther" type="text" /></td>
                    </tr>                  

                    <tr>
                        <td></td>
                        <td colspan="5">
                            <span style="float: left">
                                <input type="checkbox" name="ChkTestType" value="Retest" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;" class="auto-style2">Retest – Provide Corrective Action Plan in the next page. 
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <td style="font-weight: bold;"  colspan="2">
                            Reference Original/Previous Test Rpt. No.
                        </td>                      
                        <td colspan="4">
                             <input type="text" id="txtReferenceOriginal" />
                        </td>
                    </tr>

                    <tr>
                        <td colspan="6">
                            <hr />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="6">
                            <b>TRIM INFORMATION (select ALL that apply)</b>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="6" >
                            <table style="width:100%;">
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
                </table>
            </td>
        </tr>

        <tr>
            <td colspan="6">
                <hr>
            </td>
        </tr>

        <tr style="height: 10px" class="">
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
            <td>                
            </td>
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
            <td class="HeadClass"> </td>
            <td></td>
            <td>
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

        <tr style="height: 10px" class="">
            <td class="HeadClass">ADDITIONAL TRIM INFORMATIOn</td>
            <td>:</td>
            <td>
                <input id="txtAdditionalTrimInformation" type="text" />
            </td>
            <td class="HeadClass"> </td>
            <td></td>
            <td>
            </td>
        </tr>

        <tr>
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
            <td>
                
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
                <input id="txtADDITIONALNOTES" type="text" style="width:100%" />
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
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Trim Supplier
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
            <td>
              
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

