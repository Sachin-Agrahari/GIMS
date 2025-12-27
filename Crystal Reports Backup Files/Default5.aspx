<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Entry_TestingReport_Default5" Codebehind="Default5.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.lob.js"></script>
    <script src="../../../JS/TestingRequest_Js/TestingRequest5.js"></script>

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
        <tr>
            <td colspan="6"><hr /></td>
        </tr>
        
        <tr style="height: 10px">
            <td class="HeadClass">Submitter</td>
            <td>:</td>
            <td>
                <input id="txtSubmitter" type="text" />
            </td>

            <td class="HeadClass">Submitter Contact </td>
             <td>:</td>
            <td>  <input id="txtSubmitter_Contact" type="text" /></td>
        </tr>
       <tr style="height: 10px">
            <td class="HeadClass">Email Address</td>
            <td>:</td>
            <td>
                <input id="txtEmail_Address" type="text" />
            </td>

            <td class="HeadClass">Phone # </td>
             <td>:</td>
            <td>  <input id="txtSubmitter_Phone" type="text" /></td>
        </tr>

          <tr style="height: 10px">
            <td class="HeadClass">Submitter Address 1</td>
            <td>:</td>
            <td>
                <input id="txt_Submitter_Address" type="text" />
            </td>       
              
                   <td class="HeadClass">Submitter Address 2</td>
            <td>:</td>
            <td>
                <input id="txt_Submitter_Address2" type="text" />
            </td>     
        </tr>
      
            <tr>
            <td colspan="6"><hr /></td>
        </tr>

        <tr style="height: 10px">
            <td class="HeadClass"><span style="font-weight: bold">NPG Contact –</span>

            </td>
            <td>:</td>

            <td>
                <input id="txtNPGContactProductDeveloper" type="text" /></td>

            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>

        <tr style="height: 10px">
            <td class="HeadClass"><span style="font-weight: bold">NPS Number</span></td>
            <td>:</td>
            <td>
                <input id="txtNPGContactNPSNumber" type="text" /></td>

            <td><span style="font-weight: bold">Sourcing Category </span></td>
            <td>:</td>
            <td>
                <select id="DDLSourcingCategory" style="width: 120px; height: 30px;"></select>

            </td>
        </tr>

        <tr style="height: 10px">
            <td class="HeadClass"><span style="font-weight: bold">If other, please list </span></td>
            <td>:
            </td>

            <td>
                <input id="txtNPGContactother" type="text" /></td>
            <td>&nbsp;</td>

            <td>&nbsp;</td>
            <td>&nbsp;</td>


        </tr>
            <tr>
                        <td colspan="4">
                            <span style="font-weight: bold">Department:</span> (select from drop-down)
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="font-weight: bold">NPG Department</span>
                        </td>
                        <td>:</td>
                        <td>
                            <select id="DDLNPGDepartment1" style="width: 120px; height: 30px;"></select>
                        </td>
                        <td>
                            <span style="font-weight: normal">If other, please list</span>
                        </td>
                        <td>:</td>
                        <td>
                            <input id="txtNPGDepartmentOther1" type="text" />
                        </td>

                    </tr>

                    <tr>
                        <td>
                            <span style="font-weight: bold">NPG Department</span>
                        </td>
                        <td>:</td>

                        <td>
                            <select id="DDLNPGDepartment2" style="width: 120px; height: 30px;"></select>
                        </td>
                        <td>
                            <span style="font-weight: normal">If other, please list</span>
                        </td>
                        <td>:</td>
                        <td>
                            <input id="txtNPGDepartmentOther2" type="text" />
                        </td>

                    </tr>
                    <tr>
                        <td>
                            <span style="font-weight: bold">NPG Department</span>
                        </td>
                        <td>:</td>
                        <td>
                            <select id="DDLNPGDepartment3" style="width: 120px; height: 30px;"></select>
                        </td>
                        <td>
                            <span style="font-weight: normal">If other, please list</span>
                        </td>
                        <td>:</td>
                        <td>
                            <input id="txtNPGDepartmentOther3" type="text" />
                        </td>

                    </tr>

  
        <tr>
            <td colspan="2">
                <span style="font-weight: bold">Label Name</span>  (E.G. Calibrate, Caslon, Make & Model, etc.): 
            </td>
            <td colspan="4">
                <input id="txtLabelNameEGCalibrateCaslonMakeModeletc" type="text" />
            </td>
        </tr>

        <tr>
          

            <td><span style="font-weight: bold">Retail Style Number(s)</span></td>
            <td>:</td>
            <td colspan="4">
                <input id="txtRetailStyleNumber" type="text" />
            </td>

<%--              <td><span style="font-weight: bold">Nordstrom Style (VPN) Number(s)</span></td>
             <td>:</td>
            <td>
                <input id="txtNordstromStyleVPNNumber" type="text" />
            </td>--%>
        </tr>

        <tr>
            <td><span style="font-weight: bold">PO Number(s)</span></td>
            <td>:</td>
            <td>
                <input id="txtPONumbermultiple" type="text" />
            </td>
            <td></td>
            <td>:</td>
            <td>
                <input id="txtPONumbermultipleOthers" type="text" style="display:none;" />
            </td>
        </tr>
        <tr>
            <td><span style="font-weight: bold">Ship Date:  </span></td>
            <td>:</td>
            <td>
                <input id="txtShipDate" type="text" />
            </td>
            <td><span style="font-weight: bold">Year (YYYY): </span></td>
            <td>:</td>
            <td>
                <input id="txtSeasonYear" type="text" />
            </td>
        </tr>

        <tr>
            <td>
                <b>AGENT</b>
            </td>
            <td>:</td>
            <td>
                <select id="DDlAgentType" style="height: 30px; width: 80px;"></select>
            </td>
            <td></td>
            <td colspan="2"></td>
        </tr>
        <tr style="height: 10px">
            <td class="HeadClass">AGENT CONTACT NAME <span style="color: red">*</span></td>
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

        <tr class="Class_Chico">
            <td colspan="6">
                <hr>
            </td>
        </tr>


        <tr class="Class_Chico">
            <td>
                <b>MANUFACTURER NAME :</b>
            </td>
            <td>:</td>
            <td>
                <input id="txtManufacturer_Name" type="text" />
            </td>

            <td>
                <b>MANUFACTURER RMS NUMBER : </b>
            </td>
            <td>:</td>
            <td>
                <input id="txtRMSNumber" type="text" />
            </td>
        </tr>


        <tr style="height: 10px" class="Class_Chico Class_JCREW">
            <td class="HeadClass" style="width: 170px;"><b>MANUFACTURER CONTACT NAME: </b><span style="color: red">*</span></td>
            <td>:</td>
            <td>
                <input id="txtMANUFACTURERCONTACTNAME" type="text" />
            </td>
            <td class="HeadClass"><b>MANUFACTURER EMAIL ID :</b></td>
            <td>:</td>
            <td>
                <input id="txtMANUFACTURER_EMAILID" type="text" />
            </td>
        </tr>
        <tr class="Class_Chico">
            <td>
                <b>FACTORY NAME</b>
            </td>
            <td>:</td>
            <td>
                <input id="txtFACTORYNAME" type="text" />
            </td>

            <td>
                <b>FACTORY RMS NUMBER</b>
            </td>
            <td>:</td>
            <td>
                <input id="txtFACTORYRMSNUMBER" type="text" />
            </td>
        </tr>
        <tr style="height: 10px" class="Class_Chico Class_JCREW">
            <td class="HeadClass"><b>FACTORY CONTACT NAME </b></td>
            <td>:</td>
            <td>
                <input id="txtFACTORYCONTACTNAME" type="text" />
            </td>
            <td class="HeadClass"><b>FACTORY EMAIL ID :</b></td>
            <td>:</td>
            <td>
                <input id="txtFACTORYEMAILID" type="text" />
            </td>
        </tr>
        <tr>
            <td colspan="6">
                <table style="width: 100%">
                    <tr style="height: 10px" class="Class_Chico Class_JCREW">

                        <td class="HeadClass">Factory Address: </td>

                        <td>
                            <input id="txtFactoryAddress" type="text" style="width: 100px;" />
                        </td>
                        <td class="HeadClass">City</td>

                        <td>
                            <input id="txtFactoryAddressCITY" type="text" style="width: 100px;" />
                        </td>

                        <td class="HeadClass">STATE</td>
                        <td>
                            <input id="txtFactoryAddressState" type="text" style="width: 100px;" />
                        </td>
                        <td class="HeadClass">COUNTRY</td>
                        <td>
                            <input id="txtFactoryAddressCOUNTRY" type="text" style="width: 100px;" />
                        </td>
                        <td class="HeadClass">POSTAL CODE :</td>

                        <td>
                            <input id="txtFactoryAddressPOSTALCODE" type="text" style="width: 60px;" />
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

        <tr style="height: 10px" class="Class_Chico Class_JCREW">
            <td class="HeadClass"><b>MATERIAL / TRIM SUPPLIER NAME </b></td>
            <td>:</td>
            <td>
                <input id="txtMaterialTrimSupplierName" type="text" />
            </td>
            <td class="HeadClass"><b>MATERIAL / TRIM SUPPLIER ARTICLE NUMBER</b></td>
            <td>:</td>
            <td>
                <input id="txtMaterial_Trim_Supplier_Article_Number" type="text" />
            </td>
        </tr>

        <tr>
            <td colspan="6">
                <hr>
            </td>
        </tr>

        <tr style="height: 10px" class="Class_Chico Class_JCREW">
            <td class="HeadClass"><b>PRODUCT DESCRIPTION</b></td>
              <td>:</td>

            <td>
                <input id="txtProduct_Description" type="text" />
            </td>
            <td class="HeadClass"><b>END USE (PANT, JACKET, LINING, ETC.)</b></td>
              <td>:</td>
            <td>
                <input id="txtENDUSE_PANT_JACKET_LINING" type="text" />
            </td>
        </tr>
        <tr style="height: 10px" class="Class_Chico Class_JCREW">
            <td class="HeadClass"><b>MATERIAL MARKETING NAME</b></td>
              <td>:</td>
            <td colspan="4">
                <input id="txtMaterial_Marketing_Name" type="text" />
            </td>
            

        </tr>

        <tr>
            <td style="width: 165px;">
                <span style="float: left; margin-top: 4px; margin-left: 5px; width: 100%;">SUBMITTED COLOR(S) / PRINT NAME:
                </span>
            </td>
              <td>:</td>
            <td>
                <span style="float: left">
                    <input type="text" id="txtColors_Submitted" name="StyleType" />
                </span>
            </td>

            <td style="width: 165px;">
                <span style="float: left; margin-top: 4px; margin-left: 5px; width: 100%;">GARMENT SIZE SUBMITTED:
                </span>
            </td>
              <td>:</td>
            <td>
                <span style="float: left">
                    <input type="text" id="txtGARMENT_SIZE_SUBMITTED" />
                </span>
            </td>

        </tr>
        <tr>
            <td style="width: 165px;">
                <span style="float: left; margin-top: 4px; margin-left: 5px; width: 100%;">FABRIC CONSTRUCTION
                </span>
            </td>
              <td>:</td>
            <td>
                <span style="float: left">
                    <input type="text" id="txtFABRIC_CONSTRUCTION" />
                </span>
            </td>

            <td style="width: 165px;">
                <span style="float: left; margin-top: 4px; margin-left: 5px; width: 100%;">THREAD / STITCH COUNT (STITCHES PER INCH)
                </span>
            </td>
              <td>:</td>
            <td>
                <span style="float: left">
                    <input type="text" id="txtTHREAD_STITCH_COUNT_STITCHES_PER_INCH" />
                </span>
            </td>

        </tr>
        <tr>
            <td colspan="6">
                <table style="width: 100%">
                    <tr>
                        <td>
                            <span style="float: left; margin-top: 4px; margin-left: 5px; width: 100%;">FABRIC WIDTH :
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="text" id="txtFABRIC_WIDTH" style="width: 40px;" />
                            </span>
                        </td>

                        <td>
                            <span style="float: left; margin-top: 4px; margin-left: 5px; width: 100%;">GARMENT WEIGHT (SWEATER) :
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="text" id="txtGARMENT_WEIGHT_SWEATER" style="width: 40px;" />
                                lbs / dz
                            </span>
                        </td>

                        <td>
                            <span style="float: left; margin-top: 4px; margin-left: 5px; width: 100%;">YARN SIZE :
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="text" id="txtYarn_Size" style="width: 40px;" />
                            </span>
                        </td>

                        <td>
                            <span style="float: left; margin-top: 4px; margin-left: 5px; width: 100%;">GAUGE :
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="text" id="txtGauge" style="width: 40px;" />
                            </span>
                        </td>


                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td colspan="6">
                <table style="width: 100%">
                    <tr>
                        <td>
                            <span style="float: left; margin-top: 4px; margin-left: 5px; width: 100%;">FABRIC WEIGHT :
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" id="ChkFABRIC_WEIGHT" value="FABRIC WEIGHT" />
                            </span>
                        </td>

                        <td>
                            <span style="float: left; margin-top: 4px; margin-left: 5px; width: 100%;">ORIGINAL :
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="text" id="txtFabric_ORIGINAL" style="width: 40px;" />
                            </span>
                        </td>

                        <td>
                            <span style="float: left; margin-top: 4px; margin-left: 5px; width: 100%;">
                                <input type="checkbox" id="ChkAfter_Wash" value="After-Wash" />
                                AFTER-WASH :
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="text" id="txtAfter_Wash" style="width: 40px;" />
                            </span>
                        </td>

                    </tr>

                    <tr>
                        <td>
                            <span style="float: left; margin-top: 4px; margin-left: 5px; width: 100%;">FABRIC WEIGHT (NOTE METHOD OF MEASUREMENT USED ABOVE) : 
                            </span>
                        </td>
                        <td colspan="5">
                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChgM" name="FABRICWEIGHT" value="gM2" style="height: 1px;" />
                                g / M2
                            </span>
                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="Chkozyd" name="FABRICWEIGHT" value="yd2" style="height: 1px;" />oz / yd2
                            </span>

                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkMomme" name="FABRICWEIGHT" value="Momme" style="height: 1px;" />Momme
                            </span>

                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="Chkglinearyard" name="FABRICWEIGHT" value="glinearyard" style="height: 1px;" />g / linear yard
                            </span>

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
        <tr>
            <td colspan="6">
                <table style="width: 100%">

                    <tr>
                        <td>
                            <span style="float: left; margin-top: 4px; margin-left: 5px; width: 100%; font-weight: bold">Print / Dye Type:</span>
                        </td>
                        <td colspan="5">
                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkPigment" name="PrintDyeType" value="Pigment" style="height: 1px;" />
                                Pigment
                            </span>
                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkSulfur" name="PrintDyeType" value="Sulfur" style="height: 1px;" />Sulfur
                            </span>

                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkIndigo" name="PrintDyeType" value="Indigo" style="height: 1px;" />Indigo
                            </span>

                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkReactive" name="PrintDyeType" value="Reactive" style="height: 1px;" />Reactive
                            </span>

                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkGarment" name="PrintDyeType" value="Garment" style="height: 1px;" />Garment
                            </span>
                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkDirect" name="PrintDyeType" value="Direct" style="height: 1px;" />Direct
                            </span>

                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkDisperse" name="PrintDyeType" value="Disperse" style="height: 1px;" />Disperse
                            </span>
                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkFoil" name="PrintDyeType" value="Foil" style="height: 1px;" />Foil
                            </span>

                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkPiece" name="PrintDyeType" value="Piece" style="height: 1px;" />Piece
                            </span>

                        </td>


                    </tr>

                    <tr>
                        <td></td>
                        <td colspan="4">
                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkDigital" name="PrintDyeType" value="Digital" style="height: 1px;" />
                                Digital
                            </span>
                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkEngineeredPrint" name="PrintDyeType" value="Engineered Print" style="height: 1px;" />Engineered Print
                            </span>

                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkYarndyed" name="PrintDyeType" value="Yarn dyed" style="height: 1px;" />Yarn dyed
                            </span>

                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkAcid" name="PrintDyeType" value="Acid" style="height: 1px;" />Acid
                            </span>

                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkHeatTransferSublimation" name="PrintDyeType" value="Heat TransferSublimation" style="height: 1px;" />Heat Transfer/Sublimation
                            </span>


                        </td>
                        <td>
                            <span style="float: left; padding-left: 10px;">
                                 <input type="checkbox" id="ChkAOther" name="PrintDyeType" value="Other" style="height: 1px;" />Other</span>
                            <input type="text" id="TxtPrintDyeTypeOther" />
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
        <tr>
            <td colspan="6">
                <table style="width: 100%">

                    <tr>
                        <td>
                            <span style="float: left; margin-top: 4px; margin-left: 5px; width: 100%; font-weight: bold">FINISH :</span>
                        </td>
                        <td colspan="5">
                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkFinishEnzyme_Wash" name="Finish1" value="Enzyme Wash" style="height: 1px;" />
                                Enzyme Wash
                            </span>
                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkSiliconeWash" name="Finish1" value="Silicone Wash" style="height: 1px;" />Silicone Wash
                            </span>

                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkCrinkle_Wash" name="Finish1" value="Crinkle Wash" style="height: 1px;" />Crinkle Wash
                            </span>

                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkWrinkle_Resistant" name="Finish1" value="Wrinkle Resistant" style="height: 1px;" />Wrinkle Resistant
                            </span>

                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkGarmentwashed" name="Finish1" value="Garment washed" style="height: 1px;" />Garment washed
                            </span>
                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkSoftener" name="Finish1" value="Softener" style="height: 1px;" />Softener
                            </span>


                    </tr>
                    <tr>
                        <td></td>
                        <td colspan="5">
                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkNappedBrushed" name="Finish1" value="NappedBrushed" style="height: 1px;" />
                                Napped/Brushed
                            </span>
                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkSanded/Sueded/Peached" name="Finish1" value="SandedSuededPeached" style="height: 1px;" />Sanded/Sueded/Peached
                            </span>

                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkBiopolished" name="Finish1" value="Bio polished" style="height: 1px;" />Bio polished
                            </span>

                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkCompactedSanforized" name="Finish1" value="CompactedSanforized" style="height: 1px;" />Compacted/Sanforized
                            </span>

                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkMercerized" name="Finish1" value="Mercerized" style="height: 1px;" />Mercerized
                            </span>
                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkUPF" name="Finish1" value="UPF" style="height: 1px;" />UPF
                            </span>
                        </td>

                    </tr>
                    <tr>
                        <td></td>
                        <td colspan="4">
                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkWaterRepellentResistant" name="Finish2" value="Water RepellentResistant" style="height: 1px;" />
                                Water Repellent/Resistant
                            </span>
                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkLightSoft" name="Finish2" value="LightSoft" style="height: 1px;" />Light/Soft
                            </span>

                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkMediumRegular" name="Finish2" value="MediumRegular" style="height: 1px;" />Medium/Regular
                            </span>

                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkHeavy" name="Finish2" value="Heavy" style="height: 1px;" />Heavy
                            </span>

                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkSpecifywashtime" name="Finish2" value="Specify wash time" style="height: 1px;" />Specify wash time :
                            </span>

                        </td>
                        <td>
                            <input type="text" id="txtWaterRepellentResistantOther" />
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td colspan="4">
                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkFlameRetardant" name="Finish2" value="Flame Retardant" style="height: 1px;" />
                                Flame Retardant
                            </span>
                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkStainresistant" name="Finish2" value="Stain resistant" style="height: 1px;" />Stain resistant
                            </span>

                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkSoilresistant" name="Finish2" value="Soil resistant" style="height: 1px;" />Soil resistant
                            </span>

                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkAntimicrobial" name="Finish2" value="Antimicrobial" style="height: 1px;" />Antimicrobial
                            </span>

                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkReflectivity" name="Finish2" value="Reflectivity" style="height: 1px;" />Reflectivity
                            </span>

                        </td>
                        <td>
                            <span style="float: left; padding-left: 10px;">
                                <input type="checkbox" id="ChkROther" name="Finish2" value="Other" style="height: 1px;" />Other :
                            </span>
                            <input type="text" id="txtFlameRetardantOther" />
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
        <tr>
            <td>
                <span style="font-weight: bold">FIBER CONTENT LABEL :</span>
            </td>
            <td colspan="5">
                <input type="text" id="TxtFiberContentLabel" />
            </td>
        </tr>
        <tr>
            <td>
                <span style="font-weight: bold">CARE INSTRUCTION(S) : </span>
            </td>
            <td colspan="5">
                <input type="text" id="TxtCare_Instruction" />

            </td>

        </tr>
        <tr>
            <td>
                <span style="font-weight: bold">STAGE OF TESTING : </span>
            </td>
            <td colspan="5">

                <span style="float: left; padding-left: 10px;">
                    <input type="checkbox" id="ChkSTAGEOFTESTINGDevelopment" name="STAGEOFTESTING" value="Development" style="height: 1px;" />
                    Development
                </span>

                <span style="float: left; padding-left: 10px;">
                    <input type="checkbox" id="ChkSTAGEOFTESTINProduction" name="STAGEOFTESTING" value="Production" style="height: 1px;" />
                    Production
                </span>
            </td>
        </tr>
        <tr>
            <td colspan="6">
                <hr>
            </td>
        </tr>
        <tr>
            <td colspan="6">
                <b>TEST REQUIRED :</b>
            </td>
        </tr>
        <tr class="Class_Chico">
            <td class="HeadClass" colspan="6">
                <table style="width: 100%">
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="TestRequired1" value="Knit Critical" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Knit Critical Testing Package
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="TestRequired2" value="Woven Swimwear Coverups Critical" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Woven Swimwear & Coverups Critical Testing Package 
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="TestRequired1" value="Woven Critical" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Woven Critical Testing Package
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="TestRequired2" value="Knit Swimwear Coverups Critical" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Knit Swimwear  & Coverups Critical Testing Package
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="TestRequired1" value="Denim Critical" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Denim Critical Testing Package
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="TestRequired2" value="Leather Suede Critical" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Leather & Suede Critical Testing Package
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="TestRequired1" value="Woven Outerwear Critical" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Woven Outerwear Critical Testing Package
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="TestRequired2" value="Woven Lining Critical" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Woven Lining Critical Testing Package
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="TestRequired1" value="Sweater Critical" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Sweater Critical Testing Package
                            </span>
                        </td>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="TestRequired2" value="Fiber Content" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Fiber Content
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table>
                                <tr>
                                    <td>
                              <span style="float: left">
                                <input type="checkbox" name="TestRequired1" value="Wrinkle Resistant Garments" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Wrinkle Resistant Garments 

                            </span>
                        </td>
                                </tr>
                                <tr>
                                    <td>
                                        5 Launderings  <input type="text" id="TxtGarmentTest5Launderings" style="width:40px" />    
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                          20 Launderings <input type="text" id="TxtGarmentTest20Launderings" style="width:40px" /> 
                                    </td>
                                </tr>
                            </table>

                     
                        <td>
                            <table>
                                <tr>
                                    <td>
                                        <input type="checkbox" name="TestRequired2" value="Garment Test" />
                                    </td>
                                    <td>
                                        Garment Test  (Dimensional Stability, Skew & Appearance only)
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                         <input type="checkbox" name="TestRequired2" value="List fabric test report number" />
                                    </td>
                                    <td>
                                        List fabric test report number
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                          <input type="text" id="TxtGarmentTestDimensionalStability" />
                                    </td>
                                </tr>
                            </table>
                                                             
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="TestRequired1" value="TrimsFindings" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Trims & Findings
                            </span>
                        </td>
                        <td></td>
                    </tr>
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="TestRequired1" value="Additional colors" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Additional colors - List previous report number :
                            </span>
                        </td>
                        <td>
                            <input type="text" id="TxtAdditionalcolorsListpreviousreportnumberOther" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="TestRequired1" value="Other" />
                            </span>
                               <span style="float: left; margin-top: 4px; margin-left: 5px;">
                                   Other :
                            </span>
                         
                        </td>
                        <td>
                            <input type="text" id="TxtTestRequiredOther" />
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <span style="float: left">
                                <input type="checkbox" name="TestRequired1" value="Retest" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">Retest -  Previous Report Number :</span>
                        </td>
                        <td>
                            <input type="text" id="TxtTestRequiredRetestPreviousReportNumberOther" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <span style="float: left">Additional/Reference Information :
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">
                                <input type="text" id="TxtTestRequiredAdditionalReferenceInformation" />
                            </span>
                        </td>
                        <td></td>
                    </tr>
                    <tr>
                        <td>
                            <span style="float: left; font-weight: bold">Technique(s) used to improve the failure :
                                   (Mandatory for all retest submissions)
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">
                                <input type="text" id="TxtTestRequiredTechniqueusedtoimprovethefailure" />
                            </span>
                        </td>
                        <td></td>
                    </tr>
                    <tr>
                        <td>
                            <span style="float: left">Return Sample:  
                                <input type="radio" name="ReturnSample" value="0" checked="checked" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">NO
                            </span>


                            <span style="float: left">
                                <input type="radio" name="ReturnSample" value="1" />
                            </span>
                            <span style="float: left; margin-top: 4px; margin-left: 5px;">YES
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
               <span style="font-weight:bold;font-size:15px;"> PRODUCT INFORMATION FOR GCC / CPC :</span>
            </td>
        </tr>
          <tr>
            <td>
               <span style="font-weight:bold"> Place of Manufacture :</span>
            </td>
              <td colspan="5">
                  <input type="text" id="TxtPRODUCTINFORMATIONFORGCCPlaceofManufacture" />
              </td>
        </tr>
          <tr>
            <td>
               <span style="font-weight:bold">Date of Manufacture :</span>
            </td>
              <td colspan="2">
                  <input type="text" id="TxtPRODUCTINFORMATIONDateofManufacture" />
              </td>

                 <td>
               <span style="font-weight:bold"> Country of Origin :</span>
            </td>
              <td colspan="2">
                  <input type="text" id="TxtPRODUCTINFORMATIONCountryofOrigin" />
              </td>
        </tr>
        

         <tr>
            <td colspan="6">
                <hr>
            </td>
        </tr>
          <tr>
            <td colspan="6">
               <span style="font-weight:bold;font-size:15px;"> BILLING INFORMATION :</span>
            </td>
        </tr>
          <tr>
            <td>
               <span style="font-weight:bold"> Bill to Company :</span>
            </td>
              <td colspan="2">
                  <input type="text" id="TxtBILLINGINFORMATIONBilltoCompany" />
              </td>

              <td>
               <span style="font-weight:bold">Contact Person :</span>
            </td>
              <td colspan="2">
                  <input type="text" id="TxtBILLINGINFORMATIONContactPerson" />
              </td>
        </tr>
          <tr>
            <td>
               <span style="font-weight:bold"> Address :</span>
            </td>
              <td colspan="2">
                  <input type="text" id="TxtBILLINGINFORMATIONAddress" />
              </td>

              <td>
               <span style="font-weight:bold">Phone :</span>
            </td>
              <td colspan="2">
                  <input type="text" id="TxtBILLINGINFORMATIONPhone" />
              </td>
        </tr>     
          <tr>
            <td>
               <span style="font-weight:bold"> E-mail :</span>
            </td>
              <td colspan="2">
                  <input type="text" id="TxtBILLINGINFORMATIONEmail" />
              </td>

              <td>
               <span style="font-weight:bold">Fax :</span>
            </td>
              <td colspan="2">
                  <input type="text" id="TxtBILLINGINFORMATIONFax" />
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

