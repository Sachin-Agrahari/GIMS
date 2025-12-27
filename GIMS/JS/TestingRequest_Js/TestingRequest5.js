var URL = "Default5.aspx";

$(document).ready(function () {

    $('#txtRequestdate').datepicker({
        dateFormat: 'dd-M-yy',
        autoOpen: false,
    }).datepicker("setDate", "0");

    $('#txtShipDate').datepicker({
        dateFormat: 'dd-M-yy',
        autoOpen: false,
    }).datepicker("setDate", "0");

    $('#TxtPRODUCTINFORMATIONDateofManufacture').datepicker({
        dateFormat: 'dd-M-yy',
        autoOpen: false,
    }).datepicker("setDate", "0");

    $('#txtDateIn').datepicker({
        dateFormat: 'dd-M-yy',
        autoOpen: false,
    }).datepicker("setDate", "0");

    $('#txtDue_Date').datepicker({
        dateFormat: 'dd-M-yy',
        autoOpen: false,
    }).datepicker("setDate", "0");

    $('#txtShipmentDate').datepicker({
        dateFormat: 'dd-M-yy',
        autoOpen: false,
    }).datepicker("setDate", "0");

    $('#txtQuotationReq_Date').datepicker({
        dateFormat: 'dd-M-yy',
        autoOpen: false,
    }).datepicker("setDate", "0");

    var jsonWashType = [{ DataID: "Before Wash", DataValue: "Before Wash" }
        , { DataID: "After Wash", DataValue: "After Wash" }
        , { DataID: "No Wash", DataValue: "No Wash" }]

    $("#dvWashType").igCombo({
        width: 100, height: 28, enableClearButton: false, mode: "dropdown", dataSource: jsonWashType,
        textKey: "DataValue",
        valueKey: "DataID",
    });



    $("#Dv_Style").igCombo({ width: 193, height: 28 });

    $("#Dv_KeyNo").igCombo({ width: 193, height: 28 });

    //  BindMultiPartyApi("Dv_Buyer", 0, { width: 193, height: 28, dropDownHeight: 500, placeHolder: "Select Buyer" });

 

    $(document).delegate("#Dv_Buyer", "igcomboselectionchanged", function (evt, ui) {
        var Buyer = "0";
        Buyer = GetSelectedValue("Dv_Buyer");
        BindApiMultiStyle("Dv_Style", '', Buyer, 0, 3, { checkboxes: true, width: 193, height: 28, dropDownHeight: 500, placeHolder: "Select Style" });
    });

    $(document).delegate("#Dv_Style", "igcomboselectionchanged", function (evt, ui) {
        var Style = GetSelectedItemfromDropDown("Dv_Style");
        BindMultiKeyNoApi('Dv_KeyNo', Style, 0, 0, { checkboxes: true, OrderType: 1, width: 193, height: 28, dropDownHeight: 500, placeHolder: "Select KeyNumber" });

        setTimeout(function () {
            var KeyNo = GetSelectedItemfromDropDown("Dv_KeyNo");
            BindOrderDetail(KeyNo);
        }, 500);

    });

    $(document).delegate("#Dv_KeyNo", "igcomboselectionchanged", function (evt, ui) {
        var KeyNo = GetSelectedItemfromDropDown("Dv_KeyNo");
        BindOrderDetail(KeyNo);
    });

    var jsonPurchaseData = [{ DataValue: "Regular (4 working days)", DataID: "Regular (4 working days)" }
    , { DataValue: "Express (+surcharge-3 days)", DataID: "Express (+surcharge-3 days)" }
    , { DataValue: "Shuttle (+surcharge-next day)", DataID: "Shuttle (+surcharge-next day)" }
    , { DataValue: "Same Day (+ surcharge-8 hours)", DataID: "Same Day (+ surcharge-8 hours)" }]

    $("#Dv_ServiceRequired").igCombo({
        width: 193, height: 28, enableClearButton: false, mode: "dropdown", dataSource: jsonPurchaseData,
        dropDownWidth: 300,
        textKey: "DataValue",
        valueKey: "DataID",
    });

    BindDropDown();

    $("#BtnSave").click(function () {

        var Dv_Buyer = GetSelectedValue("Dv_Buyer");
        var Dv_Style = GetSelectedItemfromDropDown("Dv_Style");
        var Dv_KeyNo = GetSelectedItemfromDropDown("Dv_KeyNo");

        var Report_Type = GetSelectedValue("dvReportType");


        if (Dv_Buyer == "" || Dv_Buyer == "0") {
            alert("Select Buyer");
            return;
        }

        if (Dv_Style == "" || Dv_Style == "0") {
            alert("Select Style");
            return;
        }

        if (Dv_KeyNo == "" || Dv_KeyNo == "0") {
            alert("Select Key No");
            return;
        }

        var testing_Class = Get_Nordstrom_GridData();


        var RequestNo = $("#txtRequestNo").val();
        var Requestdate = $("#txtRequestdate").val();

        var CompCode = $("#HCompCode").val();
        var LoginName = $("#HLoginName").val();

        var Mode = "0";
        if ($("#BtnSave").val() != "Save")
            Mode = "1";

        $.ajax({
            type: "POST",
            url: URL + "/Save",
            contentType: "application/json; charset=utf-8",
            // data: "{testing_Class:" + JSON.stringify(testing_Class) + "}",


            data: "{ testing_Class:" + JSON.stringify(testing_Class) + ", RequestNo:" + JSON.stringify(RequestNo)
                + ",Requestdate:" + JSON.stringify(Requestdate) + ",CompCode:" + JSON.stringify(CompCode)
                + ",LoginName:" + JSON.stringify(LoginName) + ",Mode:" + JSON.stringify(Mode) + ",Report_Type:" + JSON.stringify(Report_Type) + "}",

            dataType: "json",
            success: function (response) {
                // alert(response.d);
                location.reload();
                PrintReport();
                //$("input[type=text], textarea").val("");
                //$("input[type=checkbox]").prop('checked', false);

                $("#BtnSave").val("Save");
                GenerateRequestNo();
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

    });


    $("#BtnOpen").click(function () {
        OpenEditDialog();
    });

    $("#BtnSearch").click(function () {
        BindOpenGrid();
    });

    $("#BtnNew").click(function () {

        //location.reload();

        window.open('/ExportOrder/Entry/Lab_Testing/Lab_Testing.aspx', "_self");

        //$("input[type=text], textarea").val("");
        //$("input[type=checkbox]").prop('checked', false);
        $("#BtnSave").val("Save");

        $("#Dv_Style").igCombo({ disabled: false });
        $("#Dv_KeyNo").igCombo({ disabled: false });

        GenerateRequestNo();
    });

    $("#BtnShow").click(function () {

        var idDetails = jQuery("#TblTReqOpen").getDataIDs();

        var Request_No = "";

        for (var j = 0; j < idDetails.length; j++) {
            var ids = idDetails[j];
            var Checked = $("#ChkSelect-" + ids).is(':checked');

            if (Checked) {
                Request_No = $('#TblTReqOpen').jqGrid('getCell', ids, 'Request_No');
            }
        }

        $.ajax({
            type: "GET",
            url: URL + "/BindDetail",
            contentType: "application/json; charset=utf-8",
            data: { Request_No: JSON.stringify(Request_No) },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    var StyleId = this.Style;
                    var ArrStyle = StyleId.split(',');

                    var array = [];
                    for (var i = 0; i < ArrStyle.length; i++) {
                        if (ArrStyle[i] != '')
                            array[i] = ArrStyle[i];
                    }

                    var Buyer = this.Buyer;
                    BindApiMultiStyle("Dv_Style", '', Buyer, 0, 3, { checkboxes: true, width: 193, height: 28, dropDownHeight: 500, placeHolder: "Select Style" });
                    $("#Dv_Style").igCombo({ disabled: true, });

                    $("#txtRequestNo").val(this.Request_No);
                    $("#txtRequestdate").val(this.Request_dt);

                    $("#Dv_Buyer").igCombo("value", this.Buyer);
                    setTimeout(function () {
                        $("#Dv_Style").igCombo("value", array);
                    }, 1800);

                    var jsonKeyNo = [{ DataValue: this.KeyNo, DataID: this.KeyNo }]
                    $("#Dv_KeyNo").igCombo({
                        width: 193, height: 28, dataSource: jsonKeyNo,
                        textKey: "DataValue",
                        valueKey: "DataID",
                        disabled: true,
                    });
                    $("#Dv_KeyNo").igCombo("value", this.KeyNo);

                    $("#txtBand").val(this.Brand);
                    $("#txtDivision").val(this.Division);

                    $("#Dv_ServiceRequired").igCombo("value", this.ServiceRequired);

                    $("#txtAgent_Name").val(this.AgentName);
                    $("#txtAgent_Email").val(this.AGENT_EMAIL);
                    $("#txtAgent_Phone").val(this.AGENT_PHONE);
                    $("#txtAgent_Address").val(this.AGENT_ADDRESS);
                    $("#txtAgent_Country").val(this.AGENT_COUNTRY);
                    $("#txtSeason").val(this.Season);
                    /////////////////////////////////////////////////////////////
                    //var Vendor_Information = this.Vendor_Information;
                    //$.each($("input[name='ChkVendor_Information']"), function () {
                    //    var SVale = "~" + $(this).val() + "~";
                    //    if (Vendor_Information.toString().indexOf(SVale) != -1)
                    //        $(this).prop('checked', true);
                    //});

                    $('#txtSubmitter').val(this.Submitter_Recipients);
                    $('#txtSubmitter_Contact').val(this.Submitter_Telephone);
                    $('#txtEmail_Address').val(this.SubmitterEmail)
                    $('#txtSubmitter_Phone').val(this.Submitter_Phone);
                    $('#txt_Submitter_Address').val(this.SubmitterAdd1);
                    $('#txt_Submitter_Address2').val(this.SubmitterAdd2);
                    $('#txtNPGContactProductDeveloper').val(this.NPGContactProductDeveloper);
                    $('#txtNPGContactNPSNumber').val(this.NPGContactNPSNumber);
                    $('#txtNPGContactother').val(this.NPGContactother);
                    $("#DDLSourcingCategory").igCombo("value", this.Category);
                    $("#DDLNPGDepartment1").igCombo("value", this.NPGDepartment1);

                    $('#txtNPGDepartmentOther1').val(this.NPGDepartmentOther1);
                    $("#DDLNPGDepartment2").igCombo("value", this.LNPGDepartment2);

                    $('#txtNPGDepartmentOther2').val(this.NPGDepartmentOther2);
                    $("#DDLNPGDepartment3").igCombo("value", this.NPGDepartment3);

                    $('#txtNPGDepartmentOther3').val(this.NPGDepartmentOther3);
                    $('#txtLabelNameEGCalibrateCaslonMakeModeletc').val(this.LabelNameEGCalibrateCaslonMakeModeletc);
                    $('#txtRetailStyleNumber').val(this.SECONDARY_STYLE);
                    $('#txtPONumbermultiple').val(this.PONumbermultiple);
                    $('#txtPONumbermultipleOthers').val(this.PONumbermultipleOthers);
                    $('#txtShipDate').val(this.ShipmentDate);
                    $('#txtSeasonYear').val(this.SeasonYear);
                    $("#DDlAgentType").igCombo("value", this.AgentType);

                    $('#txtAgent_Name').val(this.AgentName);
                    $('#txtAgent_Email').val(this.AGENT_EMAIL);
                    $('#txtManufacturer_Name').val(this.Manufacturer);
                    $('#txtRMSNumber').val(this.RMSNumber);
                    $('#txtMANUFACTURERCONTACTNAME').val(this.MANUFACTURERCONTACTNAME);
                    $('#txtSupplierName').val(this.Fabric_Supplier);
                    $('#txtMANUFACTURER_EMAILID').val(this.MANUFACTURER_EMAILID);
                    $('#txtFACTORYNAME').val(this.FactoryName);
                    $('#txtFACTORYRMSNUMBER').val(this.Factory_ID);
                    $('#txtFACTORYCONTACTNAME').val(this.FACTORYCONTACTNAME);
                    $('#txtFACTORYEMAILID').val(this.FACTORYEMAILID);
                    $('#txtFactoryAddress').val(this.FactoryAddress);

                    $('#txtFactoryAddressCITY').val(this.FactoryAddressCITY);
                    $('#txtFactoryAddressState').val(this.FactoryAddressState);
                    $('#txtFactoryAddressCOUNTRY').val(this.FactoryAddressCOUNTRY);
                    $('#txtFactoryAddressPOSTALCODE').val(this.FactoryAddressPOSTALCODE);
                    $('#txtMaterialTrimSupplierName').val(this.PrimaryMaterialArticleNo);
                    $('#txtMaterial_Trim_Supplier_Article_Number').val(this.TrimArticleSupplier);

                    $('#txtProduct_Description').val(this.Sample_Desc);
                    $('#txtENDUSE_PANT_JACKET_LINING').val(this.EndUseOtherText);
                    $('#txtMaterial_Marketing_Name').val(this.Material_Marketing_Name);
                    $('#txtColors_Submitted').val(this.Color);
                    $('#txtGARMENT_SIZE_SUBMITTED').val(this.GARMENT_SIZE_SUBMITTED);
                    $('#txtFABRIC_CONSTRUCTION').val(this.FABRIC_CONSTRUCTION);
                    $('#txtTHREAD_STITCH_COUNT_STITCHES_PER_INCH').val(this.Thread_Count);
                    $('#txtFABRIC_WIDTH').val(this.Fabric_Width);
                    $('#txtGARMENT_WEIGHT_SWEATER').val(this.GARMENT_WEIGHT_SWEATER);
                    $('#txtGauge').val(this.Gauge);
                    $('#txtYarn_Size').val(this.YARN_SIZE);

                    var Fabric_Weight = this.Fabric_Weight
                    $("#ChkFABRIC_WEIGHT").val(Fabric_Weight).prop('checked', true);
                    $('#txtFabric_ORIGINAL').val(this.Fabric_ORIGINAL);

                    var WashType = this.WashType
                    $("#ChkAfter_Wash").val(WashType).prop('checked', true);
                    $('#txtAfter_Wash').val(this.WashType_text);

                    var FABRICWEIGHT = this.FillWeightgmorozyd;
                    $.each($("input[name='FABRICWEIGHT']"), function () {
                        var SVale = "~" + $(this).val() + "~";
                        if (FABRICWEIGHT.toString().indexOf(SVale) != -1)
                            $(this).prop('checked', true);
                    });

                    var PrintDyeType = this.FabricDyed;
                    $.each($("input[name='PrintDyeType']"), function () {
                        var SVale = "~" + $(this).val() + "~";
                        if (PrintDyeType.toString().indexOf(SVale) != -1)
                            $(this).prop('checked', true);
                    });

                    $('#TxtPrintDyeTypeOther').val(this.PrintDyeTypeOther);

                    var Finish1 = this.FINISHING;
                    $.each($("input[name='Finish1']"), function () {
                        var SVale = "~" + $(this).val() + "~";
                        if (Finish1.toString().indexOf(SVale) != -1)
                            $(this).prop('checked', true);
                    });

                    var Finish2 = this.Finishing1;
                    $.each($("input[name='Finish2']"), function () {
                        var SVale = "~" + $(this).val() + "~";
                        if (Finish2.toString().indexOf(SVale) != -1) {
                            $(this).prop('checked', true);
                        }
                    });

                

                    $('#txtWaterRepellentResistantOther').val(this.WaterRepellentResistantOther);
                    $('#txtFlameRetardantOther').val(this.FlameRetardantOther);
                    $('#TxtFiberContentLabel').val(this.Fiber_Content);
                    $('#TxtCare_Instruction').val(this.CareInstruction);


                    var STAGEOFTESTING = this.Invoice_State;
                    $.each($("input[name='STAGEOFTESTING']"), function () {
                        var SVale = "~" + $(this).val() + "~";
                        if (STAGEOFTESTING.toString().indexOf(SVale) != -1)
                            $(this).prop('checked', true);
                    });


                    var TESTREQUIRED1 = this.TESTREQUIRED1;
                    $.each($("input[name='TestRequired1']"), function () {
                        var SVale = "~" + $(this).val() + "~";
                        if (TESTREQUIRED1.toString().indexOf(SVale) != -1)
                            $(this).prop('checked', true);
                    });

                    var TESTREQUIRED2 = this.TESTREQUIRED2;
                    $.each($("input[name='TestRequired2']"), function () {
                        var SVale = "~" + $(this).val() + "~";
                        if (TESTREQUIRED2.toString().indexOf(SVale) != -1)
                            $(this).prop('checked', true);
                    });



                    $('#TxtGarmentTest5Launderings').val(this.TESTREQUIRED1_Text1);
                    $('#TxtGarmentTest20Launderings').val(this.TESTREQUIRED1_Text2);
                    $('#TxtAdditionalcolorsListpreviousreportnumberOther').val(this.TESTREQUIRED1_Text3);
                    $('#TxtTestRequiredOther').val(this.TESTREQUIRED1_Text4);
                    $('#TxtTestRequiredRetestPreviousReportNumberOther').val(this.TESTREQUIRED1_Text5)
                    $('#TxtTestRequiredAdditionalReferenceInformation').val(this.TESTREQUIRED1_Text6);
                    $('#TxtTestRequiredTechniqueusedtoimprovethefailure').val(this.TESTREQUIRED1_Text7);
                    $('#TxtGarmentTestDimensionalStability').val(this.TESTREQUIRED2_Text1);



                    var ReturnSample = this.ReturnSample
                    $("input[name='ReturnSample']").val(ReturnSample).prop('checked', true);

                    $('#TxtPRODUCTINFORMATIONFORGCCPlaceofManufacture').val(this.PRODUCTINFORMATIONFORGCCPlaceofManufacture);
                    $('#TxtPRODUCTINFORMATIONDateofManufacture').val(this.DateofManufacture);
                    $('#TxtPRODUCTINFORMATIONCountryofOrigin').val(this.Country_of_Origin);
                    $('#TxtBILLINGINFORMATIONBilltoCompany').val(this.BILLING_BilltoCompany);
                    $('#TxtBILLINGINFORMATIONContactPerson').val(this.BILLING_ContactPerson);
                    $('#TxtBILLINGINFORMATIONAddress').val(this.BILLING_Address);
                    $('#TxtBILLINGINFORMATIONPhone').val(this.BILLING_Phone);
                    $('#TxtBILLINGINFORMATIONEmail').val(this.BILLING_Email);
                    $('#TxtBILLINGINFORMATIONFax').val(this.BILLING_Fax);



                    $("#BtnSave").val("Update");
                    $("#DVOpenDialog").dialog('close');

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
    });

    $("#BtnPrint").click(function () {
        PrintReport();
    });


});
function PrintReport() {

    var ReportType = GetSelectedValue("dvReportType");

    var ReportURL = "/Reports/ReportGetData.aspx?Request_No=" + $("#txtRequestNo").val() + "&ReportName=Testing_Request&ReportType=" + ReportType;
    window.open(ReportURL, 'ModalPopUp', 'width=900,height=1000,left=200,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');
}
function Get_Nordstrom_GridData() {

    var GridJdata = new Array();
    var ArrCount = 0;

    var FABRICWEIGHT = "";
    $.each($("input[name='FABRICWEIGHT']:checked"), function () {
        FABRICWEIGHT = FABRICWEIGHT + '~' + $(this).val() + "~,";
    });

    var PrintDyeType = "";
    $.each($("input[name='PrintDyeType']:checked"), function () {
        PrintDyeType = PrintDyeType + '~' + $(this).val() + "~,";
    });

    var FINISHING = "";
    $.each($("input[name='Finish1']:checked"), function () {
        FINISHING = FINISHING + '~' + $(this).val() + "~,";
    });


    var Finish2 = "";
    $.each($("input[name='Finish2']:checked"), function () {
        Finish2 = Finish2 + '~' + $(this).val() + "~,";
    });

    var STAGEOFTESTING = "";
    $.each($("input[name='STAGEOFTESTING']:checked"), function () {
        STAGEOFTESTING = STAGEOFTESTING + '~' + $(this).val() + "~,";
    });
    var TESTREQUIRED1 = "";
    $.each($("input[name='TestRequired1']:checked"), function () {
        TESTREQUIRED1 = TESTREQUIRED1 + '~' + $(this).val() + "~,";
    });

    var TESTREQUIRED2 = "";
    $.each($("input[name='TestRequired2']:checked"), function () {
        TESTREQUIRED2 = TESTREQUIRED2 + '~' + $(this).val() + "~,";
    });

    var TESTREQUIRED3 = "";
    $.each($("input[name='TestRequired2']:checked"), function () {
        TESTREQUIRED3 = TESTREQUIRED3 + '~' + $(this).val() + "~,";
    });



    GridJdata[ArrCount] = {

        "Buyer": GetSelectedValue("Dv_Buyer")
        , "Style": GetSelectedItemfromDropDown("Dv_Style")
        , "KeyNo": GetSelectedItemfromDropDown("Dv_KeyNo")
        , "Brand": $('#txtBand').val()
        , "Division": $('#txtDivision').val()
        , "ServiceRequired": GetSelectedValue("Dv_ServiceRequired")
        , "Season": $('#txtSeason').val()

        , "Submitter_Recipients": $('#txtSubmitter').val()
        , "Submitter_Telephone": $('#txtSubmitter_Contact').val()
        , "SubmitterEmail": $('#txtEmail_Address').val()
        , "Submitter_Phone": $('#txtSubmitter_Phone').val()
        , "SubmitterAdd1": $('#txt_Submitter_Address').val()
        , "SubmitterAdd2": $('#txt_Submitter_Address2').val()
        , "NPGContactProductDeveloper": $('#txtNPGContactProductDeveloper').val()
        , "NPGContactNPSNumber": $('#txtNPGContactNPSNumber').val()
        , "NPGContactother": $('#txtNPGContactother').val()
        , "Category": GetSelectedValue("DDLSourcingCategory")
        , "NPGDepartment1": GetSelectedValue("DDLNPGDepartment1")
        , "NPGDepartmentOther1": $('#txtNPGDepartmentOther1').val()
        , "LNPGDepartment2": GetSelectedValue("DDLNPGDepartment2")
        , "NPGDepartmentOther2": $('#txtNPGDepartmentOther2').val()
        , "NPGDepartment3": GetSelectedValue("DDLNPGDepartment3")
        , "NPGDepartmentOther3": $('#txtNPGDepartmentOther3').val()

        , "LabelNameEGCalibrateCaslonMakeModeletc": $('#txtLabelNameEGCalibrateCaslonMakeModeletc').val()
        , "SECONDARY_STYLE": $('#txtRetailStyleNumber').val()
        , "PONumbermultiple": $('#txtPONumbermultiple').val()
        , "PONumbermultipleOthers": $('#txtPONumbermultipleOthers').val()
        , "ShipmentDate": $('#txtShipDate').val()
        , "SeasonYear": $('#txtSeasonYear').val()
        , "AgentType": GetSelectedValue("DDlAgentType")
        , "AgentName": $('#txtAgent_Name').val()
        , "AGENT_EMAIL": $('#txtAgent_Email').val()
        , "Manufacturer": $('#txtManufacturer_Name').val()
        , "RMSNumber": $('#txtRMSNumber').val()
        , "MANUFACTURERCONTACTNAME": $('#txtMANUFACTURERCONTACTNAME').val()
        , "Fabric_Supplier": $('#txtSupplierName').val()
        , "MANUFACTURER_EMAILID": $('#txtMANUFACTURER_EMAILID').val()
        , "FactoryName": $('#txtFACTORYNAME').val()
        , "Factory_ID": $('#txtFACTORYRMSNUMBER').val()
        , "FACTORYCONTACTNAME": $('#txtFACTORYCONTACTNAME').val()
        , "FACTORYEMAILID": $('#txtFACTORYEMAILID').val()
        , "FactoryAddress": $('#txtFactoryAddress').val()
        , "FactoryAddressCITY": $('#txtFactoryAddressCITY').val()
        , "FactoryAddressState": $('#txtFactoryAddressState').val()
        , "FactoryAddressCOUNTRY": $('#txtFactoryAddressCOUNTRY').val()
        , "FactoryAddressPOSTALCODE": $('#txtFactoryAddressPOSTALCODE').val()
        , "PrimaryMaterialArticleNo": $('#txtMaterialTrimSupplierName').val()
        , "TrimArticleSupplier": $('#txtMaterial_Trim_Supplier_Article_Number').val()

        , "Sample_Desc": $('#txtProduct_Description').val()
        , "EndUseOtherText": $('#txtENDUSE_PANT_JACKET_LINING').val()
        , "Material_Marketing_Name": $('#txtMaterial_Marketing_Name').val()
        , "Color": $('#txtColors_Submitted').val()
        , "GARMENT_SIZE_SUBMITTED": $('#txtGARMENT_SIZE_SUBMITTED').val()
        , "FABRIC_CONSTRUCTION": $('#txtFABRIC_CONSTRUCTION').val()
        , "Thread_Count": $('#txtTHREAD_STITCH_COUNT_STITCHES_PER_INCH').val()
        , "Fabric_Width": $('#txtFABRIC_WIDTH').val()
        , "GARMENT_WEIGHT_SWEATER": $('#txtGARMENT_WEIGHT_SWEATER').val()
        , "Gauge": $('#txtGauge').val()
        , "YARN_SIZE": $('#txtYarn_Size').val()
        , "Fabric_Weight": ($('#ChkFABRIC_WEIGHT').prop('checked') == true ? '1' : '0')
        , "Fabric_ORIGINAL": $('#txtFabric_ORIGINAL').val()
        , "WashType": ($('#ChkAfter_Wash').prop('checked') == true ? '1' : '0')
        , "WashType_text": $('#txtAfter_Wash').val()
        , "FillWeightgmorozyd": FABRICWEIGHT
        , "FabricDyed": PrintDyeType
        , "PrintDyeTypeOther": $('#TxtPrintDyeTypeOther').val()
        , "FINISHING": FINISHING

        , "Finishing1": Finish2

        , "WaterRepellentResistantOther": $('#txtWaterRepellentResistantOther').val()
        , "FlameRetardantOther": $('#txtFlameRetardantOther').val()
        , "Fiber_Content": $('#TxtFiberContentLabel').val()
        , "CareInstruction": $('#TxtCare_Instruction').val()

        , "Invoice_State": STAGEOFTESTING
        , "TESTREQUIRED1": TESTREQUIRED1
        , "TESTREQUIRED2": TESTREQUIRED2

        , "TESTREQUIRED1_Text1": $('#TxtGarmentTest5Launderings').val()
        , "TESTREQUIRED1_Text2": $('#TxtGarmentTest20Launderings').val()
        , "TESTREQUIRED1_Text3": $('#TxtAdditionalcolorsListpreviousreportnumberOther').val()
        , "TESTREQUIRED1_Text4": $('#TxtTestRequiredOther').val()
        , "TESTREQUIRED1_Text5": $('#TxtTestRequiredRetestPreviousReportNumberOther').val()
        , "TESTREQUIRED1_Text6": $('#TxtTestRequiredAdditionalReferenceInformation').val()
        , "TESTREQUIRED1_Text7": $('#TxtTestRequiredTechniqueusedtoimprovethefailure').val()

        , "TESTREQUIRED2_Text1": $('#TxtGarmentTestDimensionalStability').val()

        , "ReturnSample": $("input[name='ReturnSample']:checked").val()

        , "PRODUCTINFORMATIONFORGCCPlaceofManufacture": $('#TxtPRODUCTINFORMATIONFORGCCPlaceofManufacture').val()
        , "DateofManufacture": $('#TxtPRODUCTINFORMATIONDateofManufacture').val()
        , "Country_of_Origin": $('#TxtPRODUCTINFORMATIONCountryofOrigin').val()
        , "BILLING_BilltoCompany": $('#TxtBILLINGINFORMATIONBilltoCompany').val()
        , "BILLING_ContactPerson": $('#TxtBILLINGINFORMATIONContactPerson').val()
        , "BILLING_Address": $('#TxtBILLINGINFORMATIONAddress').val()
        , "BILLING_Phone": $('#TxtBILLINGINFORMATIONPhone').val()
        , "BILLING_Email": $('#TxtBILLINGINFORMATIONEmail').val()
        , "BILLING_Fax": $('#TxtBILLINGINFORMATIONFax').val()


    }
    ArrCount += 1;
    return GridJdata;
}
function BindOrderDetail(KeyNo) {

    $.ajax({
        type: "GET",
        url: URL + "/BindOrderDetail",
        contentType: "application/json; charset=utf-8",
        data: { KeyNo: JSON.stringify(KeyNo) },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                $("#txtBand").val(this.Brand);
                $("#txtDivision").val(this.Division);
                $("#txtSeason").val(this.Season);
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}
function OnLoadCallMethod(CompCode, LoginName) {
    $("#HCompCode").val(CompCode);
    $("#HLoginName").val(LoginName);
    GenerateRequestNo();

    var jsonReportType = [{ DataID: "Class_Chico", DataValue: "Chico" }
       , { DataID: "Class_JILL", DataValue: "J-JILL" }
       , { DataID: "Class_JCREW", DataValue: "J. CREW" }
       , { DataID: "Class_A_and_F", DataValue: "A&F" }
       , { DataID: "Class_Belk_Trim", DataValue: "Belk TRIM" }
       , { DataID: "Class_Belk_Apparel", DataValue: "Belk APPAREL" }
       , { DataID: "Class_Nordstrom", DataValue: "Nordstrom" }
    ]


    $("#dvReportType").igCombo({
        width: 193, height: 28, enableClearButton: false, mode: "dropdown", dataSource: jsonReportType,
        textKey: "DataValue",
        valueKey: "DataID",
        initialSelectedItems:
          [
              { value: "Class_Nordstrom" },
          ],
    });

    BindBuyer("Class_Nordstrom");

    $("#dvReportType").igCombo({ disabled: true, });

    $(document).delegate("#dvReportType", "igcomboselectionchanged", function (evt, ui) {
        var ReportType = "0";
        ReportType = GetSelectedValue("dvReportType");
        //$(".Class_AF").hide();
        //$(".Class_Chico").hide();
        //$(".Class_JCREW").hide();

        $("." + ReportType).show();

        if (ReportType == "Class_A_and_F")
            window.location.href = '/ExportOrder/Entry/TestingReport/Default2.aspx';
        else if (ReportType != "Class_A_and_F")
            window.location.href = '/ExportOrder/Entry/TestingReport/Default.aspx?ReportClass=' + ReportType;





        var jsonPurchaseData = [{ DataValue: "Regular", DataID: "Regular" }
              , { DataValue: "Express**(40% surcharge) (3 day)", DataID: "Express**(40% surcharge) (3 day)" }
              , { DataValue: "Priority**(100% surcharge) (24 hr)", DataID: "Priority**(100% surcharge) (24 hr)" }]


        $("#Dv_ServiceRequired").igCombo({
            width: 193, height: 28, enableClearButton: false, mode: "dropdown", dataSource: jsonPurchaseData,
            textKey: "DataValue",
            dropDownWidth: 400,
            valueKey: "DataID",
        });

    });


}
function BindOpenGrid() {

    var Compcode = $("#HCompCode").val();
    var ReqestNo = $("#TxtSearchReqEdit").val().trim();
    var StyleNo = $("#TxtSearchReqStyle").val().trim();

    var ReportType = GetSelectedValue("dvReportType");

    $('#TblTReqOpen').jqGrid('GridUnload');
    $("#TblTReqOpen").jqGrid({
        url: URL + "/BindSearch",
        mtype: 'POST',
        datatype: 'json',
        loadonce: false,
        serializeGridData: function (getData) {

            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            Compcode: Compcode, ReqestNo: ReqestNo, StyleNo: StyleNo, ReportType: ReportType
        },
        colNames: ['', 'Request No#', 'Request Date', 'Buyer', 'Style', 'Key Number'],
        colModel: [
                    { name: 'Select', index: 'Select', align: 'center', width: 15, formatter: ChkSelect },
                    { name: 'Request_No', index: 'Request_No', align: 'left', width: 100 },
                    { name: 'Request_dt', index: 'Request_dt', align: 'left', width: 100 },
                    { name: 'Buyer', index: 'Buyer', align: 'left', width: 100 },
                    { name: 'STYLENO', index: 'STYLENO', align: 'left', width: 100 },
                    { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 100 },
        ],
        rowNum: 50,
        height: 230,
        width: 730,
        sortorder: 'desc',
        viewrecords: true,
        gridview: true,
        sortable: false,
        cmTemplate: { sortable: false },
        onSelectRow: function (ids, e) {
            $('#ChkSelect-' + ids).prop('checked', true);
        },
        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
        },
        afterEditCell: function (id, name, val, IRow, ICol) {
            saverow = IRow;
            savecol = ICol;
        },
    });

}
function OpenEditDialog() {
    BindLocalEditReq();

    $("#DVOpenDialog").dialog({
        autoOpen: true,
        modal: true,
        draggable: false,
        resizable: false,
        width: 780,
        height: 370,
        position: ['center', 'center'],
        title: 'Open Request',
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
}
function BindLocalEditReq() {

    $('#TblTReqOpen').jqGrid('GridUnload');
    $("#TblTReqOpen").jqGrid({
        datatype: "local",
        colNames: ['', 'Request No#', 'Request Date', 'Buyer', 'Style', 'Key Number'],
        colModel: [
                    { name: 'Select', index: 'Select', align: 'center', width: 15, formatter: ChkSelect },
                    { name: 'Request_No', index: 'Request_No', align: 'left', width: 100 },
                    { name: 'Request_dt', index: 'Request_dt', align: 'left', width: 100 },
                    { name: 'Buyer', index: 'Buyer', align: 'left', width: 100 },
                    { name: 'STYLENO', index: 'STYLENO', align: 'left', width: 100 },
                    { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 100 },
        ],
        height: 230,
        width: 740,
        rowNum: 40,
        rowList: [40, 80, 120, 300, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {
        },
    });

}
function ChkSelect(cellvalue, options, rowObject) {
    return '<input type="radio" class="CChildBox" id="ChkSelect-' + options.rowId + '" name="CheckSelect" >';
}
function GenerateRequestNo() {

    var CompCode = $("#HCompCode").val();
    var Requestdate = $("#txtRequestdate").val();

    $.ajax({
        type: 'POST',
        url: URL + "/GenerateRequestNo",
        data: "{ CompCode:" + JSON.stringify(CompCode) + ",Date:" + JSON.stringify(Requestdate) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            $("#txtRequestNo").val(response.d);
        }
    });
}
function GetSelectedValue(Dropdown) {

    var SelectedValue = '0';
    var items = $("#" + Dropdown).igCombo('selectedItems');

    if (items != null) {
        $.each(items, function (index) {

            SelectedValue = items[index].data.DataID;
        });
    }
    return SelectedValue;
}
function GetSelectedItemfromDropDown(Dropdown) {


    var items = $("#" + Dropdown).igCombo('selectedItems');

    var checkedItems = "";
    var checkedText = "0";
    if (items != null) {
        $.each(items, function (index) {
            if (Dropdown == "Dv_Reference" || Dropdown == "Dv_Fabric" || Dropdown == "Dv_Print" || Dropdown == "Dv_Quality" || Dropdown == "Dv_Colour")
                checkedItems += items[index].data.DataId + ",";
            else
                checkedItems += items[index].data.DataID + ",";
            checkedText += items[index].data.DataValue.trim() + ",";
        });
        $("#" + Dropdown).attr('title', checkedText);
    }
    if (checkedItems == "")
        checkedItems = "0";

    return checkedItems;
}
function BindBuyer(ReportType) {

    $.ajax(
    {
        type: "GET",
        url: "Default.aspx/BindBuyer",
        contentType: "application/json; charset=utf-8",
        data: {
            BindType: JSON.stringify(ReportType)
        },
        dataType: "json",
        async: true, // Back Space problem load error page when false it
        success: function (response) {

            var sou = response.d;
            var options = {
                dataSource: sou,
                width: 193,
                height: 28,
                dropDownWidth: 250,
                dropDownHeight: 400,
                textKey: "DataValue",
                valueKey: "DataID",
                filteringType: "local",
                visibleItemsCount: 15,
                filteringCondition: "startsWith",
                autoSelectFirstMatch: false,
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                multiSelection: {
                    enabled: false,
                    showCheckboxes: false,
                },
                locale: { placeHolder: "Select Buyer" }
            };

            $("#Dv_Buyer").igCombo(options);

            $(document).delegate("#Dv_Buyer", "igcomboselectionchanged", function (evt, ui) {
                var Buyer = "0";
                Buyer = GetSelectedValue("Dv_Buyer");
                BindApiMultiStyle("Dv_Style", '', Buyer, 0, 3, { checkboxes: true, width: 193, height: 28, dropDownHeight: 500, placeHolder: "Select Style" });
            });


        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindDropDown() {
    var jsonSourcingCategory = [
       { DataID: "Bras", DataValue: "Bras" },
       { DataID: "Knit Blazer", DataValue: "Knit Blazer" },
       { DataID: "Knit Bottoms", DataValue: "Knit Bottoms" },
       { DataID: "Knit Dresses", DataValue: "Knit Dresses" },
       { DataID: "Knit Robes", DataValue: "Knit Robes" },
       { DataID: "Knit Sleepwear", DataValue: "Knit Sleepwear" },
       { DataID: "Knit Top", DataValue: "Knit Top" },
       { DataID: "Knit Undergarments", DataValue: "Knit Undergarments" },
       { DataID: "Leather", DataValue: "Leather" },
       { DataID: "Outerwear Knit", DataValue: "Outerwear Knit" },
       { DataID: "Outerwear Woven", DataValue: "Outerwear Woven" },
       { DataID: "Sweaters Cut and Sew", DataValue: "Sweaters Cut and Sew" },
       { DataID: "Sweaters Fully Fashioned", DataValue: "Sweaters Fully Fashioned" },
       { DataID: "Woven Blazers", DataValue: "Woven Blazers" },
       { DataID: "Woven Bottoms", DataValue: "Woven Bottoms" },
       { DataID: "Woven Bottoms Denim", DataValue: "Woven Bottoms Denim" },
       { DataID: "Woven Dresses", DataValue: "Woven Dresses" },
       { DataID: "Woven Robes", DataValue: "Woven Robes" },
       { DataID: "Woven Sleepwear", DataValue: "Woven Sleepwear" },
       { DataID: "Woven Suits", DataValue: "Woven Suits" },
       { DataID: "Woven Tops", DataValue: "Woven Tops" },
       { DataID: "Woven Tops Dress Shirts", DataValue: "Woven Tops Dress Shirts" },
       { DataID: "Woven Undergarments", DataValue: "Woven Undergarments" },
       { DataID: "Other", DataValue: "Other" },
    ]


    $("#DDLSourcingCategory").igCombo({
        width: 193, height: 28, enableClearButton: false,
        dataSource: jsonSourcingCategory,
        textKey: "DataValue",
        valueKey: "DataID",
        dropDownWidth: 300,
        dropDownHeight: 300,
        selectedIndex: -1,
        locale: { placeHolder: "Choose an item" }
    });


    var jsonNPGDepartment1 = [
        { DataID: "42, MENS NECKWEAR", DataValue: "42, MENS NECKWEAR" },
        { DataID: "75, RAIL", DataValue: "75, RAIL" },
        { DataID: "76, MENS CLOTHING", DataValue: "76, MENS CLOTHING" },
        { DataID: "77, MENS SPORTSWEAR", DataValue: "77, MENS SPORTSWEAR" },
        { DataID: "78, MENS DRESS SHIRTS", DataValue: "78, MENS DRESS SHIRTS" },
        { DataID: "80, RAIL BOTTOMS", DataValue: "80, RAIL BOTTOMS" },
        { DataID: "172, SP MEN SPORTSWR", DataValue: "172, SP MEN SPORTSWR" },
        { DataID: "173, SP SHRT/NECK", DataValue: "173, SP SHRT/NECK" },
        { DataID: "174, SP MENS SUITS", DataValue: "174, SP MENS SUITS" },
        { DataID: "258, SP MENS DENIM", DataValue: "258, SP MENS DENIM" },
        { DataID: "267, SP MN FURN", DataValue: "267, SP MN FURN" },
        { DataID: "536, MENS SPECIALIZED", DataValue: "536, MENS SPECIALIZED" },
        { DataID: "588, MENS PERFORMANCE", DataValue: "588, MENS PERFORMANCE" },
        { DataID: "590, MENS MODERN", DataValue: "590, MENS MODERN" },
        { DataID: "596, SP MENS ACTIVE", DataValue: "596, SP MENS ACTIVE" },
        { DataID: "617, SP MENS OUTERWR", DataValue: "617, SP MENS OUTERWR" },
        { DataID: "618, SP MEN SRF/SKT", DataValue: "618, SP MEN SRF/SKT" },
        { DataID: "693, BETTER SW/CL", DataValue: "693, BETTER SW/CL" },
        { DataID: "Other", DataValue: "Other" },

    ]

    $("#DDLNPGDepartment1").igCombo({
        width: 193, height: 28, enableClearButton: false,
        dataSource: jsonNPGDepartment1,
        textKey: "DataValue",
        valueKey: "DataID",
        dropDownWidth: 300,
        dropDownHeight: 300,
        selectedIndex: -1,
        locale: { placeHolder: "Choose an item" }
    });


    var jsonNPGDepartment2 = [
         { DataID: "2, COATS", DataValue: "2, COATS" },
        { DataID: "9, DAYTIME DRESSES", DataValue: "9, DAYTIME DRESSES" },
        { DataID: "11, CLASSIC BRIDGE", DataValue: "11, CLASSIC BRIDGE" },
        { DataID: "14, INDIVIDUALIST", DataValue: "14, INDIVIDUALIST" },
        { DataID: "39, PETITE DAY DRESSES", DataValue: "39, PETITE DAY DRESSES" },
        { DataID: "46, POV NPG", DataValue: "46, POV NPG" },
        { DataID: "82, PROGRESSIV DSGN COLL", DataValue: "82, PROGRESSIV DSGN COLL" },
        { DataID: "83, BP BOTTOMS", DataValue: "83, BP BOTTOMS" },
        { DataID: "84, BP SPORTSWEAR", DataValue: "84, BP SPORTSWEAR" },
        { DataID: "85, SPECIAL OCCASION", DataValue: "85, SPECIAL OCCASION" },
        { DataID: "86, DESIGNER SPT COLLECT", DataValue: "86, DESIGNER SPT COLLECT" },
        { DataID: "87, DESIGNER 1", DataValue: "87, DESIGNER 1" },
        { DataID: "91, BP DRESS ITEMS", DataValue: "91, BP DRESS ITEMS" },
        { DataID: "92, PETITE SPRTSWR", DataValue: "92, PETITE SPRTSWR" },
        { DataID: "100, ENCORE SPORTSWEAR", DataValue: "100, ENCORE SPORTSWEAR" },
        { DataID: "114, ENCORE COATS", DataValue: "114, ENCORE COATS" },
        { DataID: "132, PETITE COATS", DataValue: "132, PETITE COATS" },
        { DataID: "134, ENCORE DRESSES", DataValue: "134, ENCORE DRESSES" },
        { DataID: "149, SP PL SPRTSW", DataValue: "149, SP PL SPRTSW" },
        { DataID: "149, SP PL SPRTSW w/o NPG ACTIVE", DataValue: "149, SP PL SPRTSW w/o NPG ACTIVE" },
        { DataID: "162, SP DRESSES", DataValue: "162, SP DRESSES" },
        { DataID: "164, SP MODERN/BETTER", DataValue: "164, SP MODERN/BETTER" },
        { DataID: "167, SP YC SPRTSWEAR", DataValue: "167, SP YC SPRTSWEAR" },
        { DataID: "169, SP BRIDGE SPTWR", DataValue: "169, SP BRIDGE SPTWR" },
        { DataID: "209, POV COLLECTION", DataValue: "209, POV COLLECTION" },
        { DataID: "243, SP COATS", DataValue: "243, SP COATS" },
        { DataID: "275, t.b.d. COLLECTN", DataValue: "275, t.b.d. COLLECTN" },
        { DataID: "287, SP DENIM", DataValue: "287, SP DENIM" },
        { DataID: "312, t.b.d. DENIM", DataValue: "312, t.b.d. DENIM" },
        { DataID: "472, MATERNITY", DataValue: "472, MATERNITY" },
        { DataID: "520, PETITE SPECIAL OCC", DataValue: "520, PETITE SPECIAL OCC" },
        { DataID: "528, BP BEAUTY", DataValue: "528, BP BEAUTY" },
        { DataID: "541, BRIDAL", DataValue: "541, BRIDAL" },
        { DataID: "549, BP UNDERCOVER", DataValue: "549, BP UNDERCOVER" },
        { DataID: "567, NEW SAVVY", DataValue: "567, NEW SAVVY" },
        { DataID: "573, SP ADV SPORTSWR", DataValue: "573, SP ADV SPORTSWR" },
        { DataID: "579, t.b.d. ADVANCED", DataValue: "579, t.b.d. ADVANCED" },
        { DataID: "586, t.b.d. CASUAL", DataValue: "586, t.b.d. CASUAL" },
        { DataID: "591, SP PETITES", DataValue: "591, SP PETITES" },
        { DataID: "595, SP YC DRESSES", DataValue: "595, SP YC DRESSES" },
        { DataID: "597, SP UT BETTER", DataValue: "597, SP UT BETTER" },
        { DataID: "614, DESIGNR EVENING", DataValue: "614, DESIGNR EVENING" },
        { DataID: "619, SP DESIGNER", DataValue: "619, SP DESIGNER" },
        { DataID: "630, DESIGNER 2", DataValue: "630, DESIGNER 2" },
        { DataID: "Other", DataValue: "Other" },


    ]

    $("#DDLNPGDepartment2").igCombo({
        width: 193, height: 28, enableClearButton: false,
        dataSource: jsonNPGDepartment2,
        textKey: "DataValue",
        valueKey: "DataID",
        dropDownWidth: 300,
        dropDownHeight: 300,
        selectedIndex: -1,
        locale: { placeHolder: "Choose an item" }
    });

    var jsonNPGDepartment3 = [
       { DataID: "8, SWIM WEAR", DataValue: "8, SWIM WEAR" },
        { DataID: "16, ACTIVEWEAR", DataValue: "16, ACTIVEWEAR" },
        { DataID: "22, INTIMATES", DataValue: "22, INTIMATES" },
        { DataID: "53, SLEEPWEAR", DataValue: "53, SLEEPWEAR" },
        { DataID: "143, SP DAYWEAR", DataValue: "143, SP DAYWEAR" },
        { DataID: "149, NPG SP ACTIVE PLUS", DataValue: "149, NPG SP ACTIVE PLUS" },
        { DataID: "163, SP ACTIVE", DataValue: "163, SP ACTIVE" },
        { DataID: "180, FOUNDATIONS", DataValue: "180, FOUNDATIONS" },
        { DataID: "594, SP SLEEPWEAR", DataValue: "594, SP SLEEPWEAR" },
        { DataID: "623, SP WM SWIM/SURF", DataValue: "623, SP WM SWIM/SURF" },
        { DataID: "631, PERF OUTERWEAR", DataValue: "631, PERF OUTERWEAR" },
        { DataID: "Other", DataValue: "Other" },



    ]

    $("#DDLNPGDepartment3").igCombo({
        width: 193, height: 28, enableClearButton: false,
        dataSource: jsonNPGDepartment3,
        textKey: "DataValue",
        valueKey: "DataID",
        dropDownWidth: 300,
        dropDownHeight: 300,
        selectedIndex: -1,
        locale: { placeHolder: "Choose an item" }
    });
    var jsonAgent = [
           { DataID: "DIRECT", DataValue: "DIRECT" },
           { DataID: "New Times", DataValue: "New Times" },
           { DataID: "Triburg", DataValue: "Triburg" },
    ]

    $("#DDlAgentType").igCombo({
        width: 193, height: 28, enableClearButton: false,
        dataSource: jsonAgent,
        textKey: "DataValue",
        valueKey: "DataID",
        dropDownWidth: 300,
        dropDownHeight: 300,
        selectedIndex: -1,
        locale: { placeHolder: "Choose an item" }
    });
}