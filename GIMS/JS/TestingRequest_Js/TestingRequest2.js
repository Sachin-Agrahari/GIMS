var URL = "Default2.aspx";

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

    //$(".Class_JILL").hide();
    //$(".Class_JCREW").hide();
    //$(".Class_Chico").show();


    $("#Dv_Style").igCombo({ width: 193, height: 28 });

    $("#Dv_KeyNo").igCombo({ width: 193, height: 28 });

    //  BindMultiPartyApi("Dv_Buyer", 0, { width: 193, height: 28, dropDownHeight: 500, placeHolder: "Select Buyer" });

    BindBuyer("Class_A_and_F");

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

        var testing_Class = Get_A_and_F_GridData();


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
                // alert(response.d);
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

                    $("#txtVendor_Contact").val(this.Vendor_Contact);
                    $("#txtVendor_Email").val(this.VENDOR_EMAIL);
                    $("#txtVendor_Phone").val(this.VENDOR_PHONE);
                    $("#txtVendor_Address").val(this.VENDOR_ADDRESS);
                    $("#txtAgent_Contact").val(this.AGENT_CONTACT);
                    $("#txtAgent_Email").val(this.AGENT_EMAIL);
                    $("#txtAgent_Phone").val(this.AGENT_PHONE);
                    $("#txtAgent_Address").val(this.AGENT_ADDRESS);


                    $("#txtSampleDescription").val(this.Sample_Desc);
                    $("#txtSupplier").val(this.Fabric_Supplier);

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

                    $("#txtVendor_Contact").val(this.VENDOR_CONTACT);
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
                    $("#txtSpecialClaims").val(this.Special_Claims_Text);

                    var Testing_ToBe_Conduct_Laundering = this.Testing_ToBe_Conduct_Laundering;
                    $.each($("input[name='Testing_ToBe_Conduct_Laundering']"), function () {
                        var TVale = "~" + $(this).val() + "~";
                        if (Testing_ToBe_Conduct_Laundering.toString().indexOf(TVale) != -1)
                            $(this).prop('checked', true);
                    });

                    ///////////////New  

                    $('#txtColor1').val(this.Color1);
                    $('#txtColor2').val(this.Color2);
                    $('#txtColor3').val(this.Color3);
                    $('#txtColor4').val(this.Color4);
                    $('#txtColor5').val(this.Color5);
                    $('#txtColor6').val(this.Color6);

                    var FabricFinishing = this.FabricFinishing;
                    $.each($("input[name='ChkFabricFinishing']"), function () {
                        var TVale = "~" + $(this).val() + "~";
                        if (FabricFinishing.toString().indexOf(TVale) != -1)
                            $(this).prop('checked', true);
                    });

                    var FabricDyed = this.FabricDyed;
                    $.each($("input[name='ChkFabricDyed']"), function () {
                        var TVale = "~" + $(this).val() + "~";
                        if (FabricDyed.toString().indexOf(TVale) != -1)
                            $(this).prop('checked', true);
                    });

                    var DyeType = this.DYE_TYPE;
                    $.each($("input[name='ChkDyeType']"), function () {
                        var TVale = "~" + $(this).val() + "~";
                        if (DyeType.toString().indexOf(TVale) != -1)
                            $(this).prop('checked', true);
                    });
                    var SpecialClaims = this.SpecialClaims;
                    $.each($("input[name='ChkClaims']"), function () {
                        var TVale = "~" + $(this).val() + "~";
                        if (SpecialClaims.toString().indexOf(TVale) != -1)
                            $(this).prop('checked', true);
                    });

                    var GARMENT_FINISH = this.GARMENT_FINISH;
                    $.each($("input[name='ChkGarmentFinishing']"), function () {
                        var TVale = "~" + $(this).val() + "~";
                        if (GARMENT_FINISH.toString().indexOf(TVale) != -1)
                            $(this).prop('checked', true);
                    });

                    var PanelSurface = this.PanelSurface;
                    $.each($("input[name='ChkPanelSurface']"), function () {
                        var TVale = "~" + $(this).val() + "~";
                        if (PanelSurface.toString().indexOf(TVale) != -1)
                            $(this).prop('checked', true);
                    });

                    var PanelSurface = this.PanelSurface;
                    $.each($("input[name='ChkPanelSurface']"), function () {
                        var TVale = "~" + $(this).val() + "~";
                        if (PanelSurface.toString().indexOf(TVale) != -1)
                            $(this).prop('checked', true);
                    });

                    var LAXLabel = this.LAXLabel
                    $("input[name='ChkLAXLabel']").val(LAXLabel).prop('checked', true);
                    // $('#ChkLAXLabel').val(LAXLabel).prop('checked', true);

                    var ChkAandFOutlet = this.ChkAandFOutlet
                    $("input[name='ChkAandFOutlet']").val(ChkAandFOutlet).prop('checked', true);

                    var ChkANF_or_HCo_US_Test_or_Web_Ex_Order = this.ChkANF_or_HCo_US_Test_or_Web_Ex_Order
                    $("input[name='ChkANF_or_HCo_US_Test_or_Web_Ex_Order']").val(ChkANF_or_HCo_US_Test_or_Web_Ex_Order).prop('checked', true);

                    $('#txtSeason').val(this.Season);

                    var TESTREQUIRED1 = this.TESTREQUIRED1;
                    $.each($("input[name='TESTREQUIRED1']"), function () {
                        var TVale = "~" + $(this).val() + "~";
                        if (TESTREQUIRED1.toString().indexOf(TVale) != -1)
                            $(this).prop('checked', true);
                    });

                    var TESTREQUIRED2 = this.TESTREQUIRED2;
                    $.each($("input[name='TESTREQUIRED2']"), function () {
                        var TVale = "~" + $(this).val() + "~";
                        if (TESTREQUIRED2.toString().indexOf(TVale) != -1)
                            $(this).prop('checked', true);
                    });


                    $('#txtPanelSurfaceOther').val(this.PanelSurfaceOther);
                    $('#txtMaterial_Code').val(this.Fabric_ID);
                    $('#txtTech_Pack').val(this.Tech_Pack);
                    $('#txtOther_Fabric').val(this.Other_Fabric);
                    $('#txtKey_Item').val(this.Key_Item);
                    $('#txtCountry_of_origin').val(this.Garment_Country_of_Origin);
                    $('#txtDepartment').val(this.Department);
                    $('#txtFiber_Content').val(this.Fiber_Content);
                    $('#txtFabricType').val(this.FabricType);
                    $('#txtMaterial_Weight').val(this.Fabric_Weight);
                    $('#txtFabric_Width').val(this.Fabric_Width);
                    $('#txtYarn_Size').val(this.YARN_SIZE);
                    $('#txtGarments').val(this.Fabric_GARMENTS);

                    $('#txtTestingRequired_Additional_FullFabric').val(this.TESTREQUIRED1_Text1);
                    $('#txtTestingRequired_Additional_AddColor').val(this.TESTREQUIRED1_Text2);
                    $('#txtTestingFull_Yarn_Test_Report').val(this.TESTREQUIRED1_Text3);
                    $('#txtTestingAdd_Color_Test_Report').val(this.TESTREQUIRED1_Text4);
                    $('#txtTestingFull_Fabric_Test_Report').val(this.TESTREQUIRED1_Text5);
                    $('#txtTesting_Retest_Please_specify').val(this.TESTREQUIRED1_Text6);
                    $('#txtTesting_Previous_Test_Report_no').val(this.TESTREQUIRED1_Text7);
                    $('#txtTesting_Other_Previous_Fail_Test_Report_no').val(this.TESTREQUIRED1_Text8);

                    $('#txtTestingRequired_FullFabric').val(this.TESTREQUIRED2_Text1);
                    $('#txtTestingRequired_AddColor').val(this.TESTREQUIRED2_Text2);
                    $('#txtTestingRequired_Lining_Test').val(this.TESTREQUIRED2_Text3);
                    $('#txtTestingRequired_Trim_Test').val(this.TESTREQUIRED2_Text4);

                    $('#txtTestingFull_Garment_Test_Report').val(this.TESTREQUIRED2_Text5);
                    $('#txtTesting_Please_specify').val(this.TESTREQUIRED2_Text6);
                    $('#txtTesting_Individual_Tests_Please_specify').val(this.TESTREQUIRED2_Text7);
                    $('#txtTesting_FPU').val(this.TESTREQUIRED2_Text8);
                    $('#txtTesting_GPU').val(this.TESTREQUIRED2_Text9);

                    $('#txtTesting_Comments_Special_Instructions').val(this.Comments_Special_Instructions);

                    $('#txtVendor_Mobile').val(this.Vendor_Mobile);
                    $('#txtVendor_Fax').val(this.Vendor_Fax);
                    $('#txtDyeTypeOther').val(this.DyeTypeOther);
                    $('#txtClaimsOther').val(this.ClaimsOther);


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

function Get_A_and_F_GridData() {

    var GridJdata = new Array();
    var ArrCount = 0;

    var CareMethod = "";
    $.each($("input[name='ChkCareMethod']:checked"), function () {
        CareMethod = CareMethod + '~' + $(this).val() + "~,";
    });
    var EndUse = "";
    $.each($("input[name='ChkEndUse']:checked"), function () {
        EndUse = EndUse + '~' + $(this).val() + "~,";
    });
    var FabricFinishing = "";
    $.each($("input[name='ChkFabricFinishing']:checked"), function () {
        FabricFinishing = FabricFinishing + '~' + $(this).val() + "~,";
    });

    var FabricDyed = "";
    $.each($("input[name='ChkFabricDyed']:checked"), function () {
        FabricDyed = FabricDyed + '~' + $(this).val() + "~,";
    });
    var DyeType = "";
    $.each($("input[name='ChkDyeType']:checked"), function () {
        DyeType = DyeType + '~' + $(this).val() + "~,";
    });
    var Claims = "";
    $.each($("input[name='ChkClaims']:checked"), function () {
        Claims = Claims + '~' + $(this).val() + "~,";
    });
    var GarmentFinishing = "";
    $.each($("input[name='ChkGarmentFinishing']:checked"), function () {
        GarmentFinishing = GarmentFinishing + '~' + $(this).val() + "~,";
    });
    var PanelSurface = "";
    $.each($("input[name='ChkPanelSurface']:checked"), function () {
        PanelSurface = PanelSurface + '~' + $(this).val() + "~,";
    });
    var TESTREQUIRED1 = "";
    $.each($("input[name='TESTREQUIRED1']:checked"), function () {
        TESTREQUIRED1 = TESTREQUIRED1 + '~' + $(this).val() + "~,";
    });
    var TESTREQUIRED2 = "";
    $.each($("input[name='TESTREQUIRED2']:checked"), function () {
        TESTREQUIRED2 = TESTREQUIRED2 + '~' + $(this).val() + "~,";
    });

    GridJdata[ArrCount] = {

        "Buyer": GetSelectedValue("Dv_Buyer")
        , "Style": GetSelectedItemfromDropDown("Dv_Style")
        , "KeyNo": GetSelectedItemfromDropDown("Dv_KeyNo")
        , "Brand": $('#txtBand').val()
        , "Division": $('#txtDivision').val()
        , "ServiceRequired": GetSelectedValue("Dv_ServiceRequired")

        , "SubmitterRecpt": $('#txtSubmitter').val()
        , "SubmitterEmail": $('#txtSubmitter_Email').val()
        , "SubmitterAdd1": $('#txtSubmitter_Address1').val()
        , "SubmitterAdd2": $('#txtSubmitter_Address2').val()
        , "SubmitterTelephone": $('#txtSubmitter_telephone').val()
        , "SubmitterFax": $('#txtSubmitter_FAX').val()


        , "Invoice_Company": $('#txtInvoice_Submitter').val()
        , "Invoice_Email": $('#txtInvoice_Submitter_Email').val()
        , "Invoice_Contact_Person": $('#txtInvoice_Contact_Person').val()
        , "Invoice_Add": $('#txtInvoice_Submitter_Address').val()
        , "Invoice_Tel": $('#txtInvoice_Submitter_telephone').val()
        , "Invoice_Fax": $('#txtInvoice_Submitter_FAX').val()
        //////////////////
        , "FactoryName": $('#txtFactory_Name').val()
        , "Factory_ID": $('#txtFactory_ID').val()
        , "VendorName": $('#txtVendor_Name').val()
        , "Fabric_Supplier": $('#txtSupplier').val()

        , "Vendor_Contact": $('#txtVendor_Contact').val()
        , "VENDOR_EMAIL": $('#txtVendor_Email').val()
        , "VENDOR_PHONE": $('#txtVendor_Phone').val()
        , "VENDOR_ADDRESS": $('#txtVendor_Address').val()

        , "AGENT_CONTACT": $('#txtAgent_Contact').val()
        , "AGENT_EMAIL": $('#txtAgent_Email').val()
        , "AGENT_PHONE": $('#txtAgent_Phone').val()
        , "AGENT_ADDRESS": $('#txtAgent_Address').val()

        , "AgentName": $('#txtAgent_Name').val()
        , "Agent_ID": $('#txtAgent_ID').val()
        , "ENDUSE": EndUse
        , "Color1": $('#txtColor1').val()
        , "Color2": $('#txtColor2').val()
        , "Color3": $('#txtColor3').val()
        , "Color4": $('#txtColor4').val()
        , "Color5": $('#txtColor5').val()
        , "Color6": $('#txtColor6').val()
        , "FabricFinishing": FabricFinishing
        , "FabricDyed": FabricDyed
        , "DYE_TYPE": DyeType
        , "SpecialClaims": Claims
        , "GARMENT_FINISH": GarmentFinishing
        , "PanelSurface": PanelSurface
        , "PanelSurfaceOther": $('#txtPanelSurfaceOther').val()
        , "Fabric_ID": $('#txtMaterial_Code').val()
        , "Tech_Pack": $('#txtTech_Pack').val()
        , "Other_Fabric": $('#txtOther_Fabric').val()
        , "Key_Item": $('#txtKey_Item').val()
        , "Garment_Country_of_Origin": $('#txtCountry_of_origin').val()
        , "Sample_Desc": $('#txtSampleDescription').val()
        , "Department": $('#txtDepartment').val()
        , "Fiber_Content": $('#txtFiber_Content').val()
        , "FabricType": $('#txtFabricType').val()
        , "Fabric_Weight": $('#txtMaterial_Weight').val()
        , "Fabric_Width": $('#txtFabric_Width').val()
        , "YARN_SIZE": $('#txtYarn_Size').val()
        , "Fabric_GARMENTS": $('#txtGarments').val()
        , "LAXLabel": $("input[name='ChkLAXLabel']:checked").val()
        , "Season": $('#txtSeason').val()
        , "TESTREQUIRED1": TESTREQUIRED1
        , "TESTREQUIRED1_Text1": $('#txtTestingRequired_Additional_FullFabric').val()
        , "TESTREQUIRED1_Text2": $('#txtTestingRequired_Additional_AddColor').val()
        , "TESTREQUIRED1_Text3": $('#txtTestingFull_Yarn_Test_Report').val()
        , "TESTREQUIRED1_Text4": $('#txtTestingAdd_Color_Test_Report').val()
        , "TESTREQUIRED1_Text5": $('#txtTestingFull_Fabric_Test_Report').val()
        , "TESTREQUIRED1_Text6": $('#txtTesting_Retest_Please_specify').val()
        , "TESTREQUIRED1_Text7": $('#txtTesting_Previous_Test_Report_no').val()
        , "TESTREQUIRED1_Text8": $('#txtTesting_Other_Previous_Fail_Test_Report_no').val()
        , "TESTREQUIRED2": TESTREQUIRED2
        , "TESTREQUIRED2_Text1": $('#txtTestingRequired_FullFabric').val()
        , "TESTREQUIRED2_Text2": $('#txtTestingRequired_AddColor').val()
        , "TESTREQUIRED2_Text3": $('#txtTestingRequired_Lining_Test').val()
        , "TESTREQUIRED2_Text4": $('#txtTestingRequired_Trim_Test').val()
        , "TESTREQUIRED2_Text5": $('#txtTestingFull_Garment_Test_Report').val()
        , "TESTREQUIRED2_Text6": $('#txtTesting_Please_specify').val()
        , "TESTREQUIRED2_Text7": $('#txtTesting_Individual_Tests_Please_specify').val()
        , "TESTREQUIRED2_Text8": $('#txtTesting_FPU').val()
        , "TESTREQUIRED2_Text9": $('#txtTesting_GPU').val()
        , "Comments_Special_Instructions": $('#txtTesting_Comments_Special_Instructions').val()
        , "ChkAandFOutlet": $("input[name='ChkAandFOutlet']:checked").val()
        , "ChkANF_or_HCo_US_Test_or_Web_Ex_Order": $("input[name='ChkANF_or_HCo_US_Test_or_Web_Ex_Order']:checked").val()
        , "Vendor_Mobile": $("#txtVendor_Mobile").val()
        , "Vendor_Fax": $("#txtVendor_Fax").val()
        , "DyeTypeOther": $("#txtDyeTypeOther").val()
        , "ClaimsOther": $("#txtClaimsOther").val()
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
              { value: "Class_A_and_F" },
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

        if (ReportType == "Class_Belk_Apparel")
            window.location.href = '/ExportOrder/Entry/TestingReport/Default4.aspx';
        else if (ReportType == "Class_Belk_Trim")
            window.location.href = '/ExportOrder/Entry/TestingReport/Default3.aspx';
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
        //modal: true,
        //draggable: false,
        //resizable: false,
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
function ChangeControlTopen(_FromCtrl, _ToCtrl) {
    if ($(_FromCtrl).prop('checked')) {
        $('#' + _ToCtrl).show();
    }
    else {
        $('#' + _ToCtrl).hide();
    }
}

