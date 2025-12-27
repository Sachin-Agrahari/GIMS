const dateNow = Date.now();
const datetime = new Date(dateNow);
const { APIURL } = await import(`/Bundle_JS/Helper/helper.js?v=${dateNow}`)
const { creatingStyleCatalogueItems } = await import(`./Components/Style_Catalogue-0.1.js?v=${dateNow}`)
const { creatingFabricCatalogueItems } = await import(`./Components/Fabric_Catalogue-0.1.js?v=${datetime}`)
const { dropdownPicker } = await import(`/Bundle_JS/utils/dropdownPicker.js?v=${dateNow}`)
const { globalSearchBar } = await import(`/Bundle_JS/utils/globalSearchBar.js?v=${dateNow}`)
// new changes 
const { getPreservedStyleId, getPreservedKeyNumber, getpreservedStyleNo, clearPreservedValues } = await import(`/Bundle_JS/utils/globalSearchBar.js?v=${dateNow}`)
const { dropDownCombo } = await import(`/Bundle_JS/utils//DropDownCombo/dropDownCombo.js?v=${dateNow}`)
const { Get_Buyer_Api, Get_Desc_Api, Get_Fabric_Api, Get_Process } = await import(`../../GlobalApi/Style_Catalogue_Api/ALL_STYLE_CATALOGUE_API.js?v=${dateNow}`)
const { GetPremise } = await import(`/Bundle_JS/GlobalApi/PremiseApi/Get_Premise.js?v=${dateNow}`)
const { toastNotification } = await import(`/Bundle_JS/Helper/Toast_Notification/Toast_ Notification.js?v=${dateNow}`)
// new changes
const { GetStyleReport, GetFabricReport, GetStyleFabricData, GetOtherData } = await import(`/Bundle_JS/GlobalApi/Style_Catalogue_Api/ALL_STYLE_CATALOGUE_API.js?v=${dateNow}`)
const { IgCombo } = await import("/Bundle_JS/utils/igcombo/igcombo.js")
let mobileCatalogueSideBarOpenBtn = document.getElementById("mobile-menu-open-btn")
let mobileCatalogueSideBarCloseBtn = document.getElementById("mobile-menu-close-btn")
let searchStyleBar = document.getElementById("catalogue-style-search")
let catalogueAvailableStatus = document.getElementById("catalogue-available-status")
let styleStatusFilter = document.getElementById("stlye-status-filter")
let styleStatusFilterItems = document.querySelectorAll(".style-status-bar-items")
let fabricStatusFilter = document.getElementById("fabric-status-filter")
let fabricStatusFilterItems = document.querySelectorAll(".catalogue-page-bar-items")
let sideBarNav = document.getElementById("side-bar_nav")
let extraSideFilterBtn = document.getElementById("extra-filter-btn")
let catalogueItemsBox = document.getElementById("catalogue-items-box")
let allPageNavItems = document.querySelectorAll(".catalogue-page-bar-items")
let pageNavItemsWoChk = document.querySelectorAll(".nav-wo-chk")
let pageNavItemsWChk = document.querySelectorAll(".nav-w-chk")
let catalgoueItemsMainContainer = document.getElementById("catalogue-items-box")
let pageCatergoryOptions = document.getElementById("catalogue-page-category")
let fabricDateCheckedOrNot = $("#fabricDateCheckedOrNot")
let rdGrid = document.getElementById("rdGrid")
let rdList = document.getElementById("rdList")
let today = new Date();
let day = today.getDate();  
let monthIndex = today.getMonth();  
let year = today.getFullYear();
 
let customShortMonths = ["Jan", "Feb", "Mar", "Apr", "May", "Jun",
    "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];

let month = customShortMonths[monthIndex];

let catalogueFromDate = `${day}-${month}-${year}`;
let catalogueToDate = `${day}-${month}-${year}`;
console.log("GETDATE",catalogueToDate);
 
let selectedPageCategory = "Fabric"
let FabricdataValue = 5
// new changes
let selectedKeyNumber = "";
let selectedStyleId = "";
let selectedStyleName = "";

let Description = "";

// new variable to handel tabular view
let isTableView = false

let selectedDropDownUnit = []
let selectedDropDownBuyer = []
let selectedDropDownDesc = []
let selectedDropDownFabricName = []
let selectedDropDownColorName = []
let selectedDropDownPrintName = []
let selectedDropDownQualityName = []
let selectedDropDownProcess = []

let isFabricPageActive = true
let statusType = 0
let fetchedData = []
let fetchedStyleFabricData = []
 
export function loaderHTML() {
    catalogueItemsBox.innerHTML = ` 
    <div class="loader-container">
    <span class="loader"></span>
</div>
    `
} 

// changes new
globalSearchBar(searchStyleBar, "", (keyNumber, styleId) => {
    //debugger
    selectedKeyNumber = keyNumber
    selectedStyleId = styleId
     
    if (typeof clearPreservedValues === 'function') {
        clearPreservedValues();
    }

    handlePageCategory(FabricdataValue, "", keyNumber, styleId)
}, "developer")
 
let styleSearchBtn = document.querySelector("#style-search-btn")
let styleSearchOptions = document.querySelectorAll(".style-search-drop li")
let styleSearchSelectorValue = document.getElementById("styleSearchSelector")
dropdownPicker(styleSearchBtn, styleSearchOptions, styleSearchSelectorValue)

// new changes 
pageCatergoryOptions.addEventListener("click", function (e) {
 
    if (e.target.classList.contains("nav-wo-chk")) {
        isFabricPageActive = false;
        allPageNavItems.forEach(ele => {
            ele.classList.remove("active-category");
        });
        pageNavItemsWChk.forEach(ele => {
            ele.checked = false;
        });
        selectedPageCategory = e.target.getAttribute("data-category");
        FabricdataValue = selectedPageCategory != "" ? e.target.getAttribute("data-value") : 5;

        if (selectedPageCategory == "Style") {
            $('.fabricfilter').hide()
        }
        else {
            $('.fabricfilter').show()
        } 
        if (selectedPageCategory !== "Other") {
            $('[data-category="' + (selectedPageCategory == "Fabric" ? "Sample" : "") + '"]').prop('checked', true);
        }
        e.target.classList.add("active-category");
        handlePageCategory(FabricdataValue, e);
    } 
});

$("#btnUnShipped").on("click", function (e) {
     
    $("#btnShipped").removeClass("fabric-status-active");
    $(this).addClass("fabric-status-active");

    $('[data-category="Sample"]').removeClass('fabric-status-active').prop('checked', false);
    $('[data-category="Assorted"]').removeClass('fabric-status-active').prop('checked', false);
    $('[data-category="ForSale"]').removeClass('fabric-status-active').prop('checked', false);
    $('[data-category="Liability"]').removeClass('fabric-status-active').prop('checked', false);
    $('[data-category="Reusable"]').removeClass('fabric-status-active').prop('checked', false);

    let otherValue = $(this).data("value");
    handlePageCategory(otherValue, e);
});

$("#btnShipped").on("click", function (e) {
     
    $("#btnUnShipped").removeClass("fabric-status-active");
    $("#btnShipped").addClass("fabric-status-active");

    $('[data-category="Sample"]').removeClass('fabric-status-active').prop('checked', false);
    $('[data-category="Assorted"]').removeClass('fabric-status-active').prop('checked', false);
    $('[data-category="ForSale"]').removeClass('fabric-status-active').prop('checked', false);
    $('[data-category="Liability"]').removeClass('fabric-status-active').prop('checked', false);
    $('[data-category="Reusable"]').removeClass('fabric-status-active').prop('checked', false);

    let otherValue = $(this).data("value");
    handlePageCategory(otherValue, e);
});
 
$('.fabricStatusFilterItems').on('ckick', function () {
    $("#btnUnShipped").removeClass('fabric-status-active')
    $("#btnShipped").removeClass('fabric-status-active')
})

// changed function
function handlePageCategory(dataValue = "", e = "") {
     //debugger
    $('#sub-qty-input-filter').val('');

    if (selectedPageCategory == "Style") {
        $('#dvGridListRadio').css('display', 'none');
        gettingStyleCatalogueData(catalogueFromDate, catalogueToDate, selectedKeyNumber)
    }
    else if (selectedPageCategory == "Sample" || selectedPageCategory == "Fabric") {
        $('#dvGridListRadio').css("display", "");
        gettingFabricCatalogueData(dataValue, selectedKeyNumber, e)
    }
    else if (selectedPageCategory == "ForSale") {
        gettingFabricCatalogueData(dataValue, selectedKeyNumber, e)
    }
    else if (selectedPageCategory == "Assorted") {
        gettingFabricCatalogueData(dataValue, selectedKeyNumber, e)
    }
    else if (selectedPageCategory == "Liability") {
        gettingFabricCatalogueData(dataValue, selectedKeyNumber, e)
    }
    else if (selectedPageCategory == "Reusable") {
        gettingFabricCatalogueData(dataValue, selectedKeyNumber, e)
    }
    else if (selectedPageCategory == "Dead") {
        gettingDeadStockCatalogueData()
    }
        // new changes
    else if (selectedPageCategory == "Other") {
        gettingFabricCatalogueData(dataValue, selectedKeyNumber, e)
    }
}

function datePickerRange() {
    
    var loginProfile = $('#hdIsAdmin').val();
    var dateFormat = "dd-M-yy";
    var today = new Date();
    var sevenDaysAgo = new Date();
   
    sevenDaysAgo = new Date(2025, 5, 1)
    let from, to;

    if (loginProfile == 1) {
        from = $("#from-date-filter").datepicker({
            dateFormat: dateFormat,
            defaultDate: "+1w",
            changeMonth: true,
            minDate: sevenDaysAgo,
            numberOfMonths: 1
        }).on("change", function () {
            catalogueFromDate = this.value;
            to.datepicker("option", "minDate", getDate(this));
            gettingStyleCatalogueData();
            handlechangeevent(1);
        });

        to = $("#to-date-filter").datepicker({
            dateFormat: dateFormat,
            defaultDate: "+1w",
            changeMonth: true,
            minDate: sevenDaysAgo,
            numberOfMonths: 1
        }).on("change", function () {
            catalogueToDate = this.value;
            from.datepicker("option", "maxDate", getDate(this));
            gettingStyleCatalogueData();
            handlechangeevent(2);
        });
    } else {
        from = $("#from-date-filter").datepicker({
            dateFormat: dateFormat,
            defaultDate: "+1w",
            changeMonth: true,
            numberOfMonths: 1,
            minDate: sevenDaysAgo,
            maxDate: today
        }).on("change", function () {
            catalogueFromDate = this.value;
            to.datepicker("option", "minDate", getDate(this));
            gettingStyleCatalogueData();
            handlechangeevent(1);
        });

        to = $("#to-date-filter").datepicker({
            dateFormat: dateFormat,
            defaultDate: "+1w",
            changeMonth: true,
            numberOfMonths: 1,
            minDate: sevenDaysAgo,
            maxDate: today
        }).on("change", function () {
            catalogueToDate = this.value;
            from.datepicker("option", "maxDate", getDate(this));
            gettingStyleCatalogueData();
            handlechangeevent(2);
        });
    }

    function getDate(element) {
        var date;
        try {
            date = $.datepicker.parseDate(dateFormat, element.value);
        } catch (error) {
            date = null;
        }
        return date;
    }
}
 
function unitFilterDropDown(dataValue, dataLabel, data) {
    let newData = uniqueDataExtractor(data, dataLabel)
    let selectedValues = GetSelectedItemValuesfromDropDown("unit-filter", dataValue, dataLabel)
    console.log(newData, dataLabel, dataValue, "unit-filter", selectedValues)
    let options = {
        checkboxes: true,
        textKey: dataLabel,
        valueKey: dataValue,
        checkboxes: true,
        SelectedValue: selectedValues,
        dropDownWidth: 200,
        placeHolder: "Premises"
    }
    IgCombo("unit-filter", newData, options, () => handlechangeevent(3))
}

function buyerFilterDropDown(dataValue, dataLabel, data) {
    let newData = uniqueDataExtractor(data, dataLabel)
 
    let options = {

        textKey: dataLabel,
        valueKey: dataValue,
        checkboxes: true,
        dropDownWidth: 200,
        placeHolder: "Buyers",
        SelectedValue: GetSelectedItemValuesfromDropDown("buyer-filter", dataValue, dataLabel),
    }
    IgCombo("buyer-filter", newData, options, () => handlechangeevent(4))
}

function descFilterDropDown(dataValue, dataLabel, data) {
    let newData = uniqueDataExtractor(data, dataLabel)
    let options = {
        textKey: dataValue,
        valueKey: dataLabel,
        checkboxes: true,
        dropDownWidth: 200,
        placeHolder: "Description",
        SelectedValue: GetSelectedItemValuesfromDropDown("desc-filter", dataValue, dataLabel),
    }
    IgCombo("desc-filter", newData, options, () => handlechangeevent(5))
}
 
function fabricNameFilterDropdown(dataValue, dataLabel, data) {

    let newData = uniqueDataExtractor(data, dataLabel)
    let options = {
        textKey: dataLabel,
        valueKey: dataValue,
        checkboxes: true,
        selectAll:true,
        dropDownWidth: 200,
        placeHolder: "Fabrics",
        SelectedValue: GetSelectedItemValuesfromDropDown("fabric_name-filter", dataValue, dataLabel),
    }
    IgCombo("fabric_name-filter", newData, options, () => handlechangeevent(6))
}

function colorNameFilterDropdown(data = []) {

    let newData = uniqueDataExtractor(data, "ColorName")
    let text = $(catalogueAvailableStatus).is(":checked") ? "ColorName" : "DataValue"
    let value = $(catalogueAvailableStatus).is(":checked") ? "Colour" : "DataID"
    let selectedValues = GetSelectedItemValuesfromDropDown("color_name-filter", value, text)

    let source = $(catalogueAvailableStatus).is(":checked") ? newData : `${APIURL}/colour/GetAutoColours?Prefix=`
    let options = {
        autoComplete: $(catalogueAvailableStatus).is(":checked") ? false : true,
        textKey: text,
        valueKey: value,
        checkboxes: true,
        autoSuggestion: $(catalogueAvailableStatus).is(":checked") ? false : true,
        filteringType: $(catalogueAvailableStatus).is(":checked") ? "local" : "remote",
        dropDownWidth: 200,
        placeHolder: "Colors",
        SelectedValue: selectedValues,
    }
    IgCombo("color_name-filter", source, options, () => handlechangeevent(7))
}

function printNameFilterDropdown(data = []) {
    let newData = uniqueDataExtractor(data, $(catalogueAvailableStatus).is(":checked") ? "PrintName" : "DataValue")
    let text = $(catalogueAvailableStatus).is(":checked") ? "PrintName" : "DataValue"
    let value = $(catalogueAvailableStatus).is(":checked") ? "print" : "DataID"
    let selectedValues = GetSelectedItemValuesfromDropDown("print_name-filter", value, text)

    let source = $(catalogueAvailableStatus).is(":checked") ? newData : `${APIURL}/Print/GetAutoPrints?Prefix=`
    let options = {
        autoComplete: $(catalogueAvailableStatus).is(":checked") ? false : true,
        textKey: text,
        valueKey: value,
        checkboxes: true,
        autoSuggestion: $(catalogueAvailableStatus).is(":checked") ? false : true,
        filteringType: $(catalogueAvailableStatus).is(":checked") ? "local" : "remote",
        dropDownWidth: 200,
        placeHolder: "Prints",
        SelectedValue: selectedValues
    }
    IgCombo("print_name-filter", source, options, () => handlechangeevent(8))
}

function qualityNameFilterDropdown(fabricId = "", data = []) {
    debugger
    let newData = uniqueDataExtractor(data, "QUALITYName")
    let text = $(catalogueAvailableStatus).is(":checked") ? "QUALITYName" : "DataValue"
    let value = $(catalogueAvailableStatus).is(":checked") ? "Quality" : "Id"
    let selectedValues = GetSelectedItemValuesfromDropDown("quality_name-filter", value, text)
    let source = $(catalogueAvailableStatus).is(":checked") ? newData : `${APIURL}/Quality/GetAutoQualitys?FabricID=${fabricId}&Prefix=`
    let options = {
        autoComplete: $(catalogueAvailableStatus).is(":checked") ? false : true,
        textKey: text,
        valueKey: value,
        checkboxes: true,
        autoSuggestion: $(catalogueAvailableStatus).is(":checked") ? false : true,
        filteringType: $(catalogueAvailableStatus).is(":checked") ? "local" : "remote",
        dropDownWidth: 200,
        placeHolder: "Quality",
        SelectedValue: selectedValues
    }
    IgCombo("quality_name-filter", source, options, () => handlechangeevent(9))
}

function processFilterDropdown(dataValue, dataLabel, data) {
    let newData = uniqueDataExtractor(data, dataLabel)
    let options = {
        autoComplete: false,
        textKey: dataLabel,
        valueKey: dataValue,
        checkboxes: true,
        dropDownWidth: 200,
        placeHolder: "Process",
        SelectedValue: GetSelectedItemValuesfromDropDown("process-filter", dataValue, dataLabel),
    }

    IgCombo("process-filter", newData, options, () => handlechangeevent(10))

}

$("#sub-qty-select-filter").on("change", function () {
    handlechangeevent(11)
})

$("#sub-qty-input-filter").on("input", function () {
    handlechangeevent(11)
})

$('#sub-qty-input-filter').on('keyup', function (e) {
    if (e.keyCode == 13) {
        let extreaFilterSidebar = document.querySelector(".extra-filter-sidebar")
        if (extreaFilterSidebar.style.transform == "translate(0px)") {
            extreaFilterSidebar.style.transform = "translateX(500px)"
        } else {
            extreaFilterSidebar.style.transform = "translate(0px)"
        }
    }

});
 
$("#Rec-date-From-filter").datepicker({
    dateFormat: "dd-M-yy"
}).on("change", function () {
    var fromDate = $(this).datepicker("getDate");
    if (fromDate) {
        $("#Rec-date-To-filter").datepicker("option", "minDate", fromDate);
    }
    handleReceivedFromToDateFilter();
});

$("#Rec-date-To-filter").datepicker({
    dateFormat: "dd-M-yy"
}).on("change", function () {
    var toDate = $(this).datepicker("getDate");
    if (toDate) {
        $("#Rec-date-From-filter").datepicker("option", "maxDate", toDate);
    }
        handleReceivedFromToDateFilter();
});

$("#shipped-date-From-filter").datepicker({
    dateFormat: "dd-M-yy"
}).on("change", function () {
    var toDate = $(this).datepicker("getDate");
    if (toDate) {
        $("#shipped-date-From-filter").datepicker("option", "maxDate", toDate);
    }
    handleShippedFromToDateFilter();
});

$("#shipped-date-To-filter").datepicker({
    dateFormat: "dd-M-yy"
}).on("change", function () {
    var toDate = $(this).datepicker("getDate");
    if (toDate) {
        $("#shipped-date-To-filter").datepicker("option", "maxDate", toDate);
    }
    handleShippedFromToDateFilter();
});

function handleReceivedFromToDateFilter() {
    var fromDateStr = $("#Rec-date-From-filter").val();
    var toDateStr = $("#Rec-date-To-filter").val();

    if (fromDateStr === "" && toDateStr !== "") {
        alert("Please select From Date.");
        return;
    }

    if (toDateStr === "" && fromDateStr !== "") { 
        $("#Rec-date-To-filter").focus();
        return;
    }

    if (fromDateStr !== "" && toDateStr !== "") { 
        var fromDate = $.datepicker.parseDate("dd-M-yy", fromDateStr);
        var toDate = $.datepicker.parseDate("dd-M-yy", toDateStr);

        if (toDate < fromDate) {
            alert("To Date cannot be earlier than From Date.");
            $("#Rec-date-To-filter").val(""); 
            return;
        }
        dataFilteration();
    }
}

function handleShippedFromToDateFilter() {
    var fromDateStr = $("#shipped-date-From-filter").val();
    var toDateStr = $("#shipped-date-To-filter").val();

    if (fromDateStr === "" && toDateStr !== "") {
        alert("Please select From Date.");
       
        return;
    }

    if (toDateStr === "" && fromDateStr !== "") { 
        $("#shipped-date-To-filter").focus();
        return;
    }

    if (fromDateStr !== "" && toDateStr !== "") { 
        var fromDate = $.datepicker.parseDate("dd-M-yy", fromDateStr);
        var toDate = $.datepicker.parseDate("dd-M-yy", toDateStr);

        if (toDate < fromDate) {
            alert("To Date cannot be earlier than From Date.");
            $("#shipped-date-To-filter").val(""); 
            return;
        }
        dataFilteration();
    }
}
 
mobileCatalogueSideBarOpenBtn.addEventListener("click", function () {
    sideBarNav.style.transform = "translate(0%,0%)"
})

mobileCatalogueSideBarCloseBtn.addEventListener("click", function () {
    sideBarNav.style.transform = "translate(-100%,0%)"
})
 
function initialPageLoading() {
    $(`#from-date-filter`).val(catalogueFromDate)
    $(`#to-date-filter`).val(catalogueToDate)
    selectedPageCategory = document.querySelector('.active-category').getAttribute('data-category');
    FabricdataValue = document.querySelector('.active-category').getAttribute('data-value');
    if (selectedPageCategory == "Style") {
        $(".style-filter").show()
        $(".fabric-filter").hide()
        $('.fabricfilter').hide()
    }
    else{
        $(".style-filter").hide()
        $(".fabric-filter").show()
        $('.fabricfilter').show()
    } 
    $('#rdGrid').prop('checked', true); 
    datePickerRange() 
    handlePageCategory(FabricdataValue, selectedPageCategory)
    dropDrownBindWithApi() 
}
 
function gettingStyleCatalogueData() {
    
    let fabricIds = $("#fabric_name-filter-select-list").val() ?.join(",")
    let colorIds = $("#color_name-filter-select-list").val() ?.join(",")
    let printIds = $("#print_name-filter-select-list").val() ?.join(",")
    let qualityIds = $("#quality_name-filter-select-list").val() ?.join(",")
    statusType = $(".style-status-active").attr("data-value");

    loaderHTML();
    GetProductionStyleFabricListData();
    GetStyleReport(catalogueFromDate, catalogueToDate, statusType, selectedKeyNumber, fabricIds, printIds, colorIds, qualityIds)
        .then(data => {

            fetchedData = [...data]
        }).then(() => {

            dataFilteration(fetchedData, statusType)
            if ($(`#catalogue-available-status`).is(":checked")) {
                dropDrownBindWithLocalData()
            }
        })

}

function handleStyleStatus() {
    
    if (selectedPageCategory == "Style") {
        styleStatusFilter.addEventListener("click", function (e) {
            if (e.target.getAttribute("data-value") == ("" || undefined || null)) return
            styleStatusFilterItems.forEach(el => el.classList.remove("style-status-active"))
            statusType = e.target.getAttribute("data-value")
            e.target.classList.add("style-status-active")

            gettingStyleCatalogueData();
           
        })
    }
    else{
        fabricStatusFilter.addEventListener("click", function (e) {
            
            if (e.target.getAttribute("data-value") == ("" || undefined || null)) return
            fabricStatusFilterItems.forEach(el => el.classList.remove("fabric-status-filter"))
            statusType = e.target.getAttribute("data-value")
            e.target.classList.add("fabric-status-filter")

            gettingStyleCatalogueData()
        })
    }
   
}

function hundleFabricStatus() {
    fabricStatusFilter.addEventListener("click", function (e) {

        if (e.target.id == "btnShipped")
        {
            return;
        }
        if (e.target.id == "btnUnShipped")
        {
            return;
        }
        
        else {
            if (e.target.getAttribute("data-value") == ("" || undefined || null)) return
            statusType = e.target.getAttribute("data-value")

            e.target.classList.toggle("fabric-status-active");

            selectedPageCategory = e.target.getAttribute("data-category");

            var $checkbox = $('[data-category="' + selectedPageCategory + '"]');
            var newCheckedState = !$checkbox.prop('checked');
            $checkbox.prop('checked', newCheckedState);
            $checkbox.toggleClass('fabric-status-active', newCheckedState);

            const checkedDataValues = Array.from(document.querySelectorAll('.nav-w-chk:checked'))
                .map(item => item.getAttribute('data-value'))
                .filter(val => val !== null && val !== '');

            if (checkedDataValues.length > 0) {
                FabricdataValue = checkedDataValues.join();
            }
            else {
                FabricdataValue = 5;
                allPageNavItems.forEach(ele => {
                    ele.classList.remove("fabric-status-active")
                })
                $('[data-category="Sample"]').addClass('fabric-status-active');
                $('[data-category="Sample"]').prop('checked', true);
            }

            handlePageCategory(FabricdataValue, e)
        }
    })
}

rdGrid.addEventListener("change", function () {
    $('#btnPrint').css('display', 'none');
    handlePageCategory(FabricdataValue);
})

rdList.addEventListener("change", function () {
    $('#btnPrint').css("display", "");
    handlePageCategory(FabricdataValue);
})

//changed function new
function gettingFabricCatalogueData(dataValue, keyNumber, e) {
   
    if (dataValue != 18 || dataValue !== 19) {
        isTableView = false
        $('#list').show();
        $('#grid').show();
        $(this).addClass("fabric-status-active")
        $('#filterTab').css("margin-top", "40px");
    }



    if (dataValue == 1) { 
        toastNotification("Assorted Data is loading...", 5000)
    }
    if (dataValue == null) { 
        dataValue = statusType = $(".fabric-status-active").attr("data-value");
    }
    else if (dataValue == 8) { 
        toastNotification("For Sale Data is loading...", 5000)
    }
    else if (dataValue == 3) { 
        toastNotification("Liability Data is loading...", 5000)
    }
    else if (dataValue == 10) { 
        toastNotification("Reusable Data is loading...", 5000)
    }
    else if (dataValue == 5) { 
        toastNotification("Sample Data is loading...", 5000)
    }
     
    let styleFilterParams = "";
    if (selectedStyleId && selectedKeyNumber) {
        styleFilterParams = `&StyleId=${selectedStyleId}&KeyNumber=${selectedKeyNumber}`;
    }
     debugger
    if (dataValue == 18 || dataValue == 19) {
        $('#filterTab').css("margin-top", "40px");
        let IsShipped = 1

        if (dataValue == 19) {
            IsShipped = 0
        }

        isTableView = true
        $('#list').hide();
        $('#grid').hide();
    
        loaderHTML()

        GetOtherData('', '', '', '', '', '', '', IsShipped)
            .then(data => {
                console.log("Raw Other Data:", data);

                if (!data || data.length === 0) {
                    catalogueItemsBox.innerHTML = "<h5 class='text-center'>No data available for Other section.</h5>"
                    return;
                }
                debugger
                data = JSON.parse(data);
                fetchedData = data;
                 //new
                if (selectedStyleId && selectedKeyNumber) {
                    fetchedData = fetchedData.filter(item => {
                        return item.StyleId == selectedStyleId ||
                            item.Key_Number == selectedKeyNumber ||
                            item.KEY_NUMBER == selectedKeyNumber;
                    });
                }

                dataFilteration(dataValue);

                if ($(`#catalogue-available-status`).is(":checked")) {
                    dropDrownBindWithLocalData();
                }
            }).catch(error => {
                console.error("Error loading Other data:", error);
                catalogueItemsBox.innerHTML = "<h5 class='text-center'>Error loading Other data.</h5>";
            });
        return
    }

    var ShipFromDate = $('#shipped-date-From-filter').val();
    var ShipToDate = $('#shipped-date-To-filter').val();
    var RecFromDate = $('#Rec-date-From-filter').val();
    var RecToDate = $('#Rec-date-To-filter').val();

    //let GroupValue = $('#chkGroup').val()

    //var GroupStyle = GroupValue
    //var List = 1;
    //var checkedRadioType = $('input[name="inlineRadioOptions"]:checked').val();
    //if (checkedRadioType == "Grid") {
    //    GroupStyle = 'Y'
    //    List = 0;
    //}

    // inside gettingFabricCatalogueData()

    let GroupStyle = $('#chkGroup').is(':checked') ? 'Y' : 'N';
    let List = 1;

    if ($('input[name="inlineRadioOptions"]:checked').val() === "Grid") {
        //GroupStyle = 'Y';
        List = 0;
    }


    //if (selectedKeyNumber !== "" || selectedStyleId !== "") {
    //    GroupStyle = 'N'
    //}
    
    loaderHTML()

    GetFabricReport(dataValue, $(fabricDateCheckedOrNot).is(':checked') ? catalogueFromDate : "", $(fabricDateCheckedOrNot).is(':checked') ? catalogueToDate : ""
        , keyNumber, null, null, null, null, null, GroupStyle, List, ShipFromDate, ShipToDate, RecFromDate, RecToDate)
        .then(data => {
            fetchedData = [...data]
        }).then(() => {

            if (selectedStyleId && selectedKeyNumber) {
                fetchedData = fetchedData.filter(item => {
                    return item.StyleId == selectedStyleId ||
                        item.Key_Number == selectedKeyNumber ||
                        item.KEY_NUMBER == selectedKeyNumber;
                });
            }


            dataFilteration(dataValue)
            if ($(`#catalogue-available-status`).is(":checked")) {
                dropDrownBindWithLocalData()
            }
        })
}
  
function gettingDeadStockCatalogueData() {

    toastNotification("Dead stock data is loading...", 1000)
    $(".style-filter").hide()
    $(catalgoueItemsMainContainer).html("<h5 class='text-center'>Dead stock data is not available.</h5>")
}
 
catalogueAvailableStatus.addEventListener("change", function () {
    if (this.checked) {
        dropDrownBindWithLocalData()
    } else {
        dropDrownBindWithApi()
    }
})

function GetKeyNoForStyleCatalogue() {
    let filteredDataTemp = fetchedStyleFabricData;

    let buyerSelectedData = GetSelectedItemValuesfromDropDown("buyer-filter", $(catalogueAvailableStatus).is(":checked") ? selectedPageCategory == "Style" ? "BuyerID" : "BuyerID" : "DataID", $(catalogueAvailableStatus).is(":checked") ? selectedPageCategory == "Style" ? "BuyerAlias" : "buyername" : "Alias");
    let descSelectedData = GetSelectedItemfromDropDown("desc-filter", $(catalogueAvailableStatus).is(":checked") ? "DESCRIPTION" : "DataID", $(catalogueAvailableStatus).is(":checked") ? "DESCRIPTION" : "DataValue");
    let fabricNameSelectedData = GetSelectedItemValuesfromDropDown("fabric_name-filter", $(catalogueAvailableStatus).is(":checked") ? "FABRIC" : "DataId", $(catalogueAvailableStatus).is(":checked") ? "FabricName" : "DataValue");
    let printNameSelectedData = GetSelectedItemValuesfromDropDown("print_name-filter", $(catalogueAvailableStatus).is(":checked") ? "print" : "DataID", $(catalogueAvailableStatus).is(":checked") ? "PrintName" : "DataValue");
    let colorNameSelectedData = GetSelectedItemValuesfromDropDown("color_name-filter", $(catalogueAvailableStatus).is(":checked") ? "Colour" : "DataID", $(catalogueAvailableStatus).is(":checked") ? "ColorName" : "DataValue");
    let qyalityNameSelectedData = GetSelectedItemValuesfromDropDown("quality_name-filter", $(catalogueAvailableStatus).is(":checked") ? "Quality" : "Id", $(catalogueAvailableStatus).is(":checked") ? "QUALITYName" : "DataValue");
    let processSelectedData = GetSelectedItemfromDropDown("process-filter", $(catalogueAvailableStatus).is(":checked") ? "Process" : "Process_Type", $(catalogueAvailableStatus).is(":checked") ? "Process" : "Process_Type");
     
    if (buyerSelectedData ?.length > 0 && filteredDataTemp.length > 0 ) {
        filteredDataTemp = filteredDataTemp.filter(orgData => {
            if (buyerSelectedData.find(selData => selData == orgData.BuyerID)) {
                return orgData
            }
        })
    }

    if (descSelectedData ?.length > 0 && filteredDataTemp.length > 0 ) {
        filteredDataTemp = filteredDataTemp.filter(orgData => {
            if (descSelectedData.find(selData => selData == orgData.DESCRIPTION)) {
                return orgData
            }
        })
    }
     
    if (fabricNameSelectedData ?.length > 0 && filteredDataTemp.length > 0  ) {
        filteredDataTemp = filteredDataTemp.filter(orgData => {

            if (fabricNameSelectedData.find(selData => selData == orgData.FABRIC)) {
                return orgData
            }
        })
    }
    if (printNameSelectedData ?.length > 0 && filteredDataTemp.length > 0  ) {
        filteredDataTemp = filteredDataTemp.filter(orgData => {

            if (printNameSelectedData.find(selData => selData == orgData.print)) {
                return orgData
            }
        })
    }
    if (colorNameSelectedData ?.length > 0 && filteredDataTemp.length > 0  ) {
        filteredDataTemp = filteredDataTemp.filter(orgData => {

            if (colorNameSelectedData.find(selData => selData == orgData.Colour)) {
                return orgData
            }
        })
    }
    if (qyalityNameSelectedData ?.length > 0 && filteredDataTemp.length > 0  ) {
        filteredDataTemp = filteredDataTemp.filter(orgData => {

            if (qyalityNameSelectedData.find(selData => selData == orgData.Quality)) {
                return orgData
            }
        })
    }
    if (processSelectedData ?.length > 0 && filteredDataTemp.length > 0  ) {
        filteredDataTemp = filteredDataTemp.filter(orgData => {

            if (processSelectedData.find(selData => selData == orgData.Process)) {
                return orgData
            }
        })
    }

    const set = new Set();
    filteredDataTemp.map(orgData => { set.add(orgData.Key_Number) })
    return Array.from(set);
}

function dataFilteration(fabricType) {
    debugger
    let unitSelectedData = GetSelectedItemValuesfromDropDown("unit-filter", "CompCode", selectedPageCategory == "Style" ? "N_CompCode" : "Premises");
    let buyerSelectedData = GetSelectedItemfromDropDown("buyer-filter", $(catalogueAvailableStatus).is(":checked") ? selectedPageCategory == "Style" ? "BuyerAlias" : "buyername" : "DataID", $(catalogueAvailableStatus).is(":checked") ? selectedPageCategory == "Style" ? "BuyerAlias" : "buyername" : "Alias");
    let descSelectedData = GetSelectedItemfromDropDown("desc-filter", $(catalogueAvailableStatus).is(":checked") ? "DESCRIPTION" : "DataID", $(catalogueAvailableStatus).is(":checked") ? "DESCRIPTION" : "DataValue");
    let fabricNameSelectedData = GetSelectedItemfromDropDown("fabric_name-filter", $(catalogueAvailableStatus).is(":checked") ? "FABRIC" : "DataId", $(catalogueAvailableStatus).is(":checked") ? "FabricName" : "DataValue");
    let printNameSelectedData = GetSelectedItemfromDropDown("print_name-filter", $(catalogueAvailableStatus).is(":checked") ? "print" : "DataID", $(catalogueAvailableStatus).is(":checked") ? "PrintName" : "DataValue");
    let colorNameSelectedData = GetSelectedItemfromDropDown("color_name-filter", $(catalogueAvailableStatus).is(":checked") ? "Colour" : "DataID", $(catalogueAvailableStatus).is(":checked") ? "ColorName" : "DataValue");
    let qyalityNameSelectedData = GetSelectedItemfromDropDown("quality_name-filter", $(catalogueAvailableStatus).is(":checked") ? "QUALITYName" : "Id", $(catalogueAvailableStatus).is(":checked") ? "QUALITYName" : "DataValue");
    let processSelectedData = GetSelectedItemfromDropDown("process-filter", $(catalogueAvailableStatus).is(":checked") ? "Process" : "Process_Type", $(catalogueAvailableStatus).is(":checked") ? "Process" : "Process_Type");

    let qtyFabricFilterValue = $("#sub-qty-select-filter").val();
    let qtyFabricFilterInputValue = $("#sub-qty-input-filter").val();

    const preservedStyleId = getPreservedStyleId();
    const preservedKeyNumber = getPreservedKeyNumber();
    const preservedStyleName = getpreservedStyleNo();    

    let filteredData = fetchedData;

    if (preservedStyleId || preservedKeyNumber) {
        showSelectedStyleInfo(preservedKeyNumber, preservedStyleId);
    }

    // -----------------------------------------
    //new chnages
    // -----------------------------------------
    if ((preservedStyleId || preservedKeyNumber) && filteredData.length > 0) {
        filteredData = filteredData.filter(orgData => {
            const styleIdMatch =
                orgData.StyleID == preservedStyleId ||
                orgData.StyleId == preservedStyleId;

            const keyNumberMatch =
                orgData.Key_Number == preservedKeyNumber ||
                orgData.KEY_NUMBER == preservedKeyNumber ||
                orgData.KeyNumber == preservedKeyNumber;

            return styleIdMatch || keyNumberMatch;
        });

        console.log("After style/keyNumber filtering:", filteredData.length);
    }

    // ---------------------------------------------------
    // new changes
    // ---------------------------------------------------
    if (
        filteredData.length === fetchedData.length &&    
        preservedStyleName && preservedStyleName.trim() !== "")
    {
        filteredData = filteredData.filter(orgData => {
            return orgData.StyleNo == preservedStyleName ||
                orgData.Style == preservedStyleName ||
                orgData.StyleName == preservedStyleName;
        });

        console.log("After preserved StyleName fallback:", filteredData.length);
    }
      

    if (unitSelectedData ?.length > 0 && filteredData.length > 0) {
        filteredData = filteredData.filter(orgData =>
            unitSelectedData.includes(orgData ?.CompCode ?.trim())
        );
    }

    if (buyerSelectedData ?.length > 0 && filteredData.length > 0) {
        filteredData = filteredData.filter(orgData =>
            buyerSelectedData.includes(selectedPageCategory == "Style" ? orgData.BuyerAlias : orgData.buyername)
        );
    }

    if (descSelectedData ?.length > 0 && filteredData.length > 0) {
        filteredData = filteredData.filter(orgData =>
            descSelectedData.includes(orgData.DESCRIPTION)
        );
    }

    if (selectedPageCategory == "Style") {
        const KeyList = GetKeyNoForStyleCatalogue();
        if (KeyList.length > 0) {
            filteredData = filteredData.filter(orgData =>
                KeyList.includes(orgData.Key_Number)
            );
        }
    }

    if ((!preservedStyleId && !preservedKeyNumber) || selectedPageCategory != "Style") {

        if (fabricNameSelectedData ?.length > 0 && selectedPageCategory != "Style") {
            filteredData = filteredData.filter(orgData =>
                fabricNameSelectedData.includes(orgData.FabricName)
            );
        }

        if (printNameSelectedData ?.length > 0 && selectedPageCategory != "Style") {
            filteredData = filteredData.filter(orgData =>
                orgData.PrintName && printNameSelectedData.includes(orgData.PrintName)
            );
        }

        if (colorNameSelectedData ?.length > 0 && selectedPageCategory != "Style") {
            filteredData = filteredData.filter(orgData =>
                colorNameSelectedData.includes(orgData.ColorName)
            );
        }

        //if (qyalityNameSelectedData ?.length > 0 && selectedPageCategory != "Style") {
        //    filteredData = filteredData.filter(orgData =>
        //        qyalityNameSelectedData.includes(orgData.QUALITYName)
        //    );
        //}
        if (qyalityNameSelectedData ?.length > 0 && selectedPageCategory != "Style") {
            filteredData = filteredData.filter(orgData =>
                qyalityNameSelectedData.map(x => x.trim()).includes(orgData.QUALITYName.trim())
            );
        }

    }

    if (processSelectedData ?.length > 0 && filteredData.length > 0) {
        filteredData = filteredData.filter(orgData =>
            processSelectedData.includes(orgData.Process)
        );
    }

    if (qtyFabricFilterValue != "" && qtyFabricFilterInputValue != "") {
        filteredData = filteredData.filter(el =>
            qtyFabricFilterValue == ">=" ?
                el.Act_LeftOver >= qtyFabricFilterInputValue :
                el.Act_LeftOver <= qtyFabricFilterInputValue
        );
    }
     
    // NEW CHAGES
    if (selectedPageCategory == "Style") {
        creatingStyleCatalogueItems(filteredData, statusType);
    } else {
        let GroupStyle = $('input[name="inlineRadioOptions"]:checked').val() == "Grid" ? "Y" : "N";
        if (isTableView) GroupStyle = "TableView";
        creatingFabricCatalogueItems(filteredData, fabricType, GroupStyle);
    }
}

//new function
function showSelectedStyleInfo(keyNumber, styleId) {
    const existingInfo = document.querySelector('.selected-style-info');
    if (existingInfo) {
        existingInfo.remove();
    }

    if (!keyNumber && !styleId) return;

    const styleInfoContainer = document.createElement('div');
    styleInfoContainer.className = 'selected-style-info';
    styleInfoContainer.style.cssText = `
        background: #e3f2fd;
        padding: 10px 15px;
        border-radius: 8px;
        margin: 10px 0;
        border-left: 4px solid #0A6081;
        font-size: 14px;
        box-shadow: 0 2px 4px rgba(0,0,0,0.1);
    `;

    styleInfoContainer.innerHTML = `
        <strong>📋 Filtered by:</strong> 
        ${styleId ? `Style ID: ${styleId}` : ''} 
        ${styleId && keyNumber ? '|' : ''}
        ${keyNumber ? `Key Number: ${keyNumber}` : ''}
        <button id="clearStyleFilter" style="margin-left: 15px; padding: 4px 12px; background: #ff6b6b; color: white; border: none; border-radius: 4px; cursor: pointer; font-size: 12px;">
            Clear Filter
        </button>
    `;
 
    const actionContainer = document.getElementById('catalogue-action-container');
    if (actionContainer && actionContainer.parentNode) {
        actionContainer.parentNode.insertBefore(styleInfoContainer, actionContainer.nextSibling);
    }
     
    document.getElementById('clearStyleFilter').addEventListener('click', function () {
        clearStyleFilter();
    });
}

// new function
function clearStyleFilter() {
 
    selectedKeyNumber = "";
    selectedStyleId = "";
     
    if (typeof clearPreservedValues === 'function') {
        clearPreservedValues();
    }
     
    const searchInput = document.getElementById('searchInput');
    const keyNumInput = document.getElementById('global-style-search-keyNum');
    if (searchInput) searchInput.value = '';
    if (keyNumInput) keyNumInput.value = '';
     
    const styleInfo = document.querySelector('.selected-style-info');
    if (styleInfo) {
        styleInfo.remove();
    }
    handlePageCategory(FabricdataValue);
}

function dropDrownBindWithApi() {
    Get_Buyer_Api().then(data => buyerFilterDropDown("DataID", "Alias", data))
    Get_Desc_Api().then(data => descFilterDropDown("DataID", "DataValue", data))
    GetPremise().then(data => unitFilterDropDown("CompCode", "N_CompCode", data))
}

function GetProductionStyleFabricListData() {
    GetStyleFabricData("", catalogueFromDate, catalogueToDate, statusType, Description, selectedKeyNumber)
        .then(data => {
            fetchedStyleFabricData = [...data]
        })
} 

function dropDrownBindWithLocalData() {
     //debugger
    if (selectedPageCategory == "Style") {
        unitFilterDropDown("CompCode", "N_CompCode", fetchedData)
        buyerFilterDropDown("BuyerID", "BuyerAlias", fetchedData)
        descFilterDropDown("DESCRIPTION", "DESCRIPTION", fetchedData)
        fabricNameFilterDropdown("FABRIC", "FabricName", fetchedStyleFabricData)
        colorNameFilterDropdown(fetchedStyleFabricData)
        printNameFilterDropdown(fetchedStyleFabricData)
        processFilterDropdown("Process", "Process", fetchedStyleFabricData)
        qualityNameFilterDropdown("", fetchedStyleFabricData)

    } else {

        unitFilterDropDown("CompCode", "Premises", fetchedData)
        buyerFilterDropDown("BuyerID", "buyername", fetchedData)
        fabricNameFilterDropdown("FABRIC", "FabricName", fetchedData)
        descFilterDropDown("DESCRIPTION", "DESCRIPTION", fetchedData)
        colorNameFilterDropdown(fetchedData)
        printNameFilterDropdown(fetchedData)
        processFilterDropdown("Process", "Process", fetchedData)
        qualityNameFilterDropdown("", fetchedData)
    }
}
 
function handlechangeevent(type) {
     
    let dropDownFilteredDataArr = []
    if ($(catalogueAvailableStatus).is(":checked")) {
        dropDownFilteredDataArr = applyDropDownFilterData(type)
    }
    const matchedData = dropDownFilteredDataArr;
  
    if (type == 1) {
        if ($(catalogueAvailableStatus).is(":checked")) {
        } else {
        }
    }
    if (type == 2) {
        if ($(catalogueAvailableStatus).is(":checked")) {
        } else {
        }
    }
    if (type == 3) {
 
        if ($(catalogueAvailableStatus).is(":checked")) {
            if (selectedPageCategory == "Style") {
                buyerFilterDropDown("BuyerID", "BuyerAlias", matchedData)

            } else {
                buyerFilterDropDown("BuyerID", "buyername", matchedData)
                fabricNameFilterDropdown("FABRIC", "FabricName", matchedData)
                printNameFilterDropdown(matchedData)
                colorNameFilterDropdown(matchedData)
                qualityNameFilterDropdown("", matchedData)
                processFilterDropdown("Process", "Process", matchedData)
            }

            descFilterDropDown("DESCRIPTION", "DESCRIPTION", matchedData)

        } else {
        }
    }
    if (type == 4) {
        if ($(catalogueAvailableStatus).is(":checked")) {
            fabricNameFilterDropdown("FABRIC", "FabricName", matchedData)
            colorNameFilterDropdown(matchedData)
            printNameFilterDropdown(matchedData)
            qualityNameFilterDropdown("", matchedData)
            processFilterDropdown("Process", "Process", matchedData)
             
            descFilterDropDown("DESCRIPTION", "DESCRIPTION", matchedData)
        } else {
             
        }
    }
    if (type == 5) {
        fabricNameFilterDropdown("FABRIC", "FabricName", matchedData)
        colorNameFilterDropdown(matchedData)
        printNameFilterDropdown(matchedData)
        qualityNameFilterDropdown(matchedData)
        processFilterDropdown("Process", "Process", matchedData)
    }
    if (type == 6) {
        if ($(catalogueAvailableStatus).is(":checked")) {

            colorNameFilterDropdown(matchedData)
            printNameFilterDropdown(matchedData)
            qualityNameFilterDropdown("", matchedData)
            processFilterDropdown("Process", "Process", matchedData)
        } else {

            if (selectedPageCategory == "Style") {
                gettingStyleCatalogueData()
            }
        }
    }
    if (type == 7) {

        if ($(catalogueAvailableStatus).is(":checked")) {
            printNameFilterDropdown(matchedData)
            qualityNameFilterDropdown("", matchedData)
            processFilterDropdown("Process", "Process", matchedData)
        } else {
            if (selectedPageCategory == "Style") {
                gettingStyleCatalogueData()
            } 
        }
    }
    if (type == 8) {

        if ($(catalogueAvailableStatus).is(":checked")) {
            qualityNameFilterDropdown("", matchedData)
            processFilterDropdown("Process", "Process", matchedData)

        } else {
            if (selectedPageCategory == "Style") {
                gettingStyleCatalogueData()
            } 
        }
    }
    if (type == 9) {
        if ($(catalogueAvailableStatus).is(":checked")) {

            processFilterDropdown("Process", "Process", matchedData)
        } else {
            if (selectedPageCategory == "Style") {
                gettingStyleCatalogueData()
            } 
        }
    }
    if (type == 10) {
        if ($(catalogueAvailableStatus).is(":checked")) {
        } else { 
        }
    }
    if (type == 11) 
    { 
    }
    if (type == 12)  
    {
         
    }
     
    dataFilteration()
}
 
function uniqueDataExtractor(data = [], dataKey) {
    if (!data.length) return
    let exsist = ""

    let notNullData = data.filter(el => {
        if (el[dataKey] != null) {

            return el
        }
    })

    let sortedValue = notNullData.sort((a, b) => {
        if (a[dataKey] == undefined || b[dataKey] == undefined) return
        return a[dataKey].localeCompare(b[dataKey])
    })


    let newVal = sortedValue.filter((el) => {
        if (exsist != undefined && exsist != el[dataKey]) {
            exsist = el[dataKey]
            return el
        }

    })
    return newVal
}

function applyDropDownFilterData(type) {
    let unitSelectedData = GetSelectedItemValuesfromDropDown("unit-filter", "CompCode", selectedPageCategory == "Style" ? "N_CompCode" : "Premises");
    let buyerSelectedData = GetSelectedItemValuesfromDropDown("buyer-filter", $(catalogueAvailableStatus).is(":checked") ? selectedPageCategory == "Style" ? "BuyerID" : "BuyerID" : "DataID", $(catalogueAvailableStatus).is(":checked") ? selectedPageCategory == "Style" ? "BuyerAlias" : "buyername" : "Alias");
    let descSelectedData = GetSelectedItemfromDropDown("desc-filter", $(catalogueAvailableStatus).is(":checked") ? "DESCRIPTION" : "DataID", $(catalogueAvailableStatus).is(":checked") ? "DESCRIPTION" : "DataValue");
    let fabricNameSelectedData = GetSelectedItemValuesfromDropDown("fabric_name-filter", $(catalogueAvailableStatus).is(":checked") ? "FABRIC" : "DataId", $(catalogueAvailableStatus).is(":checked") ? "FabricName" : "DataValue");
    let printNameSelectedData = GetSelectedItemValuesfromDropDown("print_name-filter", $(catalogueAvailableStatus).is(":checked") ? "print" : "DataID", $(catalogueAvailableStatus).is(":checked") ? "PrintName" : "DataValue");
    let colorNameSelectedData = GetSelectedItemValuesfromDropDown("color_name-filter", $(catalogueAvailableStatus).is(":checked") ? "Colour" : "DataID", $(catalogueAvailableStatus).is(":checked") ? "ColorName" : "DataValue");
    let qyalityNameSelectedData = GetSelectedItemValuesfromDropDown("quality_name-filter", $(catalogueAvailableStatus).is(":checked") ? "Quality" : "Id", $(catalogueAvailableStatus).is(":checked") ? "QUALITYName" : "DataValue");
    let processSelectedData = GetSelectedItemfromDropDown("process-filter", $(catalogueAvailableStatus).is(":checked") ? "Process" : "Process_Type", $(catalogueAvailableStatus).is(":checked") ? "Process" : "Process_Type");
     
    let dropDownFilteredDataArr = fetchedData
    
    if (selectedPageCategory == "Style"  ) {

        dropDownFilteredDataArr = fetchedStyleFabricData;

        if (type >= 3) { 
            if (unitSelectedData.length > 0) {

                
                let UnitData = fetchedData.filter(orgData => {
                    if (unitSelectedData.find(selData => selData == orgData.CompCode)) {
                        return orgData
                    }
                })

                const set = new Set();
                UnitData.map(orgData => { set.add(orgData.Key_Number) })
                const KeyList = Array.from(set);


                dropDownFilteredDataArr = dropDownFilteredDataArr.filter(orgData => {
                    if (KeyList.find(selData => selData == orgData.Key_Number)) {
                        return orgData
                    }
                })
            } 
        }
         
        if (type >= 4) {
            if (buyerSelectedData.length > 0) {
                dropDownFilteredDataArr = dropDownFilteredDataArr.filter(orgData => {
                    if (buyerSelectedData.find(selData => selData == orgData.BuyerID)) {
                        return orgData
                    }
                })
            }
        }

        if (type >= 5) {
            if (descSelectedData.length > 0) {
                dropDownFilteredDataArr = dropDownFilteredDataArr.filter(orgData => {
                    if (descSelectedData.find(selData => selData == orgData.DESCRIPTION)) {
                        return orgData
                    }
                })
            }
        }


        if (type >= 6) {
            dropDownFilteredDataArr = fetchedStyleFabricData;
            if (fabricNameSelectedData.length > 0) {
                dropDownFilteredDataArr = dropDownFilteredDataArr.filter(orgData => {
                    if (fabricNameSelectedData.find(selData => selData == orgData.FABRIC)) {
                        return orgData
                    }
                })
            }
        }
        if (type >= 7) {
            if (colorNameSelectedData.length > 0) {
                dropDownFilteredDataArr = dropDownFilteredDataArr.filter(orgData => {
                    if (colorNameSelectedData.find(selData => selData == orgData.Colour)) {
                        return orgData
                    }
                })
            }
        }

        if (type >= 8) {
            if (printNameSelectedData.length > 0) {
                dropDownFilteredDataArr = dropDownFilteredDataArr.filter(orgData => {
                    console.log(printNameSelectedData, orgData.PrintName)
                    if (printNameSelectedData.find(selData => selData == orgData.print)) {
                        return orgData
                    }
                })
            }
        }
        if (type >= 9) {
            if (qyalityNameSelectedData.length > 0) {
                dropDownFilteredDataArr = dropDownFilteredDataArr.filter(orgData => {
                    if (qyalityNameSelectedData.find(selData => selData == orgData.Quality)) {
                        return orgData
                    }
                })
            }
        }

        if (type >= 10) {
            if (processSelectedData.length > 0) {
                dropDownFilteredDataArr = dropDownFilteredDataArr.filter(orgData => {
                    if (processSelectedData.find(selData => selData == $(catalogueAvailableStatus).is(":checked") ? orgData.Process : orgData.Process_Type)) {
                        return orgData
                    }
                })
            }
        }

    }
    else {


        if (type >= 3) { 
            if (unitSelectedData.length > 0) {
                dropDownFilteredDataArr = dropDownFilteredDataArr.filter(orgData => {
                    if (unitSelectedData.find(selData => selData == orgData.CompCode)) {
                        return orgData
                    }
                })
            } 
        } 

        if (type >= 4) {
            if (buyerSelectedData.length > 0) {
                dropDownFilteredDataArr = dropDownFilteredDataArr.filter(orgData => {
                    if (buyerSelectedData.find(selData => selData == orgData.BuyerID)) {
                        return orgData
                    }
                })
            }
        }

        if (type >= 5) {
            if (descSelectedData.length > 0) {
                dropDownFilteredDataArr = dropDownFilteredDataArr.filter(orgData => {
                    if (descSelectedData.find(selData => selData == orgData.DESCRIPTION)) {
                        return orgData
                    }
                })
            }
        }


        if (type >= 6) {

            if (fabricNameSelectedData.length > 0) {
                dropDownFilteredDataArr = dropDownFilteredDataArr.filter(orgData => {
                    if (fabricNameSelectedData.find(selData => selData == orgData.FABRIC)) {
                        return orgData
                    }
                })
            }
        }
        if (type >= 7) {
            if (colorNameSelectedData.length > 0) {
                dropDownFilteredDataArr = dropDownFilteredDataArr.filter(orgData => {
                    if (colorNameSelectedData.find(selData => selData == orgData.Colour)) {
                        return orgData
                    }
                })
            }
        }

        if (type >= 8) {
            if (printNameSelectedData.length > 0) {
                dropDownFilteredDataArr = dropDownFilteredDataArr.filter(orgData => {
                    console.log(printNameSelectedData, orgData.PrintName)
                    if (printNameSelectedData.find(selData => selData == orgData.print)) {
                        return orgData
                    }
                })
            }
        }
        if (type >= 9) {
            if (qyalityNameSelectedData.length > 0) {
                dropDownFilteredDataArr = dropDownFilteredDataArr.filter(orgData => {
                    if (qyalityNameSelectedData.find(selData => selData == orgData.Quality)) {
                        return orgData
                    }
                })
            }
        }

        if (type >= 10) {
            if (processSelectedData.length > 0) {
                dropDownFilteredDataArr = dropDownFilteredDataArr.filter(orgData => {
                    if (processSelectedData.find(selData => selData == $(catalogueAvailableStatus).is(":checked") ? orgData.Process : orgData.Process_Type)) {
                        return orgData
                    }
                })
            }
        }
    }
    return dropDownFilteredDataArr
}
 
function GetSelectedItemfromDropDown(Dropdown, valueKey, textKey) {

    if ($(`#${Dropdown}`).igCombo() == null) return
    var items = $("#" + Dropdown).igCombo('selectedItems');
 
    var checkedText = "";
    if (items != null) {
        $.each(items, function (index) {
            if (items[index] ?.data[textKey] == null ) {
                return
            } 
            checkedText += items[index] ?.data[textKey].trim() + ",";
        });
        $("#" + Dropdown).attr('title', checkedText);
    }

    return checkedText.length > 0 ? checkedText.split(",").filter(el => el != "") : [];
}

function GetSelectedItemValuesfromDropDown(Dropdown, valueKey, textKey) {
    if ($(`#${Dropdown}`).igCombo() == null) return
    var items = $("#" + Dropdown).igCombo('selectedItems');
    var checkedItems = "";
    if (items != null) {

        $.each(items, function (index) {
            if (items[index] ?.data[valueKey] == null ) {
                return
            }
            checkedItems += items[index] ?.data[valueKey] + ",";
        });
        $("#" + Dropdown).attr('title', checkedItems);
    }
    return checkedItems.length > 0 ? checkedItems.split(",") : [];
}

function ExecuteAppliedFilter() {
    loaderHTML()

    var ShipFromDate = $('#shipped-date-From-filter').val();
    var ShipToDate = $('#shipped-date-To-filter').val();
    var RecFromDate = $('#Rec-date-From-filter').val();
    var RecToDate = $('#Rec-date-To-filter').val();
    var keyNumber = selectedKeyNumber;

    const dataValue = Array.from(document.querySelectorAll('.nav-w-chk:checked'))
        .map(item => item.getAttribute('data-value'))
        .filter(val => val !== null && val !== '');
    
    var GroupStyle = "N"
    var List = 1;
    var checkedRadioType = $('input[name="inlineRadioOptions"]:checked').val();
    if (checkedRadioType == "Grid") {
        GroupStyle = 'Y'
        List = 0;
    }
    debugger
    GetFabricReport(dataValue, $(fabricDateCheckedOrNot).is(':checked') ? catalogueFromDate : "", $(fabricDateCheckedOrNot).is(':checked') ? catalogueToDate : ""
        , keyNumber, null, null, null, null, null, GroupStyle, List, ShipFromDate, ShipToDate, RecFromDate, RecToDate)
        .then(data => {
            
            fetchedData = [...data]
        }).then(() => {
            
            dataFilteration(dataValue)
            if ($(`#catalogue-available-status`).is(":checked")) {
                dropDrownBindWithLocalData()
            }
        })
    document.getElementById("mdlAppliedFilterd").classList.remove("active");
}

function ClearFilter() {
    $('#Rec-date-From-filter').val('');
    $('#Rec-date-To-filter').val('');
    $('#shipped-date-From-filter').val('');
    $('#shipped-date-To-filter').val('');
    ExecuteAppliedFilter();
}


$("#chkGroup").on("change", function () {
    handlePageCategory(FabricdataValue);
});


window.ExecuteAppliedFilter = ExecuteAppliedFilter
window.ClearFilter = ClearFilter
initialPageLoading()
handleStyleStatus()
hundleFabricStatus()