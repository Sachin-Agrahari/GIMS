var URL = "Default.aspx";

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

    $(".Class_JILL").hide();
    $(".Class_JCREW").hide();
    $(".Class_Chico").show();

   
    $("#Dv_Style").igCombo({
        width: 193, height: 28, multiSelection: {
            enabled: true,
            showCheckboxes: true,
        }
    });

    //$("#Dv_Buyer").igCombo({ width: 193, height: 28 });

    $("#Dv_KeyNo").igCombo({ width: 193, height: 28 });

    //BindBuyer("Class_Chico");
    //  BindMultiPartyApi("Dv_Buyer", 0, { width: 193, height: 28, dropDownHeight: 500, placeHolder: "Select Buyer" });
    
    $(document).delegate("#Dv_Style", "igcomboselectionchanged", function (evt, ui) {
        var Style = GetSelectedMultiValue("Dv_Style");
        BindMultiKeyNoApi('Dv_KeyNo', Style, 0, 0, { checkboxes: true, OrderType: 1, width: 193, height: 28, dropDownHeight: 500, placeHolder: "Select KeyNumber" });

        setTimeout(function () {
            var KeyNo = GetSelectedMultiValue("Dv_KeyNo");
            BindOrderDetail(KeyNo);
        }, 500);

    });

    $(document).delegate("#Dv_KeyNo", "igcomboselectionchanged", function (evt, ui) {
        var KeyNo = GetSelectedMultiValue("Dv_KeyNo");
        BindOrderDetail(KeyNo);
    });

    var jsonPurchaseData = [{ DataValue: "REGULAR (4 business days)", DataID: "REGULAR (4 business days)" }
    , { DataValue: "NEXT 3 BUSINESS DAY*(40% SURCHARGE)", DataID: "NEXT 3 BUSINESS DAY*(40% SURCHARGE)" }
    , { DataValue: "NEXT 2 BUSINESS DAY*(100% SURCHARGE)", DataID: "NEXT 2 BUSINESS DAY*(100% SURCHARGE)" }]

    if (GetSelectedValue("dvReportType") == "Class_JILL")
        jsonPurchaseData = [{ DataValue: "REGULAR", DataID: "REGULAR" }
        , { DataValue: "RUSH (40% SURCHARGE)", DataID: "RUSH (40% SURCHARGE)" }
        , { DataValue: "PRIORITY/24 HR (100% SURCHARGE)", DataID: "PRIORITY/24 HR (100% SURCHARGE)" }]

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
        var Dv_Style = GetSelectedMultiValue("Dv_Style");
        var Dv_KeyNo = GetSelectedMultiValue("Dv_KeyNo");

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

        var testing_Class = GetGridData();

        if (GetSelectedValue("dvReportType") == "Class_JILL")
            testing_Class = GetJillGridData();

        if (GetSelectedValue("dvReportType") == "Class_JCREW")
            testing_Class = GetGridJCREWData();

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
              //  alert(response.d);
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
                    BindApiMultiStyle("Dv_Style", '', Buyer, 0, 3, { checkboxes: true, width: 193, height: 28, dropDownHeight: 500, placeHolder: "Select Style" });
                    $("#Dv_Style").igCombo({ disabled: true, });


                    $("#txtRequestNo").val(this.Request_No);
                    $("#txtRequestdate").val(this.Request_dt);

                    $("#txtDateIn").val(this.DATE_IN);
                    $("#txtDue_Date").val(this.DUE_DATE);

                    $("#Dv_Buyer").igCombo("value", this.Buyer);


                    setTimeout(function () {
                        $("#Dv_Style").igCombo("value", array);
                    }, 1800);

                    //var jsonStyle = [{ DataValue: this.StyleNo, DataID: this.Style }]
                    //$("#Dv_Style").igCombo({
                    //    width: 193, height: 28, dataSource: jsonStyle,
                    //    textKey: "DataValue",
                    //    valueKey: "DataID"
                    //});
                    //$("#Dv_Style").igCombo("value", this.Style);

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

                    if (this.ReturnSample == "1")
                        $('#ChkReturnSample').prop('checked', true);

                    $("#txtSubmitter").val(this.SubmitterRecpt);
                    $("#txtSubmitter_Email").val(this.SubmitterEmail);
                    $("#txtSubmitter_Address1").val(this.SubmitterAdd1);
                    $("#txtSubmitter_Address2").val(this.SubmitterAdd2);
                    $("#txtSubmitter_telephone").val(this.SubmitterTelephone);
                    $("#txtSubmitter_FAX").val(this.SubmitterFax);

                    if (this.Invoice_To_YesNo == "1")
                        $('#ChkInvoice_To_YesNo').prop('checked', true);

                    $("#txtInvoice_Submitter").val(this.Invoice_Company);
                    $("#txtInvoice_Submitter_Email").val(this.Invoice_Email);
                    $("#txtInvoice_Contact_Person").val(this.Invoice_Contact_Person);
                    $("#txtInvoice_Submitter_Address").val(this.Invoice_Add);
                    $("#txtInvoice_Submitter_telephone").val(this.Invoice_Tel);
                    $("#txtInvoice_Submitter_FAX").val(this.Invoice_Fax);
                    $("#txtFactory_Name").val(this.FactoryName);
                    $("#txtFactory_ID").val(this.Factory_ID);
                    $("#txtVendor_Name").val(this.VendorName);
                    $("#txtVendor_ID").val(this.Vendor_ID);
                    $("#txtAgent_Name").val(this.AgentName);
                    $("#txtAgent_ID").val(this.Agent_ID);



                    $("#txtSample_desc").val(this.Sample_Desc);
                    $("#txtFabric_supplier").val(this.Fabric_Supplier);
                    $("#txtFiber_Content").val(this.Fiber_Content);
                    $("#txtFabric_Id").val(this.Fabric_ID);

                    $("#txtColor").val(this.Color);
                    $("#txtFabric_garment_weight").val(this.Fabric_Weight);
                    $("#txtCountry_of_origin").val(this.Color_Of_Origin);
                    $("#txtThread_Count").val(this.Thread_Count);

                    $("#txtCare_code").val(this.Care_Code);

                    $("#dv_Finishing").igCombo("value", this.FINISHING);
                    $("#dv_Material_type").igCombo("value", this.Material_Type);

                    $("#txtDepatment").val(this.Department);

                    $("#txtSeason").val(this.Season);
                    $("#txtPurchase_Order").val(this.PurchaseOrder);

                    var EndUse = this.ENDUSE;
                    $.each($("input[name='ChkEndUse']"), function () {
                        var SVale = "~" + $(this).val() + "~";
                        if (EndUse.toString().indexOf(SVale) != -1)
                            $(this).prop('checked', true);
                    });

                    var Trims = this.Trims;
                    $.each($("input[name='ChkTrims']"), function () {
                        var TVale = "~" + $(this).val() + "~";
                        if (Trims.toString().indexOf(TVale) != -1)
                            $(this).prop('checked', true);
                    });

                    var Labels = this.Labels;
                    $.each($("input[name='ChkLabel']"), function () {
                        var LVale = "~" + $(this).val() + "~";
                        if (Labels.toString().indexOf(LVale) != -1)
                            $(this).prop('checked', true);
                    });

                    if (this.EndUseOther == "1")
                        $('#ChkEndUseOther').prop('checked', true);

                    $("#txtEnduse").val(this.EndUseOtherText);


                    var Testing_Conducted = this.Testing_Conducted;
                    $.each($("input[name='ChkTestingConducted']"), function () {
                        var TVale = "~" + $(this).val() + "~";
                        if (Testing_Conducted.toString().indexOf(TVale) != -1)
                            $(this).prop('checked', true);
                    });


                    if (this.Testing_Conducted_1 == "1")
                        $('#chkTesting_Conducted_1').prop('checked', true);

                    $("#txtAdditionalColorway").val(this.Testing_Conducted_1_ReportNo);

                    if (this.Testing_Conducted_2 == "1")
                        $('#chkTesting_Conducted_2').prop('checked', true);

                    $("#txtRepeatOrders").val(this.Testing_Conducted_2_ReportNo);

                    if (this.Testing_Conducted_3 == "1")
                        $('#chkTesting_Conducted_3').prop('checked', true);
                    if (this.Testing_Conducted_4 == "1")
                        $('#chkTesting_Conducted_4').prop('checked', true);

                    $("#txtGarmentProduction").val(this.Testing_Conducted_4_ReportNo);

                    if (this.Testing_Conducted_5 == "1")
                        $('#chkTesting_Conducted_5').prop('checked', true);

                    $("#txtGarmentAdditionalColorway").val(this.Testing_Conducted_5_ReportNo);
                    if (this.Testing_Conducted_6 == "1")
                        $('#chkTesting_Conducted_6').prop('checked', true);

                    $("#txtGarmentOutletOrder").val(this.Testing_Conducted_6_ReportNo);

                    if (this.Fabric_Garment_Testing == "1")
                        $('#ChkFabricGarmentTesting').prop('checked', true);

                    if (this.DCom_Exclusive == "1")
                        $('#ChkDComExclusive').prop('checked', true);

                    if (this.Recommend_Care_Instruction == "1")
                        $('#ChkRecommendCareInstruction').prop('checked', true);

                    if (this.Full_Package_Trim_Testing == "1")
                        $('#ChkFullPackageTrimTesting').prop('checked', true);

                    if (this.Full_Package_Label_Testing == "1")
                        $('#ChkFullPackageLabelTesting').prop('checked', true);

                    if (this.Retest_Specify_Tests == "1")
                        $('#ChkRetestSpecifyTests').prop('checked', true);

                    $("#txtRetestSpecifyTests").val(this.Retest_Specify_Tests_remark);
                    $("#txtRetestReportNo").val(this.Retest_Specify_Tests_ReportNo);

                    if (this.Other_Tests_Special_Instruction == "1")
                        $('#ChkOtherTestsSpecialInstructions').prop('checked', true);

                    $("#txtOther_Tests_Special_Instruction_Remark").val(this.Other_Tests_Special_Instruction_Remark);

                    if (this.Certified_Lab_Package_1 == "1")
                        $('#ChkCertifiedLabPackage_1').prop('checked', true);

                    if (this.Certified_Lab_Package_2 == "1")
                        $('#ChkCertifiedLabPackage_2').prop('checked', true);

                    var CARE_METHOD = this.CARE_METHOD;
                    $.each($("input[name='ChkCareMethod']"), function () {
                        var TVale = "~" + $(this).val() + "~";
                        if (CARE_METHOD.toString().indexOf(TVale) != -1)
                            $(this).prop('checked', true);
                    });

                    $("#txtVendor_Name").val(this.VENDOR_CONTACT);
                    $("#txtVendor_Phone").val(this.VENDOR_PHONE);
                    $("#txtVendor_Address").val(this.VENDOR_ADDRESS);

                    $("#txtAgent_Name").val(this.AGENT_CONTACT);
                    $("#txtAgent_Phone").val(this.AGENT_PHONE);
                    $("#txtAgent_Address").val(this.AGENT_ADDRESS);

                    $("#txtJillContact").val(this.J_JILL_CONTACT);
                    $("#txtLab_No").val(this.LAB_NO);
                    $("#txtDateIn").val(this.DATE_IN);
                    $("#txtDue_Date").val(this.DUE_DATE);
                    $("#txtFabric_Finish").val(this.FABRIC_FINISH);
                    $("#txtGarment_Finish").val(this.GARMENT_FINISH);
                    $("#txtDye_Type").val(this.DYE_TYPE);

                    $("#txtDye_Print_Method").val(this.DYE_PRINT_METHOD);
                    $("#txtYarn").val(this.YARN_SIZE);
                    $("#txtContract_Weight").val(this.CONTRACT_WEIGHT);
                    $("#txtMILL").val(this.MILL);
                    $("#txtFiber_Content_Lining").val(this.FIBER_CONTENT_LINING);
                    $("#txtFiber_Content_Trim").val(this.FIBER_CONTENT_TRIM);
                    $("#txtArticleQuality").val(this.ARTICLE_QUALITY);
                    $("#txtVendor_Email").val(this.VENDOR_EMAIL);

                    $("#txtAgent_Email").val(this.AGENT_EMAIL);

                    // $("#txtVendor_Email").val(this.Testing_Conducted_7);

                    if (this.Testing_Conducted_1 == "1")
                        $('#ChkTestingRequest_1').prop('checked', true);
                    $("#txtProtocol1").val(this.Testing_Conducted_1_ReportNo);

                    if (this.Testing_Conducted_2 == "1")
                        $('#ChkTestingRequest_2').prop('checked', true);
                    $("#txtProtocol2").val(this.Testing_Conducted_2_ReportNo);

                    if (this.Testing_Conducted_3 == "1")
                        $('#ChkTestingRequest_3').prop('checked', true);
                    $("#txtProtocol3").val(this.Testing_Conducted_3_ReportNo);

                    if (this.Testing_Conducted_4 == "1")
                        $('#ChkTestingRequest_4').prop('checked', true);
                    $("#txtProtocol4").val(this.Testing_Conducted_4_ReportNo);

                    if (this.Testing_Conducted_5 == "1")
                        $('#ChkTestingRequest_5').prop('checked', true);
                    $("#txtProtocol5").val(this.Testing_Conducted_5_ReportNo);

                    if (this.Testing_Conducted_6 == "1")
                        $('#ChkTestingRequest_6').prop('checked', true);

                    if (this.Testing_Conducted_7 == "1")
                        $('#ChkTestingRequest_7').prop('checked', true);
                    $("#txtProtocol7").val(this.Testing_Conducted_7_ReportNo);

                    if (this.Testing_Conducted_8 == "1")
                        $('#ChkTestingRequest_8').prop('checked', true);
                    $("#txtProtocol8").val(this.Testing_Conducted_8_ReportNo);

                    // $("#txtVendor_Email").val(this.Testing_Conducted_8);

                    $("#txtGarment_Country_of_Origin").val(this.Garment_Country_of_Origin);

                    if (this.Test_in_AccordanceCheck == "1")
                        $('#ChkQUOTATION_Request1').prop('checked', true);

                    $("#txtQuotationReq_Test").val(this.Test_in_AccordanceNo);
                    $("#txtQuotationReq_Date").val(this.Test_in_Accordance_dt);

                    if (this.Quotation_requested_Prior == "1")
                        $('#ChkQUOTATION_Request2').prop('checked', true);

                    if (this.REPORT_EXTENSION_APPLICATION == "1")
                        $('#ChkREPORT_EXTENSION_APPLICATION').prop('checked', true);

                    $("#txtREPORT_EXTENSION_APPLICATION_NO").val(this.REPORT_EXTENSION_APPLICATION_NO);

                    var Category = this.Category;
                    $.each($("input[name='chkCategory']"), function () {
                        var TVale = "~" + $(this).val() + "~";
                        if (Category.toString().indexOf(TVale) != -1)
                            $(this).prop('checked', true);
                    });

                    var SubCategory = this.SubCategory;
                    $.each($("input[name='chksubCategory']"), function () {
                        var TVale = "~" + $(this).val() + "~";
                        if (SubCategory.toString().indexOf(TVale) != -1)
                            $(this).prop('checked', true);
                    });

                    var Stage = this.Stage;
                    $.each($("input[name='chkStage']"), function () {
                        var TVale = "~" + $(this).val() + "~";
                        if (Stage.toString().indexOf(TVale) != -1)
                            $(this).prop('checked', true);
                    });

                    var Bulk_Before_Wash_Denim = this.Bulk_Before_Wash_Denim;
                    $.each($("input[name='rdCategory']"), function () {
                        var TVale = "~" + $(this).val() + "~";
                        if (Bulk_Before_Wash_Denim.toString().indexOf(TVale) != -1)
                            $(this).prop('checked', true);
                    });

                    var Product_Line = this.Product_Line;
                    $.each($("input[name='chkProductLine']"), function () {
                        var TVale = "~" + $(this).val() + "~";
                        if (Product_Line.toString().indexOf(TVale) != -1)
                            $(this).prop('checked', true);
                    });

                    $("#txtInvoice_Submitter_CITY").val(this.Invoice_City);
                    $("#txtInvoice_Submitter_ZIP").val(this.Invoice_Zip);
                    $("#txtInvoice_Submitter_STATE").val(this.Invoice_State);
                    $("#txtManufacturer").val(this.Manufacturer);

                    $("#dv_Part_of_Animal_Origin").igCombo("value", this.Contains_Non_Textile_Parts);

                    $("#txtPart_of_Animal_Origin_PartyName").val(this.Contains_Non_Textile_Parts_PartyName);
                    $("#txtPart_of_Animal_Origin_Material").val(this.Contains_Non_Textile_Parts_Material);
                    $("#txtShipmentDate").val(this.ShipmentDate);
                    $("#txtSubmittedCareLabel").val(this.Submitted_Care_Label);
                    $("#dvWashType").igCombo("value", this.WashType);
                    $("#txtWashType").val(this.WashType_text);
                    $("#txtSpecialClaims").val(this.SpecialClaims);
                    $("#dvFabricType").igCombo("value", this.FabricType);
                    $("#txtAccessories").val(this.TestPackageToBeConduct_Accessories);

                    var TestPackageToBeConduct = this.TestPackageToBeConduct;
                    $.each($("input[name='ChkTestingConducted']"), function () {
                        var TVale = "~" + $(this).val() + "~";
                        if (TestPackageToBeConduct.toString().indexOf(TVale) != -1)
                            $(this).prop('checked', true);
                    });

                    var SubmittedJCrewCareInstruction = this.SubmittedJCrewCareInstruction;
                    $.each($("input[name='ChkSubmittedInstruction']"), function () {
                        var TVale = "~" + $(this).val() + "~";
                        if (SubmittedJCrewCareInstruction.toString().indexOf(TVale) != -1)
                            $(this).prop('checked', true);
                    });

                    $("#txtOtherOptions").val(this.SubmittedJCrewCareInstruction_Other);
                    $("#txtTTBC_Other").val(this.Testing_Conducted_Other);
                    $("#txtTTBC_SpecialInstrucation").val(this.Testing_Conducted_SpecialInstruction);

                    $("#txtSubmitter_Phone").val(this.Submitter_Phone);
                    $("#txtSubmitter_Chinese_Address").val(this.Submitter_Chinese_Address);

                    $("#txtSpecialClaims").val(this.Special_Claims_Text);

                    var Testing_ToBe_Conduct_Colorfastness = this.Testing_ToBe_Conduct_Colorfastness;
                    $.each($("input[name='Testing_ToBe_Conduct_Colorfastness']"), function () {
                        var TVale = "~" + $(this).val() + "~";
                        if (Testing_ToBe_Conduct_Colorfastness.toString().indexOf(TVale) != -1)
                            $(this).prop('checked', true);
                    });

                    var Testing_ToBe_Conduct_Laundering = this.Testing_ToBe_Conduct_Laundering;
                    $.each($("input[name='Testing_ToBe_Conduct_Laundering']"), function () {
                        var TVale = "~" + $(this).val() + "~";
                        if (Testing_ToBe_Conduct_Laundering.toString().indexOf(TVale) != -1)
                            $(this).prop('checked', true);
                    });

                    var Testing_ToBe_Conduct_FiberComposition = this.Testing_ToBe_Conduct_FiberComposition;
                    $.each($("input[name='Testing_ToBe_Conduct_FiberComposition']"), function () {
                        var TVale = "~" + $(this).val() + "~";
                        if (Testing_ToBe_Conduct_FiberComposition.toString().indexOf(TVale) != -1)
                            $(this).prop('checked', true);
                    });

                    var Testing_ToBe_Conduct_Flammability = this.Testing_ToBe_Conduct_Flammability;
                    $.each($("input[name='Testing_ToBe_Conduct_FiberComposition']"), function () {
                        var TVale = "~" + $(this).val() + "~";
                        if (Testing_ToBe_Conduct_Flammability.toString().indexOf(TVale) != -1)
                            $(this).prop('checked', true);
                    });

                    var Testing_ToBe_Conduct_Construction = this.Testing_ToBe_Conduct_Construction;
                    $.each($("input[name='Testing_ToBe_Conduct_Construction']"), function () {
                        var TVale = "~" + $(this).val() + "~";
                        if (Testing_ToBe_Conduct_Construction.toString().indexOf(TVale) != -1)
                            $(this).prop('checked', true);
                    });

                    var Testing_ToBe_Conduct_Strength = this.Testing_ToBe_Conduct_Strength;
                    $.each($("input[name='Testing_ToBe_Conduct_Strength']"), function () {
                        var TVale = "~" + $(this).val() + "~";
                        if (Testing_ToBe_Conduct_Strength.toString().indexOf(TVale) != -1)
                            $(this).prop('checked', true);
                    });

                    var Testing_ToBe_Conduct_Analytical = this.Testing_ToBe_Conduct_Analytical;
                    $.each($("input[name='Testing_ToBe_Conduct_Analytical']"), function () {
                        var TVale = "~" + $(this).val() + "~";
                        if (Testing_ToBe_Conduct_Analytical.toString().indexOf(TVale) != -1)
                            $(this).prop('checked', true);
                    });

                    var Testing_ToBe_Conduct_Miscellaneous = this.Testing_ToBe_Conduct_Miscellaneous;
                    $.each($("input[name='Testing_ToBe_Conduct_Miscellaneous']"), function () {
                        var TVale = "~" + $(this).val() + "~";
                        if (Testing_ToBe_Conduct_Miscellaneous.toString().indexOf(TVale) != -1)
                            $(this).prop('checked', true);
                    });

                    $('#txtTEST_PACKAGE_TOBE_CONDUCTED_REPORTNO').val("TEST_PACKAGE_TOBE_CONDUCTED_REPORTNO");
                    $('#txtTEST_PACKAGE_TOBE_CONDUCTED_OTHERTEST').val("TEST_PACKAGE_TOBE_CONDUCTED_OTHERTEST");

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

    function PrintReport() {

        var ReportType = GetSelectedValue("dvReportType");

        var ReportURL = "/Reports/ReportGetData.aspx?Request_No=" + $("#txtRequestNo").val() + "&ReportName=Testing_Request&ReportType=" + ReportType;
        window.open(ReportURL, 'ModalPopUp', 'width=900,height=1000,left=200,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');
    }

    function GetJillGridData() {

        var GridJdata = new Array();
        var ArrCount = 0;

        var CareMethod = "";
        $.each($("input[name='ChkCareMethod']:checked"), function () {
            CareMethod = CareMethod + '~' + $(this).val() + "~,";
        });

        GridJdata[ArrCount] = {

            "Buyer": GetSelectedValue("Dv_Buyer")
            , "Style": GetSelectedValue("Dv_Style")
            , "KeyNo": GetSelectedValue("Dv_KeyNo")
            , "Brand": $('#txtBand').val()
            , "Division": $('#txtDivision').val()
            , "ServiceRequired": GetSelectedValue("Dv_ServiceRequired")
            , "ReturnSample": ($('#ChkReturnSample').prop('checked') == true ? 1 : 0)
            , "SubmitterRecpt": $('#txtSubmitter').val()
            , "SubmitterEmail": $('#txtSubmitter_Email').val()
            , "SubmitterAdd1": $('#txtSubmitter_Address1').val()
            , "SubmitterAdd2": $('#txtSubmitter_Address2').val()
            , "SubmitterTelephone": $('#txtSubmitter_telephone').val()
            , "SubmitterFax": $('#txtSubmitter_FAX').val()

            , "Invoice_To_YesNo": ($('#ChkInvoice_To_YesNo').prop('checked') == true ? 1 : 0)
            , "Invoice_Company": $('#txtInvoice_Submitter').val()
            , "Invoice_Email": $('#txtInvoice_Submitter_Email').val()
            , "Invoice_Contact_Person": $('#txtInvoice_Contact_Person').val()
            , "Invoice_Add": $('#txtInvoice_Submitter_Address').val()
            , "Invoice_Tel": $('#txtInvoice_Submitter_telephone').val()
            , "Invoice_Fax": $('#txtInvoice_Submitter_FAX').val()

            , "FactoryName": $('#txtFactory_Name').val()
            , "Factory_ID": $('#txtFactory_ID').val()

            , "VendorName": $('#txtVendor_Name').val()
            , "Vendor_ID": $('#txtVendor_ID').val()
            , "VENDOR_CONTACT": $('#txtVendor_Contact').val()
            , "VENDOR_PHONE": $('#txtVendor_Phone').val()
            , "VENDOR_ADDRESS": $('#txtVendor_Address').val()
            , "VENDOR_EMAIL": $('#txtVendor_Email').val()

            , "AgentName": $('#txtAgent_Name').val()
            , "Agent_ID": $('#txtAgent_ID').val()
            , "AGENT_CONTACT": $('#txtAgent_Contact').val()
            , "AGENT_PHONE": $('#txtAgent_Phone').val()
            , "AGENT_ADDRESS": $('#txtAgent_Address').val()
            , "AGENT_EMAIL": $('#txtAgent_Email').val()


            , "Sample_Desc": $('#txtSample_desc').val()
            , "Fabric_Supplier": $('#txtFabric_supplier').val()
            , "Fiber_Content": $('#txtFiber_Content').val()
            , "Fabric_ID": $('#txtFabric_Id').val()
            , "Color": $('#txtColor').val()
            , "Fabric_Weight": $('#txtFabric_garment_weight').val()

            , "Color_Of_Origin": $('#txtCountry_of_origin').val()
            , "Thread_Count": $('#txtThread_Count').val()
            , "Care_Code": $('#txtCare_code').val()

            , "Department": $('#txtDepatment').val()
            , "Season": $('#txtSeason').val()
            , "PurchaseOrder": $('#txtPurchase_Order').val()


            , "Testing_Conducted_1": ($('#ChkTestingRequest_1').prop('checked') == true ? 1 : 0)
            , "Testing_Conducted_1_ReportNo": $('#txtProtocol1').val()

            , "Testing_Conducted_2": ($('#ChkTestingRequest_2').prop('checked') == true ? 1 : 0)
            , "Testing_Conducted_2_ReportNo": $('#txtProtocol2').val()

            , "Testing_Conducted_3": ($('#ChkTestingRequest_3').prop('checked') == true ? 1 : 0)
            , "Testing_Conducted_3_ReportNo": $('#txtProtocol3').val()

            , "Testing_Conducted_4": ($('#ChkTestingRequest_4').prop('checked') == true ? 1 : 0)
            , "Testing_Conducted_4_ReportNo": $('#txtProtocol4').val()

            , "Testing_Conducted_5": ($('#ChkTestingRequest_5').prop('checked') == true ? 1 : 0)
            , "Testing_Conducted_5_ReportNo": $('#txtProtocol5').val()

            , "Testing_Conducted_6": ($('#ChkTestingRequest_6').prop('checked') == true ? 1 : 0)

            , "Testing_Conducted_7": ($('#ChkTestingRequest_7').prop('checked') == true ? 1 : 0)
            , "Testing_Conducted_7_ReportNo": $('#txtProtocol7').val()

            , "Testing_Conducted_8": ($('#ChkTestingRequest_8').prop('checked') == true ? 1 : 0)
            , "Testing_Conducted_8_ReportNo": $('#txtProtocol8').val()

            , "CARE_METHOD": CareMethod
            , "J_JILL_CONTACT": $('#txtJillContact').val()
            , "LAB_NO": $('#txtLab_No').val()
            , "DATE_IN": $('#txtDateIn').val()
            , "DUE_DATE": $('#txtDue_Date').val()
            , "FIBER_CONTENT_LINING": $('#txtFiber_Content_Lining').val()
            , "FIBER_CONTENT_TRIM": $('#txtFiber_Content_Trim').val()

            , "FABRIC_FINISH": $('#txtFabric_Finish').val()
            , "GARMENT_FINISH": $('#txtGarment_Finish').val()

            , "DYE_TYPE": $('#txtDye_Type').val()
            , "DYE_PRINT_METHOD": $('#txtDye_Print_Method').val()
            , "YARN_SIZE": $('#txtYarn').val()
            , "CONTRACT_WEIGHT": $('#txtContract_Weight').val()
            , "MILL": $('#txtMILL').val()
            , "ARTICLE_QUALITY": $('#txtArticleQuality').val()
            , "Garment_Country_of_Origin": $('#txtGarment_Country_of_Origin').val()

        }
        ArrCount += 1;
        return GridJdata;
    }

    function GetGridData() {

        var GridJdata = new Array();
        var ArrCount = 0;

        var EndUse = "";// [];
        $.each($("input[name='ChkEndUse']:checked"), function () {
            EndUse = EndUse + '~' + $(this).val() + "~,";
            //EndUse.push($(this). val());
        });

        var Trims = "";
        $.each($("input[name='ChkTrims']:checked"), function () {
            Trims = Trims + '~' + $(this).val() + "~,";
        });

        var ChkLabel = "";
        $.each($("input[name='ChkLabel']:checked"), function () {
            ChkLabel = ChkLabel + '~' + $(this).val() + "~,";
        });

        var ChkTestingConducted = "";
        $.each($("input[name='ChkTestingConducted']:checked"), function () {
            ChkTestingConducted = ChkTestingConducted + '~' + $(this).val() + "~,";
        });

        GridJdata[ArrCount] = {

            "Buyer": GetSelectedValue("Dv_Buyer")
            , "Style": GetSelectedValue("Dv_Style")
            , "KeyNo": GetSelectedValue("Dv_KeyNo")
            , "Brand": $('#txtBand').val()
            , "Division": $('#txtDivision').val()
            , "ServiceRequired": GetSelectedValue("Dv_ServiceRequired")
            , "ReturnSample": ($('#ChkReturnSample').prop('checked') == true ? 1 : 0)
            , "SubmitterRecpt": $('#txtSubmitter').val()
            , "SubmitterEmail": $('#txtSubmitter_Email').val()
            , "SubmitterAdd1": $('#txtSubmitter_Address1').val()
            , "SubmitterAdd2": $('#txtSubmitter_Address2').val()
            , "SubmitterTelephone": $('#txtSubmitter_telephone').val()
            , "SubmitterFax": $('#txtSubmitter_FAX').val()

            , "Invoice_To_YesNo": ($('#ChkInvoice_To_YesNo').prop('checked') == true ? 1 : 0)
            , "Invoice_Company": $('#txtInvoice_Submitter').val()
            , "Invoice_Email": $('#txtInvoice_Submitter_Email').val()
            , "Invoice_Contact_Person": $('#txtInvoice_Contact_Person').val()
            , "Invoice_Add": $('#txtInvoice_Submitter_Address').val()
            , "Invoice_Tel": $('#txtInvoice_Submitter_telephone').val()
            , "Invoice_Fax": $('#txtInvoice_Submitter_FAX').val()

            , "FactoryName": $('#txtFactory_Name').val()
            , "Factory_ID": $('#txtFactory_ID').val()
            , "VendorName": $('#txtVendor_Name').val()
            , "Vendor_ID": $('#txtVendor_ID').val()
            , "AgentName": $('#txtAgent_Name').val()
            , "Agent_ID": $('#txtAgent_ID').val()

            , "Sample_Desc": $('#txtSample_desc').val()
            , "Fabric_Supplier": $('#txtFabric_supplier').val()
            , "Fiber_Content": $('#txtFiber_Content').val()
            , "Fabric_ID": $('#txtFabric_Id').val()
            , "Color": $('#txtColor').val()
            , "Fabric_Weight": $('#txtFabric_garment_weight').val()

            , "Color_Of_Origin": $('#txtCountry_of_origin').val()
            , "Thread_Count": $('#txtThread_Count').val()
            , "Care_Code": $('#txtCare_code').val()
            , "FINISHING": GetSelectedValue("dv_Finishing")
            , "Material_Type": GetSelectedValue("dv_Material_type")
            , "Department": $('#txtDepatment').val()
            , "Season": $('#txtSeason').val()
            , "PurchaseOrder": $('#txtPurchase_Order').val()

            , "ENDUSE": EndUse
            , "EndUseOther": ($('#ChkEndUseOther').prop('checked') == true ? 1 : 0)
            , "EndUseOtherText": $('#txtEnduse').val()
            , "Trims": Trims
            , "Labels": ChkLabel

            , "Testing_Conducted": ChkTestingConducted

            , "Testing_Conducted_1": ($('#chkTesting_Conducted_1').prop('checked') == true ? 1 : 0)
            , "Testing_Conducted_1_ReportNo": $('#txtAdditionalColorway').val()

            , "Testing_Conducted_2": ($('#chkTesting_Conducted_2').prop('checked') == true ? 1 : 0)
            , "Testing_Conducted_2_ReportNo": $('#txtRepeatOrders').val()

            , "Testing_Conducted_3": ($('#chkTesting_Conducted_3').prop('checked') == true ? 1 : 0)

            , "Testing_Conducted_4": ($('#chkTesting_Conducted_4').prop('checked') == true ? 1 : 0)
            , "Testing_Conducted_4_ReportNo": $('#txtGarmentProduction').val()

            , "Testing_Conducted_5": ($('#chkTesting_Conducted_5').prop('checked') == true ? 1 : 0)
            , "Testing_Conducted_5_ReportNo": $('#txtGarmentAdditionalColorway').val()
            , "Testing_Conducted_6": ($('#chkTesting_Conducted_6').prop('checked') == true ? 1 : 0)
            , "Testing_Conducted_6_ReportNo": $('#txtGarmentOutletOrder').val()

            , "Fabric_Garment_Testing": ($('#ChkFabricGarmentTesting').prop('checked') == true ? 1 : 0)
            , "DCom_Exclusive": ($('#ChkDComExclusive').prop('checked') == true ? 1 : 0)
            , "Recommend_Care_Instruction": ($('#ChkRecommendCareInstruction').prop('checked') == true ? 1 : 0)
            , "Full_Package_Trim_Testing": ($('#ChkFullPackageTrimTesting').prop('checked') == true ? 1 : 0)
            , "Full_Package_Label_Testing": ($('#ChkFullPackageLabelTesting').prop('checked') == true ? 1 : 0)
            , "Retest_Specify_Tests": ($('#ChkRetestSpecifyTests').prop('checked') == true ? 1 : 0)
            , "Retest_Specify_Tests_remark": $('#txtRetestSpecifyTests').val()
            , "Retest_Specify_Tests_ReportNo": $('#txtRetestReportNo').val()
            , "Other_Tests_Special_Instruction": ($('#ChkOtherTestsSpecialInstructions').prop('checked') == true ? 1 : 0)
            , "Other_Tests_Special_Instruction_Remark": $('#txtOther_Tests_Special_Instruction_Remark').val()
            , "Certified_Lab_Package_1": ($('#ChkCertifiedLabPackage_1').prop('checked') == true ? 1 : 0)
            , "Certified_Lab_Package_2": ($('#ChkCertifiedLabPackage_2').prop('checked') == true ? 1 : 0)

        }
        ArrCount += 1;


        return GridJdata;
    }

    function GetGridJCREWData() {

        var GridJdata = new Array();
        var ArrCount = 0;

        var CareMethod = "";
        $.each($("input[name='ChkCareMethod']:checked"), function () {
            CareMethod = CareMethod + '~' + $(this).val() + "~,";
        });

        var Category = "";
        $.each($("input[name='chkCategory']:checked"), function () {
            Category = Category + '~' + $(this).val() + "~,";
        });

        var subCategory = "";
        $.each($("input[name='chksubCategory']:checked"), function () {
            subCategory = subCategory + '~' + $(this).val() + "~,";
        });

        var chkStage = "";
        $.each($("input[name='chkStage']:checked"), function () {
            chkStage = chkStage + '~' + $(this).val() + "~,";
        });

        var rdCategory = "";
        $.each($("input[name='rdCategory']:checked"), function () {
            rdCategory = rdCategory + '~' + $(this).val() + "~,";
        });

        var chkProductLine = "";
        $.each($("input[name='chkProductLine']:checked"), function () {
            chkProductLine = chkProductLine + '~' + $(this).val() + "~,";
        });

        var ChkTestingConducted = "";
        $.each($("input[name='ChkTestingConducted']:checked"), function () {
            ChkTestingConducted = ChkTestingConducted + '~' + $(this).val() + "~,";
        });

        var ChkTestingToBeConducted = "";
        $.each($("input[name='ChkTestingToBeConducted']:checked"), function () {
            ChkTestingToBeConducted = ChkTestingToBeConducted + '~' + $(this).val() + "~,";
        });

        var ChkSubmittedInstruction = "";
        $.each($("input[name='ChkSubmittedInstruction']:checked"), function () {
            ChkSubmittedInstruction = ChkSubmittedInstruction + '~' + $(this).val() + "~,";
        });



        var Testing_ToBe_Conduct_Colorfastness = "";
        $.each($("input[name='Testing_ToBe_Conduct_Colorfastness']:checked"), function () {
            Testing_ToBe_Conduct_Colorfastness = Testing_ToBe_Conduct_Colorfastness + '~' + $(this).val() + "~,";
        });

        var Testing_ToBe_Conduct_Laundering = "";
        $.each($("input[name='ChkSubmittedInstruction']:checked"), function () {
            Testing_ToBe_Conduct_Laundering = Testing_ToBe_Conduct_Laundering + '~' + $(this).val() + "~,";
        });

        var Testing_ToBe_Conduct_FiberComposition = "";
        $.each($("input[name='Testing_ToBe_Conduct_FiberComposition']:checked"), function () {
            Testing_ToBe_Conduct_FiberComposition = Testing_ToBe_Conduct_FiberComposition + '~' + $(this).val() + "~,";
        });

        var Testing_ToBe_Conduct_Flammability = "";
        $.each($("input[name='Testing_ToBe_Conduct_Flammability']:checked"), function () {
            Testing_ToBe_Conduct_Flammability = Testing_ToBe_Conduct_Flammability + '~' + $(this).val() + "~,";
        });

        var Testing_ToBe_Conduct_Construction = "";
        $.each($("input[name='Testing_ToBe_Conduct_Construction']:checked"), function () {
            Testing_ToBe_Conduct_Construction = Testing_ToBe_Conduct_Construction + '~' + $(this).val() + "~,";
        });

        var Testing_ToBe_Conduct_Strength = "";
        $.each($("input[name='Testing_ToBe_Conduct_Strength']:checked"), function () {
            Testing_ToBe_Conduct_Strength = Testing_ToBe_Conduct_Strength + '~' + $(this).val() + "~,";
        });

        var Testing_ToBe_Conduct_Analytical = "";
        $.each($("input[name='Testing_ToBe_Conduct_Analytical']:checked"), function () {
            Testing_ToBe_Conduct_Analytical = Testing_ToBe_Conduct_Analytical + '~' + $(this).val() + "~,";
        });

        var Testing_ToBe_Conduct_Miscellaneous = "";
        $.each($("input[name='Testing_ToBe_Conduct_Miscellaneous']:checked"), function () {
            Testing_ToBe_Conduct_Miscellaneous = Testing_ToBe_Conduct_Miscellaneous + '~' + $(this).val() + "~,";
        });


        GridJdata[ArrCount] = {

            "Buyer": GetSelectedValue("Dv_Buyer")
            , "Style": GetSelectedValue("Dv_Style")
            , "KeyNo": GetSelectedValue("Dv_KeyNo")
            , "Brand": $('#txtBand').val()
            , "Division": $('#txtDivision').val()
            , "ServiceRequired": GetSelectedValue("Dv_ServiceRequired")
            , "ReturnSample": ($('#ChkReturnSample').prop('checked') == true ? 1 : 0)
            , "SubmitterRecpt": $('#txtSubmitter').val()
            , "SubmitterEmail": $('#txtSubmitter_Email').val()
            , "SubmitterAdd1": $('#txtSubmitter_Address1').val()
            , "SubmitterAdd2": $('#txtSubmitter_Address2').val()
            , "SubmitterTelephone": $('#txtSubmitter_telephone').val()
            , "SubmitterFax": $('#txtSubmitter_FAX').val()

            , "Invoice_To_YesNo": ($('#ChkInvoice_To_YesNo').prop('checked') == true ? 1 : 0)
            , "Invoice_Company": $('#txtInvoice_Submitter').val()
            , "Invoice_Email": $('#txtInvoice_Submitter_Email').val()
            , "Invoice_Contact_Person": $('#txtInvoice_Contact_Person').val()
            , "Invoice_Add": $('#txtInvoice_Submitter_Address').val()
            , "Invoice_Tel": $('#txtInvoice_Submitter_telephone').val()
            , "Invoice_Fax": $('#txtInvoice_Submitter_FAX').val()

            , "FactoryName": $('#txtFactory_Name').val()
            , "Factory_ID": $('#txtFactory_ID').val()

            , "VendorName": $('#txtVendor_Name').val()
            , "Vendor_ID": $('#txtVendor_ID').val()
            , "VENDOR_CONTACT": $('#txtVendor_Contact').val()
            , "VENDOR_PHONE": $('#txtVendor_Phone').val()
            , "VENDOR_ADDRESS": $('#txtVendor_Address').val()
            , "VENDOR_EMAIL": $('#txtVendor_Email').val()

            , "AgentName": $('#txtAgent_Name').val()
            , "Agent_ID": $('#txtAgent_ID').val()
            , "AGENT_CONTACT": $('#txtAgent_Contact').val()
            , "AGENT_PHONE": $('#txtAgent_Phone').val()
            , "AGENT_ADDRESS": $('#txtAgent_Address').val()
            , "AGENT_EMAIL": $('#txtAgent_Email').val()

            , "Sample_Desc": $('#txtSample_desc').val()
            , "Fabric_Supplier": $('#txtFabric_supplier').val()
            , "Fiber_Content": $('#txtFiber_Content').val()
            , "Fabric_ID": $('#txtFabric_Id').val()
            , "Color": $('#txtColor').val()
            , "Fabric_Weight": $('#txtFabric_garment_weight').val()

            , "Color_Of_Origin": $('#txtCountry_of_origin').val()
            , "Thread_Count": $('#txtThread_Count').val()
            , "Care_Code": $('#txtCare_code').val()
            , "ENDUSE": $('#txtEndUse').val()
            , "Department": $('#txtDepatment').val()
            , "Season": $('#txtSeason').val()
            , "PurchaseOrder": $('#txtPurchase_Order').val()

            , "Testing_Conducted": ChkTestingConducted

            , "CARE_METHOD": CareMethod
            , "J_JILL_CONTACT": $('#txtJillContact').val()
            , "LAB_NO": $('#txtLab_No').val()
            , "DATE_IN": $('#txtDateIn').val()
            , "DUE_DATE": $('#txtDue_Date').val()
            , "FIBER_CONTENT_LINING": $('#txtFiber_Content_Lining').val()
            , "FIBER_CONTENT_TRIM": $('#txtFiber_Content_Trim').val()

            , "FABRIC_FINISH": $('#txtFabric_Finish').val()
            , "GARMENT_FINISH": $('#txtGarment_Finish').val()

            , "DYE_TYPE": $('#txtDye_Type').val()
            , "DYE_PRINT_METHOD": $('#txtDye_Print_Method').val()
            , "YARN_SIZE": $('#txtYarn').val()
            , "CONTRACT_WEIGHT": $('#txtContract_Weight').val()
            , "MILL": $('#txtMILL').val()
            , "ARTICLE_QUALITY": $('#txtArticleQuality').val()
            , "Garment_Country_of_Origin": $('#txtGarment_Country_of_Origin').val()

            , "Test_in_AccordanceCheck": ($('#ChkQUOTATION_Request1').prop('checked') == true ? 1 : 0)
            , "Test_in_AccordanceNo": $('#txtQuotationReq_Test').val()
            , "Test_in_Accordance_dt": $('#txtQuotationReq_Date').val()
            , "Quotation_requested_Prior": ($('#ChkQUOTATION_Request2').prop('checked') == true ? 1 : 0)
            , "Category": Category
            , "SubCategory": subCategory
            , "Stage": chkStage
            , "Bulk_Before_Wash_Denim": rdCategory
            , "Product_Line": chkProductLine
            , "Invoice_City": $('#txtInvoice_Submitter_CITY').val()
            , "Invoice_Zip": $('#txtInvoice_Submitter_ZIP').val()
            , "Invoice_State": $('#txtInvoice_Submitter_STATE').val()
            , "Manufacturer": $('#txtManufacturer').val()
            , "Contains_Non_Textile_Parts": GetSelectedValue("dv_Part_of_Animal_Origin")
            , "Contains_Non_Textile_Parts_PartyName": $('#txtPart_of_Animal_Origin_PartyName').val()
            , "Contains_Non_Textile_Parts_Material": $('#txtPart_of_Animal_Origin_Material').val()
            , "ShipmentDate": $('#txtShipmentDate').val()
            , "Submitted_Care_Label": $('#txtSubmittedCareLabel').val()
            , "WashType": GetSelectedValue("dvWashType")
            , "WashType_text": $('#txtWashType').val()
            , "SpecialClaims": $('#txtSpecialClaims').val()
            , "FabricType": GetSelectedValue("dvFabricType")
            , "TestPackageToBeConduct_Accessories": $('#txtAccessories').val()

            , "TestPackageToBeConduct": ChkTestingConducted
            , "SubmittedJCrewCareInstruction": ChkSubmittedInstruction

            , "SubmittedJCrewCareInstruction_Other": $('#txtOtherOptions').val()
            , "Testing_Conducted_Other": $('#txtTTBC_Other').val()
            , "Testing_Conducted_SpecialInstruction": $('#txtTTBC_SpecialInstrucation').val()

            , "REPORT_EXTENSION_APPLICATION": ($('#ChkREPORT_EXTENSION_APPLICATION').prop('checked') == true ? 1 : 0)
            , "REPORT_EXTENSION_APPLICATION_NO": $('#txtREPORT_EXTENSION_APPLICATION_NO').val()

            , "Submitter_Phone": $('#txtSubmitter_Phone').val()
            , "Submitter_Chinese_Address": $('#txtSubmitter_Chinese_Address').val()

            , "Special_Claims_Text": $('#txtSpecialClaims').val()
            , "Testing_ToBe_Conduct_Colorfastness": Testing_ToBe_Conduct_Colorfastness
            , "Testing_ToBe_Conduct_Laundering": Testing_ToBe_Conduct_Laundering
            , "Testing_ToBe_Conduct_FiberComposition": Testing_ToBe_Conduct_FiberComposition
            , "Testing_ToBe_Conduct_Flammability": Testing_ToBe_Conduct_Flammability
            , "Testing_ToBe_Conduct_Construction": Testing_ToBe_Conduct_Construction
            , "Testing_ToBe_Conduct_Strength": Testing_ToBe_Conduct_Strength
            , "Testing_ToBe_Conduct_Analytical": Testing_ToBe_Conduct_Analytical
            , "Testing_ToBe_Conduct_Miscellaneous": Testing_ToBe_Conduct_Miscellaneous
            , "TEST_PACKAGE_TOBE_CONDUCTED_REPORTNO": $('#txtTEST_PACKAGE_TOBE_CONDUCTED_REPORTNO').val()
            , "TEST_PACKAGE_TOBE_CONDUCTED_OTHERTEST": $('#txtTEST_PACKAGE_TOBE_CONDUCTED_OTHERTEST').val()

        }

        ArrCount += 1;
        return GridJdata;
    }
});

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

function BindBuyer(ReportType) {

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindBuyer",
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

function OnLoadCallMethod(CompCode, LoginName, ReportClass) {

    $("#HCompCode").val(CompCode);
    $("#HLoginName").val(LoginName);
    GenerateRequestNo();

    var jsonReportType = [{ DataID: "Class_Chico", DataValue: "Chico" }
        , { DataID: "Class_JILL", DataValue: "J-JILL" }
        , { DataID: "Class_JCREW", DataValue: "J. CREW" }
        , { DataID: "Class_A_and_F", DataValue: "A&F" }
        , { DataID: "Class_Belk_Trim", DataValue: "Belk Trim" }
        , { DataID: "Class_Belk_Apparel", DataValue: "Belk APPAREL" }
    ]

    $("#dvReportType").igCombo({
        width: 193, height: 28, enableClearButton: false, mode: "dropdown", dataSource: jsonReportType,
        textKey: "DataValue",
        valueKey: "DataID",
        initialSelectedItems:
        [
            { value: ReportClass },
        ],
    });
    $("#dvReportType").igCombo({ disabled: true, });

    $(document).delegate("#dvReportType", "igcomboselectionchanged", function (evt, ui) {
        var ReportType = "0";
        ReportType = GetSelectedValue("dvReportType");

        if (ReportType == "Class_A_and_F")
            window.location.href = '/ExportOrder/Entry/TestingReport/Default2.aspx';
        else if (ReportType == "Class_Belk_Trim")
            window.location.href = '/ExportOrder/Entry/TestingReport/Default3.aspx';
        else if (ReportType == "Class_Belk_Apparel")
            window.location.href = '/ExportOrder/Entry/TestingReport/Default4.aspx';

        BindBuyer(ReportType);

        $(".Class_JILL").hide();
        $(".Class_Chico").hide();
        $(".Class_JCREW").hide();

        $("." + ReportType).show();

        var jsonPurchaseData = [{ DataValue: "REGULAR (4 business days)", DataID: "REGULAR (4 business days)" }
              , { DataValue: "NEXT 3 BUSINESS DAY*(40% SURCHARGE)", DataID: "NEXT 3 BUSINESS DAY*(40% SURCHARGE)" }
              , { DataValue: "NEXT 2 BUSINESS DAY*(100% SURCHARGE)", DataID: "NEXT 2 BUSINESS DAY*(100% SURCHARGE)" }]

        if (ReportType == "Class_JILL")
            jsonPurchaseData = [{ DataValue: "REGULAR", DataID: "REGULAR" }
                , { DataValue: "RUSH (40% SURCHARGE)", DataID: "RUSH (40% SURCHARGE)" }
                , { DataValue: "PRIORITY/24 HR (100% SURCHARGE)", DataID: "PRIORITY/24 HR (100% SURCHARGE)" }]

        if (ReportType == "Class_JCREW")
            jsonPurchaseData = [{ DataValue: "Regular (10 Business Days) - HARDLINES, TOYS & COSMETICS", DataID: "Regular (10 Business Days) - HARDLINES, TOYS & COSMETICS" }
                , { DataValue: "EXPRESS  (Next 2 Business Days from receipt of sample**)", DataID: "EXPRESS  (Next 2 Business Days from receipt of sample**)" }
                , { DataValue: "Regular (5 Business Days) - SOFTLINES & TEXTILES", DataID: "Regular (5 Business Days) - SOFTLINES & TEXTILES" }
                , { DataValue: "EMERGENCY ( Next 1 Business Days from receipt of sample**)", DataID: "EMERGENCY ( Next 1 Business Days from receipt of sample**)" }]

        $("#Dv_ServiceRequired").igCombo({
            width: 193, height: 28, enableClearButton: false, mode: "dropdown", dataSource: jsonPurchaseData,
            textKey: "DataValue",
            dropDownWidth: 400,
            valueKey: "DataID",
        });

    });

    BindBuyer(ReportClass);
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
            if (Dropdown == "Dv_Party")
                SelectedValue = items[index].data.DataId;
            else
                SelectedValue = items[index].data.DataID;
        });
    }
    return SelectedValue;
}

function GetSelectedMultiValue(Dropdown) {

    var SelectedValue = '';
    var items = $("#" + Dropdown).igCombo('selectedItems');

    if (items != null) {
        $.each(items, function (index) {
            SelectedValue += items[index].data.DataID + ",";
        });
    }
    return SelectedValue;
}

function ChangeControlTopen(_FromCtrl, _ToCtrl) {
    if ($(_FromCtrl).prop('checked')) {
        $('#' + _ToCtrl).show();
    }
    else {
        $('#' + _ToCtrl).hide();
    }
}

