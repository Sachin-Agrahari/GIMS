var URL = "Default4.aspx";

$(document).ready(function () {

    $('#txtRequestdate').datepicker({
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

    $('#TxtDateofManufacture').datepicker({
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

    var jsonFabricType = [{ DataID: "General", DataValue: "General" }
         , { DataID: "Delicate", DataValue: "Delicate" }
         , { DataID: "Denim", DataValue: "Denim" }
         , { DataID: "Flannel", DataValue: "Flannel" }
         , { DataID: "Lining", DataValue: "Lining" }
         , { DataID: "Silk", DataValue: "Silk" }
         , { DataID: "Swimwear", DataValue: "Swimwear" }
         , { DataID: "Tweed and Jacquard", DataValue: "Tweed and Jacquard" }]

    $("#dvFabricType").igCombo({
        width: 193, height: 28, enableClearButton: false, mode: "dropdown", dataSource: jsonFabricType,
        textKey: "DataValue",
        valueKey: "DataID",
    });

    var jsonPart_of_Animal_Origin = [{ DataID: "Yes", DataValue: "Yes" }
        , { DataID: "No", DataValue: "No" }]

    $("#dv_Part_of_Animal_Origin").igCombo({
        width: 193, height: 28, enableClearButton: false, mode: "dropdown", dataSource: jsonPart_of_Animal_Origin,
        textKey: "DataValue",
        valueKey: "DataID",
    });


    var jsonSpecialClaims = [{ DataID: "Yes", DataValue: "Yes" }
     , { DataID: "No", DataValue: "No" }]

    $("#dvSpecialClaims").igCombo({
        width: 100, height: 28, enableClearButton: false, mode: "dropdown", dataSource: jsonSpecialClaims,
        textKey: "DataValue",
        valueKey: "DataID",
    });

    //$(".Class_JILL").hide();
    //$(".Class_JCREW").hide();
    //$(".Class_Chico").show();


    $("#Dv_Style").igCombo({ width: 193, height: 28 });

    $("#Dv_KeyNo").igCombo({ width: 193, height: 28 });

    //  BindMultiPartyApi("Dv_Buyer", 0, { width: 193, height: 28, dropDownHeight: 500, placeHolder: "Select Buyer" });

    BindBuyer("Class_Belk_Trim");

    $(document).delegate("#Dv_Buyer", "igcomboselectionchanged", function (evt, ui) {
        var Buyer = "0";
        Buyer = GetSelectedValue("Dv_Buyer");
        BindApiMultiStyle("Dv_Style", '', Buyer, 0, 3, { checkboxes: true, width: 193, height: 28, dropDownHeight: 500,StyleType: 1, placeHolder: "Select Style" });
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

    var jsonFinishing = [{ DataValue: "WASHED", DataID: "WASHED" }
        , { DataValue: "NON-WASHED", DataID: "NON-WASHED" }]

    $("#dv_Finishing").igCombo({
        width: 193, height: 28, enableClearButton: false, mode: "dropdown", dataSource: jsonFinishing,
        textKey: "DataValue",
        valueKey: "DataID",
    });

    var jsonMaterial_type = [{ DataValue: "WOVEN", DataID: "WOVEN" }, { DataValue: "KNIT", DataID: "KNIT", }
        , { DataValue: "SWEATER", DataID: "SWEATER" }, { DataValue: "DENIM", DataID: "DENIM", }, { DataValue: "LEATHER", DataID: "LEATHER" }]

    $("#dv_Material_type").igCombo({
        width: 193, height: 28, enableClearButton: false, mode: "dropdown", dataSource: jsonMaterial_type,
        textKey: "DataValue",
        valueKey: "DataID",
    });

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

        var testing_Class = Get_Belk_GridData();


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
            data: "{ testing_Class:" + JSON.stringify(testing_Class) + ", RequestNo:" + JSON.stringify(RequestNo)
                + ",Requestdate:" + JSON.stringify(Requestdate) + ",CompCode:" + JSON.stringify(CompCode)
                + ",LoginName:" + JSON.stringify(LoginName) + ",Mode:" + JSON.stringify(Mode) + ",Report_Type:" + JSON.stringify(Report_Type) + "}",
            //data: {
            //    RequestNo: RequestNo, Requestdate: Requestdate, CompCode: CompCode, LoginName: LoginName
            //},
            dataType: "json",
            success: function (response) {
            //    alert(response.d);
                PrintReport();
                //$("input[type=text], textarea").val("");
                //$("input[type=checkbox]").prop('checked', false);
                $("#BtnSave").val("Save");
                GenerateRequestNo();
                location.reload();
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
                    BindApiMultiStyle("Dv_Style", '', Buyer, 0, 3, { checkboxes: true, width: 193, height: 28, dropDownHeight: 500, StyleType: 1, placeHolder: "Select Style" });
                    $("#Dv_Style").igCombo({ disabled: true, });

                    $("#txtRequestNo").val(this.Request_No);
                    $("#txtRequestdate").val(this.Request_dt);

                    $("#Dv_Buyer").igCombo("value", this.Buyer);

                    //var jsonStyle = [{ DataValue: this.StyleNo, DataID: this.Style }]

                    //$("#Dv_Style").igCombo({
                    //    width: 193, height: 28, dataSource: jsonStyle,
                    //    textKey: "DataValue",
                    //    valueKey: "DataID"
                    //});
                    // $("#Dv_Style").igCombo('value', 29675);



                    setTimeout(function () {
                        $("#Dv_Style").igCombo("value", array);
                    }, 1800);


                    //setTimeout(function () {
                    //    $("#Dv_Style").igCombo("value", StyleId);

                    //}, 1000);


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

                    $("#txtVendor_Name").val(this.VendorName);
                    $("#txtVendor_Email").val(this.VENDOR_EMAIL);
                    $("#txtVendor_Address").val(this.VENDOR_ADDRESS);
                    $("#txtVendor_Phone").val(this.VENDOR_PHONE);
                    $("#txtVendor_Country").val(this.VENDOR_COUNTRY);

                    $("#txtSeason").val(this.Season);

                    $("#txtSupplierName").val(this.Fabric_Supplier);
                    $("#txtSubmitter_Country").val(this.SUPPLIER_COUNTRY);
                    $("#txtSubmitter_Email").val(this.SUPPLIER_EMAIL);
                    $("#txtSupplier_Address").val(this.SUPPLIER_ADDRESS);
                    $("#txtSubmitter_PHONE").val(this.SUPPLIER_PHONE);

                    var Vendor_Information = this.Vendor_Information;
                    $.each($("input[name='ChkVendor_Information']"), function () {
                        var SVale = "~" + $(this).val() + "~";
                        if (Vendor_Information.toString().indexOf(SVale) != -1)
                            $(this).prop('checked', true);
                    });



                    var SubmittedBy = this.SubmittedBy;
                    $.each($("input[name='ChkSubmittedBy']"), function () {
                        var SVale = "~" + $(this).val() + "~";
                        if (SubmittedBy.toString().indexOf(SVale) != -1)
                            $(this).prop('checked', true);
                    });

                    var Return_Remained_Sample = this.Return_Remained_Sample
                    $("input[name=ChkReturnRemainedSample][value=" + Return_Remained_Sample + "]").attr('checked', 'checked');

                    var REPORT_DELIVERY_SERVICES = this.REPORT_DELIVERY_SERVICES                    
                    $("input[name=ChkReportDeliveryServices][value=" + REPORT_DELIVERY_SERVICES + "]").attr('checked', 'checked');

                    $("#txtADDITIONALNOTES").val(this.ADDITIONAL_NOTES);

                    $("#txtCorrection1").val(this.Correction1);
                    $("#txtCorrection2").val(this.Correction2);
                    $("#txtCorrection3").val(this.Correction3);

                    $("#txtRetestFailure1").val(this.RetestFailure1);
                    $("#txtRetestFailure2").val(this.RetestFailure2);
                    $("#txtRetestFailure3").val(this.RetestFailure3);


                    var PLASTICS = this.PLASTICS;
                    $("input[name=ChkPlastics][value=" + PLASTICS + "]").attr('checked', 'checked');

                    var PAINTS = this.PAINTS;
                    $("input[name=ChkPaint][value=" + PAINTS + "]").attr('checked', 'checked');

                    $("input[name=ChkRequiresAdditionalTestingtoConfirmPerformanceClaims][value=" + this.RequiresAdditionalTestingtoConfirmPerformanceClaims + "]").attr('checked', 'checked');



                    $("#txtColors_Submitted").val(this.Color);
                    $("#txtTrimDescription").val(this.TRIM_DESCRIPTION);
                    $("#txtTrimArtcile").val(this.TRIM_ARTCILE);

                    var Bill_Invoice_To = this.Bill_Invoice_To;
                    $.each($("input[name='ChkBill_Invoice_To']"), function () {
                        var SVale = "~" + $(this).val() + "~";
                        if (Bill_Invoice_To.toString().indexOf(SVale) != -1)
                            $(this).prop('checked', true);
                    });

                    var Testing_for_Nominated = this.Testing_for_Nominated
                    $("input[name='rdTestingforNominated']").val(Testing_for_Nominated).prop('checked', true);

                    var TESTREQUIRED1 = this.TESTREQUIRED1;
                    $.each($("input[name='ChkSpecification']"), function () {
                        var SVale = "~" + $(this).val() + "~";
                        if (TESTREQUIRED1.toString().indexOf(SVale) != -1)
                            $(this).prop('checked', true);
                    });

                    var TESTREQUIRED2 = this.TESTREQUIRED2;
                    $.each($("input[name='ChkTestType']"), function () {
                        var SVale = "~" + $(this).val() + "~";
                        if (TESTREQUIRED2.toString().indexOf(SVale) != -1)
                            $(this).prop('checked', true);
                    });

                    $("#txtTestTypeOther").val(this.TESTREQUIRED2_Text1);
                    $("#txtReferenceOriginal").val(this.REFERENCEORIGINAL);

                    var Trims = this.Trims;
                    $.each($("input[name='ChkSizeGroup']"), function () {
                        var SVale = "~" + $(this).val() + "~";
                        if (Trims.toString().indexOf(SVale) != -1)
                            $(this).prop('checked', true);
                    });

                    $("#txtTrimArtcile").val(this.TRIM_ARTCILE);
                    $("#txtTrimDescription").val(this.TRIM_DESCRIPTION);
     

                    $("#txtCountryofOrigin").val(this.Country_of_Origin);


                    $("#txtFiberContent").val(this.Fiber_Content);
                    $("#txtMaterialContent").val(this.MATERIAL_CONTENT);
                    $("#txtSize").val(this.YARN_SIZE);
                    $("#TxtPrimaryWeightgmorozyd2").val(this.Fabric_Weight);
                    $("#txtLength").val(this.LENGTH);
                    $("#txtWidth").val(this.Fabric_Width);
                    $("#txtThickness").val(this.THICKNESS);
                    $("#txtAdditionalTrimInformation").val(this.Additional_Trim_Information);

                    $("#txtTechnicalDesigner").val(this.TECHNICAL_MANAGER);

                    $("#TxtBrandManager").val(this.BRAND_MANAGER);
                    $("#TxtSourcingManager").val(this.SOURCING_MANAGER);


                    $("#txtSecondaryStyle").val(this.SECONDARY_STYLE);
                    $("#txtStyleDescription").val(this.Sample_Desc);
                    $("#txtDeptNo").val(this.DEPT_NO);

                    var AGENT_Yes_No = this.AGENT_Yes_No
                    $("#ChkAgent").val(AGENT_Yes_No).prop('checked', true);

                    var AGENT_IMPORTER_OF_RECORD = this.AGENT_IMPORTER_OF_RECORD
                    $("#ChkIMPORTEROFRECORD").val(AGENT_IMPORTER_OF_RECORD).prop('checked', true);

                    $("#txtPhone").val(this.Submitter_Phone);
                    $("#txtEmail").val(this.SubmitterEmail);
                    $("#txtNameofSubmitter").val(this.SubmitterRecpt);

                    var Trims = this.TESTREQUIRED3;
                    $.each($("input[name='ChkSampleType']"), function () {
                        var SVale = "~" + $(this).val() + "~";
                        if (Trims.toString().indexOf(SVale) != -1)
                            $(this).prop('checked', true);
                    });

                    var Trims = this.GarmentProductCategory;

                    $.each($("input[name='ChkGarmentProductCategory']"), function () {
                        var SVale = "~" + $(this).val() + "~";
                        if (Trims.toString().indexOf(SVale) != -1)
                            $(this).prop('checked', true);
                    });

                    $("#TxtDateofManufacture").val(this.DateofManufacture);
                    $("#TxtPrimaryMaterialArticleNo").val(this.PrimaryMaterialArticleNo);
                    $("#TxtPrimaryConstructionEPIPPIorWPICPI").val(this.PrimaryConstructionEPIPPIorWPICPI);
                    $("#TxtPrimaryFabricationknitwovenetc").val(this.PrimaryFabricationknitwovenetc);
                    $("#TxtLiningFiberFabricationknitwovenetc").val(this.LiningFiberFabricationknitwovenetc);
                    $("#TxtLiningFabricType1x1Ribjerseyetc").val(this.LiningFabricType1x1Ribjerseyetc);
                    $("#TxtLiningFabricWeightgmorozyd").val(this.LiningFabricWeightgmorozyd);
                    $("#TxtLiningFabricConstructionEPIPPIorWPICPI").val(this.LiningFabricConstructionEPIPPIorWPICPI);
                    $("#TxtSecondaryFiberContent").val(this.SecondaryFiberContent);
                    $("#TxtSecondaryFabricationknitwovenetc").val(this.SecondaryFabricationknitwovenetc);
                    $("#TxtSecondaryWeightgmorozyd2").val(this.SecondaryWeightgmorozyd2);
                    $("#TxtSecondaryConstructionEPIPPIorWPICPI").val(this.SecondaryConstructionEPIPPIorWPICPI);
                    $("#TxtSecondaryMaterialArticleNo").val(this.SecondaryMaterialArticleNo);
                    $("#TxtFillWeightgmorozyd").val(this.FillWeightgmorozyd);
                    $("#TxtTrimArticleSupplier").val(this.TrimArticleSupplier);
                    $("#TxtCareInstruction").val(this.CareInstruction);

                    var Trims = this.LeatherNatural;

                    $.each($("input[name='ChkLeatherNatural']"), function () {
                        var SVale = "~" + $(this).val() + "~";
                        if (Trims.toString().indexOf(SVale) != -1)
                            $(this).prop('checked', true);
                    });
                    
                 
                    $("#TxtRequiresAdditionalTestingtoConfirmPerformanceClaims_Test").val(this.RequiresAdditionalTestingtoConfirmPerformanceClaims_Test);

                    $("#TxtLiningMaterialArticleNo").val(this.LiningMaterialArticleNo);
                    $("#TxtSecondaryFabricType").val(this.SecondaryFabricType);
                    $('#TxtPrimaryFabricType').val(this.FabricType);
                    $('#TxtEndUse').val(this.ENDUSE);
                    $('#TxtWashType_text').val(this.WashType_text);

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
function Get_Belk_GridData() {

    var GridJdata = new Array();
    var ArrCount = 0;

    var SubmittedBy = "";
    $.each($("input[name='ChkSubmittedBy']:checked"), function () {
        SubmittedBy = SubmittedBy + '~' + $(this).val() + "~,";
    });


    var Bill_Invoice_To = "";
    $.each($("input[name='ChkBill_Invoice_To']:checked"), function () {
        Bill_Invoice_To = Bill_Invoice_To + '~' + $(this).val() + "~,";
    });

    var Vendor_Information = "";
    $.each($("input[name='ChkVendor_Information']:checked"), function () {
        Vendor_Information = Vendor_Information + '~' + $(this).val() + "~,";
    });

    var Specification = "";
    $.each($("input[name='ChkSpecification']:checked"), function () {
        Specification = Specification + '~' + $(this).val() + "~,";
    });

    var TestType = "";
    $.each($("input[name='ChkTestType']:checked"), function () {
        TestType = TestType + '~' + $(this).val() + "~,";
    });


    var SizeGroup = "";
    $.each($("input[name='ChkSizeGroup']:checked"), function () {
        SizeGroup = SizeGroup + '~' + $(this).val() + "~,";
    });

    var GarmentProductCategory = "";
    $.each($("input[name='ChkGarmentProductCategory']:checked"), function () {
        GarmentProductCategory = GarmentProductCategory + '~' + $(this).val() + "~,";
    });

    var LeatherNatural = "";
    $.each($("input[name='ChkLeatherNatural']:checked"), function () {
        LeatherNatural = LeatherNatural + '~' + $(this).val() + "~,";
    });

    var TESTREQUIRED3 = "";
    $.each($("input[name='ChkSampleType']:checked"), function () {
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
        , "Fabric_Supplier": $('#txtSupplierName').val()
        , "SUPPLIER_COUNTRY": $('#txtSubmitter_Country').val()
        , "SUPPLIER_EMAIL": $('#txtSubmitter_Email').val()
        , "SUPPLIER_ADDRESS": $('#txtSupplier_Address').val()
        , "SUPPLIER_PHONE": $('#txtSubmitter_PHONE').val()

        , "Vendor_Information": Vendor_Information
        , "VendorName": $('#txtVendor_Name').val()
        , "VENDOR_EMAIL": $('#txtVendor_Email').val()
        , "VENDOR_ADDRESS": $('#txtVendor_Address').val()
        , "VENDOR_PHONE": $('#txtVendor_Phone').val()
        , "VENDOR_COUNTRY": $('#txtVendor_Country').val()

        , "AGENT_Yes_No": ($('#ChkAgent').prop('checked') == true ? '1' : '0')
        , "AGENT_IMPORTER_OF_RECORD": ($('#ChkIMPORTEROFRECORD').prop('checked') == true ? '1' : '0')

        , "AgentName": $('#txtAgent_Name').val()
        , "AGENT_EMAIL": $('#txtAgent_Email').val()
        , "AGENT_PHONE": $('#txtAgent_Phone').val()
        , "AGENT_ADDRESS": $('#txtAgent_Address').val()
        , "AGENT_COUNTRY": $('#txtAgent_Country').val()

        , "Bill_Invoice_To": Bill_Invoice_To
        , "Testing_for_Nominated": $("input[name='rdTestingforNominated']:checked").val()

        , "TESTREQUIRED1": Specification
        , "TESTREQUIRED2": TestType
        , "TESTREQUIRED2_Text1": $('#txtTestTypeOther').val()
        , "REFERENCEORIGINAL": $('#txtReferenceOriginal').val()
        , "TRIMS": SizeGroup
        , "GarmentProductCategory": GarmentProductCategory

        , "TRIM_ARTCILE": $('#txtTrimArtcile').val()
        , "TRIM_DESCRIPTION": $('#txtTrimDescription').val()
        , "Color": $('#txtColors_Submitted').val()

        , "Fiber_Content": $('#txtFiberContent').val()
        , "PrimaryFabricationknitwovenetc": $('#TxtPrimaryFabricationknitwovenetc').val()
        , "FabricType": $('#TxtPrimaryFabricType').val()
        , "MATERIAL_CONTENT": $('#txtMaterialContent').val()
        , "YARN_SIZE": $('#txtSize').val()
        , "Fabric_Weight": $('#TxtPrimaryWeightgmorozyd2').val()
        , "PrimaryConstructionEPIPPIorWPICPI": $('#TxtPrimaryConstructionEPIPPIorWPICPI').val()
        , "PrimaryMaterialArticleNo": $('#TxtPrimaryMaterialArticleNo').val()
        , "LiningFiberFabricationknitwovenetc": $('#TxtLiningFiberFabricationknitwovenetc').val()
        , "LiningFabricType1x1Ribjerseyetc": $('#TxtLiningFabricType1x1Ribjerseyetc').val()
        , "LiningFabricWeightgmorozyd": $('#TxtLiningFabricWeightgmorozyd').val()
        , "LiningFabricConstructionEPIPPIorWPICPI": $('#TxtLiningFabricConstructionEPIPPIorWPICPI').val()

        , "SecondaryFiberContent": $('#TxtSecondaryFiberContent').val()
        , "SecondaryFabricationknitwovenetc": $('#TxtSecondaryFabricationknitwovenetc').val()
        , "SecondaryWeightgmorozyd2": $('#TxtSecondaryWeightgmorozyd2').val()
        , "SecondaryConstructionEPIPPIorWPICPI": $('#TxtSecondaryConstructionEPIPPIorWPICPI').val()
        , "SecondaryMaterialArticleNo": $('#TxtSecondaryMaterialArticleNo').val()
        , "FillWeightgmorozyd": $('#TxtFillWeightgmorozyd').val()
        , "TrimArticleSupplier": $('#TxtTrimArticleSupplier').val()
        , "CareInstruction": $('#TxtCareInstruction').val()
        , "WashType_text": $('#TxtWashType_text').val()
        , "LeatherNatural": LeatherNatural

        , "LENGTH": $('#txtLength').val()
        , "Fabric_Width": $('#txtWidth').val()
        , "THICKNESS": $('#txtThickness').val()
        , "PLASTICS": $("input[name='ChkPlastics']:checked").val()
        , "PAINTS": $("input[name='ChkPaint']:checked").val()
        , "RequiresAdditionalTestingtoConfirmPerformanceClaims": $("input[name='ChkRequiresAdditionalTestingtoConfirmPerformanceClaims']:checked").val() 
        , "RequiresAdditionalTestingtoConfirmPerformanceClaims_Test": $("#TxtRequiresAdditionalTestingtoConfirmPerformanceClaims_Test").val()

        , "Additional_Trim_Information": $('#txtAdditionalTrimInformation').val()
        , "SECONDARY_STYLE": $('#txtSecondaryStyle').val()
        , "Sample_Desc": $('#txtStyleDescription').val()
        , "DEPT_NO": $('#txtDeptNo').val()

        , "Country_of_Origin": $('#TxtCountryofOrigin').val()
        , "SOURCING_MANAGER": $('#TxtSourcingManager').val()
        , "BRAND_MANAGER": $('#TxtBrandManager').val()
        , "DateofManufacture": $('#TxtDateofManufacture').val()
        , "ENDUSE": $('#TxtEndUse').val()

        , "TECHNICAL_MANAGER": $('#txtTechnicalDesigner').val()

        , "RetestFailure1": $('#txtRetestFailure1').val()
        , "RetestFailure2": $('#txtRetestFailure2').val()
        , "RetestFailure3": $('#txtRetestFailure3').val()

        , "Correction1": $('#txtCorrection1').val()
        , "Correction2": $('#txtCorrection2').val()
        , "Correction3": $('#txtCorrection3').val()
        , "SecondaryFabricType": $("#TxtSecondaryFabricType").val()
        , "LiningMaterialArticleNo": $("#TxtLiningMaterialArticleNo").val()

        , "ADDITIONAL_NOTES": $('#txtADDITIONALNOTES').val()

        , "REPORT_DELIVERY_SERVICES": $("input[name='ChkReportDeliveryServices']:checked").val()
        , "Return_Remained_Sample": $("input[name='ChkReturnRemainedSample']:checked").val()
        , "SubmittedBy": SubmittedBy

        , "SubmitterRecpt": $('#txtNameofSubmitter').val()
        , "SubmitterEmail": $('#txtEmail').val()
        , "Submitter_Phone": $('#txtPhone').val()
        , "TESTREQUIRED3": TESTREQUIRED3
        , "Country_of_Origin": $("#txtCountryofOrigin").val()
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
    ]


    $("#dvReportType").igCombo({
        width: 193, height: 28, enableClearButton: false, mode: "dropdown", dataSource: jsonReportType,
        textKey: "DataValue",
        valueKey: "DataID",
        initialSelectedItems:
          [
              { value: "Class_Belk_Apparel" },
          ],
    });

    $("#dvReportType").igCombo({ disabled: true, });

    $(document).delegate("#dvReportType", "igcomboselectionchanged", function (evt, ui) {
        var ReportType = "0";
        ReportType = GetSelectedValue("dvReportType");
        //$(".Class_AF").hide();
        //$(".Class_Chico").hide();
        //$(".Class_JCREW").hide();

        $("." + ReportType).show();

        if (ReportType == "Class_Belk_Trim")
            window.location.href = '/ExportOrder/Entry/TestingReport/Default3.aspx';
        else if (ReportType == "Class_A_and_F")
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
                BindApiMultiStyle("Dv_Style", '', Buyer, 0, 3, { checkboxes: true, width: 193, height: 28, dropDownHeight: 500, StyleType: 1, placeHolder: "Select Style" });
            });


        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}