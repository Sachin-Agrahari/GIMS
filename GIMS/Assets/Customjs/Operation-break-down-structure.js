// ==================================================
// OPERATION BREAKDOWN MAIN JAVASCRIPT

// Global Variables
var dataTable;
var selectedBuyer = "";
var selectedStyle = "";
var selectedGarment = "";
var selectedOBStage = "";
var isModifyMode = false;
var isAddModeActive = false;
var rowDataChanges = new Map();
var originalRowData = new Map();
var select2Initialized = false;
var activeRowId = null;
window.isModifyMode = false;
window.operationBreakdownInitialized = false;
window.appInitialized = false;
var URL = "IE";

function getQueryStringValue(key) {
    const params = new URLSearchParams(window.location.search);
    return params.get(key);
}

// Variables
var Buyer = "";
var Style = "";
var Key_Number = "";
var Compcode = "";


// ==================================================
// ULTIMATE DEBUGGING
window.openProcessFlowModal = function () {
    console.log('🎯 Opening Process Flow Modal...');

    // Check if buyer and style are selected
    if (!selectedBuyer || !selectedStyle) {
        showNotification('⚠️ Please select Buyer and Style No before opening Process Flow', 'warning');
        return;
    }

    // Set buyer, style, and garment values in modal
    const buyerText = $('#DDLBuyer option:selected').text() || selectedBuyer;
    const styleText = $('#DDLStyle option:selected').text() || selectedStyle;
    const garmentText = $('#DDLGarment option:selected').text() || selectedGarment;

    $('#pfBuyerValue').text(buyerText);
    $('#pfStyleValue').text(styleText);
    $('#pfGarmentValue').text(garmentText || 'Not Selected');

    // Clear existing rows
    $('#processFlowTableBody').empty();

    // Add initial row
    addProcessFlowRow();

    // Initialize draggable functionality
    makeProcessFlowDraggable();

    // Show modal with animation
    $('#processFlowModal').fadeIn(300);
    $('.process-flow-card').addClass('modal-show');

    // Prevent body scroll when modal is open
    $('body').css('overflow', 'hidden');

    console.log('✅ Process Flow Modal Opened');
};


$(document).ready(function () {

    $('#DDLBuyer').select2();
    $('#DDLStyle').select2();
    $('#DDLGarment').select2();
    $('#DDLOBStage').select2();

    Buyer = getQueryStringValue("Buyer") || "0";
    Style = getQueryStringValue("Style") || "0";
    Key_Number = getQueryStringValue("Key_Number");
    Compcode = getQueryStringValue("Compcode");

    $("#HBuyer").val(Buyer);
    $("#HStyle").val(Style);
    $("#HKey_Number").val(Key_Number);
    
    GetPageLoadData(Buyer, Style, Key_Number, Compcode);



    // Direct button handlers with prevention
    attachUltimateButtonHandlers();

    // THEN: Initialize the main application
    initializeMainApplication();
});


//Sachin Changes Start



var DllPartsData = null;
var DllMachineTypeData = null;
var DllAttachmentData = null;

function GetPageLoadData(Buyer, Style, Key_Number, Compcode) {

    $.ajax({
        type: "GET",
        url: "/IE/GetPageLoadData",
        contentType: "application/json; charset=utf-8",
        data: { Buyer: Buyer, Style: Style, Key_Number: Key_Number, Compcode: Compcode },
        dataType: "json",
        success: function (response) {

            var Data = JSON.parse(response);


            $("#HCompcode").val(Data.Compcode);
            $("#HUName").val(Data.UName);
            $("#HGarment").val(Data.Garment);
            $("#HOBStage").val(Data.OB_Stage);
            $("#txtFactory").val(Data.Compcode)
            $("#txtPreparedBy").val(Data.UName)

            var Check = CheckSession();
            var number = Check.replace(/[^0-9]/g, '')
            if (number == 0)
                return;

            GetData();
            BindBuyer(1, 0);
            //ButtonReadyEvent();
            //KeyupReadyEvent();
            //DDLChangeEvent();

            $("#HBuyer").val(Buyer);
            $("#HStyle").val(Style);
            $("#HKey_Number").val(Key_Number);

            //$("#HCompcode").val(Compcode);
            //$("#HUName").val(UName);
            //$("#HBuyer").val(Buyer);
            //$("#HStyle").val(Style);
            //$("#HKey_Number").val(Key_Number);
            //$("#HOBStage").val(OB_Stage);
            //$("#HGarment").val(Garment);

            if (Buyer != "0" && Style != "0") {
                //  setTimeout(function () {

                if (OB_Stage == "") {
                    $('#btnADD').trigger('click');
                    $('#DDLBuyer').trigger('change');
                    $('#DDLStyle').trigger('change');
                    setTimeout(function () {
                        $('#DDLGarment').trigger('change');
                        $('#DDLOBStage').prop('selectedIndex', 1);
                    }, 0);
                }
                else {
                    editMode();
                    $("#HType").val("0");
                    //  $('#btnEDIT').trigger('click');
                    $('#DDLBuyer').trigger('change');
                    $('#DDLStyle').trigger('change');
                    // $('#DDLGarment').trigger('change');

                    // setTimeout(function () {
                    $("#DDLOBStage").val(OB_Stage).find('option:selected');
                    $('#DDLOBStage').trigger('change');
                    //   }, 200);
                }

                $("#DDLBuyer").find('option:selected').val(Buyer);
                $("#DDLStyle").find('option:selected').val(Style);
                // }, 100);
            }
            else {

                //BindOparationBreak();
                //GridPrintColor(0);
            }
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}


function editMode() {
    $("#btnEDIT").hide();
    $("#HType").val(0);
    FieldDisableandEnable();
    BindBuyer(0, 0);
    HtmlEmpty()
    $("#btnUpdate").show();
    $("#btnSave").hide();
    $("#txtPreparedBy").val('')
    $("#txtFactory").val('');
    $("#btnAddnewRow").hide();
    $("#btnPrint").show();
    $("#btnDel").show();
    var Compcode = $("#HCompcode").val()
    $("#txtFactory").val(Compcode)
    var UName = $("#HUName").val()
    //$("#txtPreparedBy").val(UName)
    BindOparationBreak();
    $("#HTASrno").val('')
    ProcessFlow();
    $('#DDLBuyer').find('option').remove();
    $('#DDLStyle').find('option').remove();
    $('#DDLGarment').find('option').remove();
}

function CheckSession() {

    return $.ajax(
        {
            type: "GET",
            url: URL + "/Session_Expired",
            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            async: false,
            success: function (response) {
                if (response.d == 0) {
                    alert("Session Expired.Please Re-Login ...");
                }
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        }).responseText;
}


function GetData() {

    var CompCode = $("#HCompcode").val()
    $.ajax(
        {
            type: "GET",
            url: "/IE/BindSECTION",
            contentType: "application/json; charset=utf-8",
            data: { CompCode: CompCode },
            dataType: "json",
            success: function (response) {
                var Data = JSON.parse(response);
                DllPartsData = Data;
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        })

    $.ajax({
        type: "GET",
        url: "/IE/BindMacType",
        contentType: "application/json; charset=utf-8",
        data: { CompCode: CompCode },
        dataType: "json",
        success: function (response) {
            var Data = JSON.parse(response);
            DllMachineTypeData = Data;
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    })

    $.ajax(
        {
            type: "GET",
            url: "/IE/BindAttach",
            contentType: "application/json; charset=utf-8",
            data: { CompCode: CompCode },
            dataType: "json",
            success: function (response) {
                var Data = JSON.parse(response);
                DllAttachmentData = Data;

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        })

}

function BindBuyer(Type, CopyType) {

    var HCompcode = $("#HCompcode").val();
    var Buyer = $("#HBuyer").val();

    $.ajax(
        {
            type: "GET",
            url: "/IE/BindBuyer",
            contentType: "application/json; charset=utf-8",
            data: { Type: JSON.stringify(Type), CompCode: HCompcode },
            dataType: "json",
            success: function (response) {
                var Data = JSON.parse(response);
                populateSelect('DDLBuyer', Data, 'Select Buyer', "buyer", "Id");

                //if (CopyType == 1) {
                //    var sou = response.d;
                //    $('#DivBuyer').jqxComboBox({ selectedIndex: -1, source: sou, dropDownHeight: 300, dropDownWidth: 250, displayMember: "VALUES", valueMember: "IDVAL", width: 235, height: 25, placeHolder: 'Buyer ...', searchMode: 'containsignorecase', autoComplete: true });
                //}
                //else {

                //    $('#DDLBuyer').find('option').remove();
                //    $('#DDLBuyer').append($("<option></option>").attr("value", 0).text('-Select-'));

                //    $.each(response.d, function () {
                //        if (Buyer == this.IDVAL)
                //            $('#DDLBuyer').append($("<option selected='selected'></option>").attr("value", this.IDVAL).text(this.VALUES));
                //        else
                //            $('#DDLBuyer').append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));
                //    });
                //}

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function BindStyle() {
    var BuyreID = 0;
    BuyreID = $("#HBuyer").val();

    if (BuyreID == 0)
        BuyreID = $("#DDLBuyer").find('option:selected').val();

    var Type = $("#HType").val();
    var HCompcode = $("#HCompcode").val();
    var Style = $("#HStyle").val();



    $.ajax(
        {
            type: "GET",
            url: "/IE/BindStyle",
            contentType: "application/json; charset=utf-8",
            data: { Type: Type, BuyerID: BuyreID, CompCode: HCompcode },
            dataType: "json",
            success: function (response) {
                var Data = JSON.parse(response);
                populateSelect('DDLStyle', Data, 'Select Style', "Styleno", "id");

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}

function BindDESCRIPTION() {
    var BuyreID = 0, DDLStyle = 0;
    BuyreID = $("#HBuyer").val();
    DDLStyle = $("#HStyle").val();

    if (BuyreID == 0)
        BuyreID = $("#DDLBuyer").find('option:selected').val();
    if (DDLStyle == 0)
        DDLStyle = $("#DDLStyle").find('option:selected').val();

    var Type = $("#HType").val();
    var HCompcode = $("#HCompcode").val();
    var Buyer = $("#HBuyer").val();

    $.ajax(
        {
            type: "GET",
            url: "/IE/BindOperationBreakDESCRIPTION",
            contentType: "application/json; charset=utf-8",
            data: { Type: Type, BuyerID: BuyreID, StyleID: DDLStyle, CompCode: HCompcode },
            dataType: "json",
            success: function (response) {

                var Data = JSON.parse(response);

                $('#DDLGarment').find('option').remove();
                $('#DDLGarment').append($("<option></option>").attr("value", 0).text('-Select-'));

                var Count = 0;
                $.each(Data, function (i, v) {

                    if (Buyer != 0 && Count == 0) {
                        $('#DDLGarment').append($("<option selected='selected'></option>").attr("value", v.DESCRIPTION).text(v.DESCRIPTION));
                    }
                    else
                        $('#DDLGarment').append($("<option></option>").attr("value", v.DESCRIPTION).text(v.DESCRIPTION));

                    Count++;
                });

                $("#HBuyer").val('0');
                $("#HStyle").val('0');
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}

function BindOBStage(CopyType) {
    var BuyreID = 0, DDLStyle = 0, DESC = "", Type = 1;
    //BuyreID = $("#HBuyer").val();
    DDLStyle = $("#HStyle").val();
    if (DDLStyle == 0) {
        BuyreID = $("#DDLBuyer").find('option:selected').val();
        DDLStyle = $("#DDLStyle").find('option:selected').val();
        DESC = $("#DDLGarment").find('option:selected').val();
    }
    else {
        BuyreID = $("#HBuyer").val();
        DDLStyle = $("#HStyle").val();
        DESC = $("#HGarment").val();
    }
    Type = $("#HType").val();
    var HCompcode = $("#HCompcode").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindOBStage",
            contentType: "application/json; charset=utf-8",
            data: {
                Type: JSON.stringify(Type), BuyerID: JSON.stringify(BuyreID), StyleID: JSON.stringify(DDLStyle), CompCode: JSON.stringify(HCompcode)
                , DESC: JSON.stringify(DESC)
            },
            dataType: "json",
            success: function (response) {
                $('#DDLOBStage').find('option').remove();

                $('#DDLOBStage').append($("<option></option>").attr("value", 0).text('-Select-'));
                // var Count = 0;
                $.each(response.d, function () {
                    //if (BuyreID != 0 && Count == 0)
                    //    $('#DDLOBStage').append($("<option selected='selected'></option>").attr("value", this.IDVAL).text(this.VALUES));
                    //else

                    $('#DDLOBStage').append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));

                    //Count++;
                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}

function restrictInput(myfield, e, restrictionType, checkdot) {
    
    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);

    // if user pressed esc... remove focus from field...
    if (code == 27) { this.blur(); return false; }

    // if (character == ".") { this.blur(); return false; }

    // ignore if the user presses other keys
    // strange because code: 39 is the down key AND ' key...
    // and DEL also equals .
    if (!e.ctrlKey && code != 9 && code != 8 && code != 36 && code != 37 && code != 38 && (code != 39 || (code == 39 && character == "'")) && code != 40) {
        if (character.match(restrictionType)) {
            if (checkdot == "checkdot") {
                return !isNaN(myfield.value.toString() + character);
            } else {
                return true;
            }
        } else {
            return false;
        }
    }

}


//Sachin Changes END

// ULTIMATE BUTTON HANDLERS - WITH CONFLICT PREVENTION
function attachUltimateButtonHandlers() {
    $('#btnADD').off('click');
    $('#BtnModify').off('click');
    $('#excelBtn').off('click');
    $('#printBtn').off('click');
    $('#BtnRefresh').off('click');
    $('#BtnPublish').off('click');

    // Add fresh handlers
    $('#btnADD').on('click', function (e) {
        
        e.preventDefault();
        e.stopPropagation();
        if (!isAddModeActive) {
            activateAddMode();
        } else {
            deactivateAddMode();
        }
        $('#HCopyFlag').val(0);
        BindBuyer(1, 0);
        $("#HType").val(1);
        var Compcode = $("#HCompcode").val()
        $("#txtFactory").val(Compcode)
        var UName = $("#HUName").val()
        $("#txtPreparedBy").val(UName)
        //return false;
    });

    $('#BtnModify').on('click', function (e) {
        e.preventDefault();
        e.stopPropagation();
        toggleModifyMode();
        return false;
    });

    $('#excelBtn').on('click', function (e) {
        e.preventDefault();
        e.stopPropagation();
        exportToExcel();
        return false;
    });

    $('#printBtn').on('click', function (e) {
        e.preventDefault();
        e.stopPropagation();
        printTable();
        return false;
    });

    $('#BtnRefresh').on('click', function (e) {
        e.preventDefault();
        e.stopPropagation();
        refreshPage();
        return false;
    });

    $('#BtnPublish').on('click', function (e) {
        e.preventDefault();
        e.stopPropagation();
        publishData();
        return false;
    });

    //Manually trigger click to verify
    setTimeout(function () {
    }, 1000);
}

// Main application initialization
function initializeMainApplication() {
    if (window.appInitialized) {
        return;
    }


    // Wait for data to be loaded
    if (window.operationBreakdownData) {
        proceedWithInitialization();
    } else {
        const checkData = setInterval(function () {
            if (window.operationBreakdownData) {
                clearInterval(checkData);
                proceedWithInitialization();
            }
        }, 100);
    }
}

function proceedWithInitialization() {
    //initializeFilters();
    setInitialFilterState();
    validateDataStructure();
    //initializeDataTable();

    // Initialize Select2 after a short delay
    setTimeout(function () {
        initializeSelect2Filters();
    }, 300);

    attachEventListeners();
    attachNumberFormatting();
    preventNegativeInputs();
    attachSMVValidation();


    window.appInitialized = true;
    window.operationBreakdownInitialized = true;
}

function initializeSelect2Filters() {
    if (select2Initialized) return;

    try {
        $('#DDLBuyer').select2({
            placeholder: "Select Buyer",
            allowClear: true,
            width: '100%',
            minimumInputLength: 0,
            dropdownParent: $('#DDLBuyer').parent()
        });

        $('#DDLGarment').select2({
            placeholder: "Select Garment",
            allowClear: true,
            width: '100%',
            minimumInputLength: 0,
            dropdownParent: $('#DDLGarment').parent()
        });

        $('#DDLOBStage').select2({
            placeholder: "Select OB Stage",
            allowClear: true,
            width: '100%',
            minimumInputLength: 0,
            dropdownParent: $('#DDLOBStage').parent()
        });

        $('#DDLStyle').select2({
            placeholder: "Select Style",
            allowClear: true,
            width: '100%',
            minimumInputLength: 0,
            dropdownParent: $('#DDLStyle').parent()
        });

        select2Initialized = true;
    } catch (error) {
    }
}

// Initialize select2 for a specific row
function initializeSelect2ForRow(rowElement) {
    try {
        const $row = $(rowElement);
        const rowId = $row.attr('data-rowid');

        if (rowId && !originalRowData.has(rowId)) {
            const rowData = dataTable.rows().data().toArray().find(function (r) { return r.id == rowId; });
            if (rowData) {
                originalRowData.set(rowId, { ...rowData });
            }
        }

        $row.find('select').not('.select2-operation, .select2-notes').each(function () {
            const $el = $(this);
            if ($el.hasClass('select2-hidden-accessible')) return;

            $el.select2({
                width: '100%',
                minimumResultsForSearch: 3,
                dropdownParent: $el.closest('td')
            });
        });
    } catch (err) {
    }
}

// SEARCH FUNCTIONALITY
function initializeSearchFunctionality() {

    // Operation search functionality
    $(document).on('focus', '.operation-search-input', function () {
        const $input = $(this);
        if ($input.val() === $input.attr('placeholder')) {
            $input.val('');
            $input.removeClass('placeholder-text');
        }
    });

    $(document).on('blur', '.operation-search-input', function () {
        const $input = $(this);
        if ($input.val() === '') {
            $input.val($input.attr('placeholder'));
            $input.addClass('placeholder-text');
        }
    });

    // Notes search functionality
    $(document).on('focus', '.notes-search-input', function () {
        const $input = $(this);
        if ($input.val() === $input.attr('placeholder')) {
            $input.val('');
            $input.removeClass('placeholder-text');
        }
    });

    $(document).on('blur', '.notes-search-input', function () {
        const $input = $(this);
        if ($input.val() === '') {
            $input.val($input.attr('placeholder'));
            $input.addClass('placeholder-text');
        }
    });


    $(document).on('click', '.search-suggestion', function () {
        const value = $(this).data('value');
        const text = $(this).text();
        const $input = $(this).closest('.search-container').find('.search-input');
        const field = $input.hasClass('operation-search-input') ? 'operation' : 'notes';
        const rowId = $input.data('id');

        $input.val(text);
        $input.removeClass('placeholder-text');
        updateRowData(rowId, field, value);
        hideSearchSuggestions($input);
    });

}

function showSearchSuggestions($input, suggestions, rowID) {

   
    $input.siblings('.search-suggestions').remove();

    if (!suggestions || suggestions.length === 0) return;

    const suggestionsHtml = suggestions.map(item =>
        `<div class="search-suggestion" data-value="${item.DataValue}">
            ${item.DataValue}
        </div>`
    ).join('');

    const suggestionsElement =
        $(`<div id="operationResltDDL-${rowID}" class="search-suggestions">
              ${suggestionsHtml}
           </div>`);
    $input.after(suggestionsElement);
    suggestionsElement.show();
    suggestionsElement.find(".search-suggestion").on("click", function () {
        let selectedValue = $(this).data("value");
        $input.val(selectedValue);
        suggestionsElement.hide();
    });
}


function hideSearchSuggestions($input) {
    $input.siblings('.search-suggestions').hide();
}


$(document).on("click", function (e) {
    
    if (!$(e.target).closest('.operation-search-input, .search-suggestions').length) {
        $(".search-suggestions").hide();
    }
});


function activateAddMode() {
    isAddModeActive = true;

    const addBtn = $('#btnADD');
    addBtn.addClass('active');
    addBtn.html('<i class="bi bi-dash-circle"></i> Cancel Add');

    enableAllFilters();
    resetFiltersForNewEntry();

    $('#Tbody_Tbl_operationsTable').empty();

    setTimeout(function () {
        $('#DDLBuyer').focus();
    }, 100);
}

function deactivateAddMode() {
    isAddModeActive = false;

    const addBtn = $('#btnADD');
    addBtn.removeClass('active');
    addBtn.html('<i class="bi bi-plus-circle"></i> Add');

    disableAllFilters();
    resetFiltersForNewEntry();

    $('#Tbody_Tbl_operationsTable').empty();

    showNotification('Add Mode deactivated.', 'info');
}

function toggleModifyMode() {
    isModifyMode = !isModifyMode;
    window.isModifyMode = isModifyMode;

    const modifyBtn = $('#BtnModify');

    if (isModifyMode) {
        modifyBtn.html('<i class="bi bi-x-circle"></i> Cancel Modify');
        modifyBtn.addClass('active');
        showNotification('Modify mode activated. You can now Add, Update or Delete rows.', 'warning');

        // Store original data when entering modify mode
        if (dataTable) {
            const allData = dataTable.rows().data().toArray();
            $.each(allData, function (index, row) {
                if (!originalRowData.has(row.id)) {
                    originalRowData.set(row.id, { ...row });
                }
            });
        }
    } else {
        modifyBtn.html('<i class="bi bi-pencil-square"></i> Modify');
        modifyBtn.removeClass('active');
        showNotification('Modify mode deactivated.', 'info');

        // Apply all changes when leaving modify mode
        applyAllChanges();
    }

    updateTableButtons();
}

function applyAllChanges() {
    if (rowDataChanges.size === 0) return;

    const allData = dataTable.rows().data().toArray();
    let hasChanges = false;

    rowDataChanges.forEach(function (changes, rowId) {
        const rowIndex = allData.findIndex(function (r) { return r.id == rowId; });
        if (rowIndex !== -1) {
            allData[rowIndex] = { ...allData[rowIndex], ...changes };
            hasChanges = true;
        }
    });

    if (hasChanges) {
        dataTable.rows().invalidate().draw(false);
    }

    rowDataChanges.clear();
}

function updateTableButtons() {
    if (dataTable) {
        dataTable.rows().invalidate().draw(false);
    }
}

function exportToExcel() {
    if (!dataTable || dataTable.rows().count() === 0) {
        showNotification('⚠️ No data to export!', 'warning');
        return;
    }

    try {
        // Simple CSV export as fallback
        const allData = dataTable.rows().data().toArray();
        let csvContent = "S.No.,Parts,Operation,Type,MC/SMV,Manual SMV,Pot.\\n";

        allData.forEach(function (row) {
            csvContent += `"${row.sno || ''}","${row.parts || ''}","${row.operation || ''}","${row.type || ''}","${row.mcSmv || '0'}","${row.manualSmv || '0'}","${row.pot || '0'}"\\n`;
        });

        const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });
        const link = document.createElement("a");
        const url = URL.createObjectURL(blob);
        link.setAttribute("href", url);
        link.setAttribute("download", "operation_breakdown.csv");
        link.style.visibility = 'hidden';
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);

        showNotification('📊 Excel exported successfully!', 'success');
    } catch (error) {
        showNotification('❌ Excel export failed!', 'error');
    }
}

function printTable() {
    if (!dataTable || dataTable.rows().count() === 0) {
        showNotification('⚠️ No data to print!', 'warning');
        return;
    }

    try {
        // Simple print implementation
        const printWindow = window.open('', '_blank');
        const allData = dataTable.rows().data().toArray();

        let printContent = `
            <html>
            <head>
                <title>Operation Breakdown</title>
                <style>
                    body { font-family: Arial, sans-serif; }
                    table { width: 100%; border-collapse: collapse; }
                    th, td { border: 1px solid #ddd; padding: 8px; text-align: left; }
                    th { background-color: #f2f2f2; }
                </style>
            </head>
            <body>
                <h2>Operation Breakdown</h2>
                <table>
                    <thead>
                        <tr>
                            <th>S.No.</th>
                            <th>Parts</th>
                            <th>Operation</th>
                            <th>Type</th>
                            <th>MC/SMV</th>
                            <th>Manual SMV</th>
                            <th>Pot.</th>
                        </tr>
                    </thead>
                    <tbody>
        `;

        allData.forEach(function (row) {
            printContent += `
                <tr>
                    <td>${row.sno || ''}</td>
                    <td>${row.parts || ''}</td>
                    <td>${row.operation || ''}</td>
                    <td>${row.type || ''}</td>
                    <td>${row.mcSmv || '0'}</td>
                    <td>${row.manualSmv || '0'}</td>
                    <td>${row.pot || '0'}</td>
                </tr>
            `;
        });

        printContent += `
                    </tbody>
                </table>
            </body>
            </html>
        `;

        printWindow.document.write(printContent);
        printWindow.document.close();
        printWindow.print();

        showNotification('🖨️ Print preview opened!', 'success');

    } catch (error) {
        showNotification('❌ Print failed!', 'error');
    }
}

function refreshPage() {
    Swal.fire({
        title: "Are you sure?",
        text: "Refreshing will remove all unsaved changes and deactivate Add Mode.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3498DB",
        cancelButtonColor: "#d33",
        confirmButtonText: "Yes, refresh it!"
    }).then(function (result) {
        if (result.isConfirmed) {
            if (isAddModeActive) {
                deactivateAddMode();
            }
            location.reload();
        }
    });
}

function publishData() {
    if (!selectedBuyer || !selectedStyle || !selectedGarment || !selectedOBStage) {
        showNotification('⚠️ Please select all filters before publishing', 'warning');
        return;
    }

    Swal.fire({
        title: "Publish Operation Breakdown?",
        text: "Once published, the OB will be locked.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: '#3498DB',
        cancelButtonColor: "#d33",
        confirmButtonText: "Yes, publish it!"
    }).then(function (result) {
        if (result.isConfirmed) {
            Swal.fire({
                title: "Published!",
                text: "Operation breakdown published successfully.",
                icon: "success"
            });
            console.log("Data published");
        }
    });
}

// ==================================================
// FILTER MANAGEMENT
// ==================================================

//function initializeFilters() {


//    //const data = window.operationBreakdownData;
//    //if (!data) {
//    //    console.error('❌ operationBreakdownData not available');
//    //    return;
//    //}



//    //populateSelect('DDLBuyer', data.buyers, 'Select Buyer');
//    //populateSelect('DDLGarment', data.garments, 'Select Garment');
//    //populateSelect('DDLOBStage', data.obStages, 'Select OB Stage');

//}



function populateSelect(elementId, options, placeholder, DataText, DataValue) {

    const select = $('#' + elementId);
    if (!select.length) {
        return;
    }

    select.empty().append('<option value="">' + placeholder + '</option>');
    if (options && Array.isArray(options)) {
        $.each(options, function (index, opt) {
            select.append($('<option>', {
                value: opt[DataValue],
                text: opt[DataText]
            }));
        });
    }
}

function setInitialFilterState() {
    const filtersToDisable = [
        'DDLBuyer', 'styleNoFilter', 'DDLGarment', 'obStageFilter',
        'txtsmv', 'txtDailyTarget', 'txtPerMinCost', 'txtEff',
        'targetHrInput', 'targetEffInput', 'txtNoOfMC', 'txtTargetCost',
        'txtNOHelper', 'txtTargetCostToMer', 'txtNOofhrs', 'txtPlannedMinutes',
        'txtEntryDate'
    ];

    $.each(filtersToDisable, function (index, filterId) {
        const element = $('#' + filterId);
        if (element.length) {
            element.prop('disabled', true);
        }
    });

    $('#txtFactory').prop('disabled', false);
    $('#txtPreparedBy').prop('disabled', false);
    $('#chkobcompleted').prop('disabled', false);

}

function enableAllFilters() {
    const filters = [
        'DDLBuyer', 'styleNoFilter', 'DDLGarment', 'obStageFilter',
        'txtsmv', 'txtDailyTarget', 'txtPerMinCost', 'txtEff',
        'targetHrInput', 'targetEffInput', 'txtNoOfMC', 'txtTargetCost',
        'txtNOHelper', 'txtTargetCostToMer', 'txtNOofhrs', 'txtPlannedMinutes',
        'txtEntryDate'
    ];

    $.each(filters, function (index, filterId) {
        const element = $('#' + filterId);
        if (element.length) {
            element.prop('disabled', false);
        }
    });

}

function disableAllFilters() {
    const filters = [
        'DDLBuyer', 'styleNoFilter', 'DDLGarment', 'obStageFilter',
        'txtsmv', 'txtDailyTarget', 'txtPerMinCost', 'txtEff',
        'targetHrInput', 'targetEffInput', 'txtNoOfMC', 'txtTargetCost',
        'txtNOHelper', 'txtTargetCostToMer', 'txtNOofhrs', 'txtPlannedMinutes',
        'txtEntryDate'
    ];

    $.each(filters, function (index, filterId) {
        const element = $('#' + filterId);
        if (element.length) {
            element.prop('disabled', true);
        }
    });

}

function resetFiltersForNewEntry() {
    $('#DDLBuyer').val('').trigger('change');
    $('#DDLStyle').val('').trigger('change');
    $('#DDLGarment').val('').trigger('change');
    $('#DDLOBStage').val('').trigger('change');

    const styleSelect = $('#DDLStyle');
    styleSelect.empty().append('<option value="">Select Style</option>');
    styleSelect.prop('disabled', !isAddModeActive);

    selectedBuyer = "";
    selectedStyle = "";
    selectedGarment = "";
    selectedOBStage = "";

    $('#txtsmv').val('0');
    $('#txtDailyTarget').val('0');
    $('#txtPerMinCost').val('1.2');
    $('#txtEff').val('100');
    $('#targetHrInput').val('0');
    $('#targetEffInput').val('0');
    $('#txtNoOfMC').val('0');
    $('#txtTargetCost').val('0');
    $('#txtNOHelper').val('0');
    $('#txtTargetCostToMer').val('0');
    $('#txtNOofhrs').val('0');
    $('#txtPlannedMinutes').val('0');
    $('#txtEntryDate').val(new Date().toISOString().split('T')[0]);
    $('#chkobcompleted').prop('checked', false);

}

// ==================================================
// EVENT HANDLERS


function attachEventListeners() {
    $('#DDLBuyer').on('change', onBuyerChange);
    $('#DDLStyle').on('change', onStyleChange);
    $('#DDLGarment').on('change', onGarmentChange);
    $('#DDLOBStage').on('change', onOBStageChange);

    $('#btnProcessflow').on('click', function (e) {
        e.preventDefault();
        e.stopPropagation();
        console.log('🎯 Process Flow button clicked via direct handler');

        // Toggle active state
        $(this).toggleClass('active');

        // Open Process Flow modal
        openProcessFlowModal();
        return false;
    });

    //Add New Row button with active state
    $('#btnAddnewRow').on('click', function (e) {
        e.preventDefault();
        e.stopPropagation();
        // Add active class temporarily (remove after 2 seconds)
        $(this).addClass('active');
        setTimeout(() => {
            $(this).removeClass('active');
        }, 2000);

        let rowId = $('#Tbody_Tbl_operationsTable tr').length + 1;
        debugger
        // Call the function
        //onAddNewRow();
        AddRowToTbody(rowId);
        BindDDlAdd(rowId);
        DailyTargetCal();
        Effiance();
        return false;
    });

    // ✅ View Sketch button with active state
    $('#btnSketchview').on('click', function (e) {
        e.preventDefault();
        e.stopPropagation();

        // Add active class temporarily (remove after 2 seconds)
        $(this).addClass('active');
        setTimeout(() => {
            $(this).removeClass('active');
        }, 2000);

        // Call the function
        onViewSketch();
        return false;
    });

}

function onBuyerChange() {

    $("#DDLBuyer").change(function () {
        BindStyle()
        $("#DDLBuyer").css('border', '1px solid Grey')
    })

    //
    //selectedBuyer = $('#DDLBuyer').val();

    //const styleSelect = $('#DDLStyle');

    //styleSelect.empty();
    //styleSelect.append('<option value="">Select Style</option>');

    //if (selectedBuyer && data.styleNumbers[selectedBuyer]) {
    //    $.each(data.styleNumbers[selectedBuyer], function (index, style) {
    //        styleSelect.append($('<option>', {
    //            value: style.value,
    //            text: style.text
    //        }));
    //    });
    //    styleSelect.prop('disabled', false);
    //    styleSelect.trigger('change');
    //} else {
    //    styleSelect.prop('disabled', true);
    //    styleSelect.trigger('change');
    //}

    //selectedStyle = "";
    //checkFiltersAndLoadTable();
}

function onStyleChange() {
    //selectedStyle = $('#DDLStyle').val();
    //checkFiltersAndLoadTable();

    $("#DDLStyle").css('border', '1px solid Grey')
    BindDESCRIPTION();
    Garment = 0;

}
function onGarmentChange() {

    $("#DDLGarment").change(function () {

        
        $("#DDLGarment").css('border', '1px solid Grey');
        Garment++;
        GridPrintColor(0);

        var Type = $("#HType").val();


        if (Type == "0") {
            BindOBStage(0);
        } else {


            if (Garment == 1) {

                InCurrRow = 12;
               
                $("#Tbody_Tbl_operationsTable").html("");


                for (var J = 1; J <= InCurrRow; J++) {


                    //var mydata = AddNewRowAddMode(J);
                    AddRowToTbody(J);

                    // Aapke old functions
                    BindDDlAdd(J);
                    DailyTargetCal();
                    Effiance();
                }
            }
        }
    });


    $("#DDLOBStage").change(function () {
        $("#DDLOBStage").css('border', '1px solid Grey');

        var Type = $("#HType").val();

        if (Type == "0") {
            TALinePlanMasterEdit();
        }
    });

}






function Effiance() {

    var DailyTarget = $("#txtDailyTarget").val() == "" ? "0" : $("#txtDailyTarget").val();
    var PlannedMinutes = $("#txtPlannedMinutes").val() == "" ? "0" : $("#txtPlannedMinutes").val();
    var Eff = $("#txtEff").val() == "" ? "0" : $("#txtEff").val();


    $("#Tbody_Tbl_operationsTable tr").each(function () {

        var row = $(this);
        var CurrRow = row.data("rowid");   // <tr data-rowid="1">

        var GSMV = $("#TextBoxSMV-" + CurrRow).val() || 0;

        var Req_Machine = 0;


        Req_Machine = ((parseFloat(DailyTarget) /
            (parseFloat(PlannedMinutes) / parseFloat(GSMV))) /
            parseFloat(Eff)) * 100;

        if (isNaN(Req_Machine) || Eff == "" || Eff == "0") {
            Req_Machine = 0;
        }


        $("#TextReqMachine-" + CurrRow).val(Req_Machine.toFixed(2));

    });


    var NOofhrs = $("#txtNOofhrs").val() == "" ? "0" : $("#txtNOofhrs").val();
    var TargetHR = parseFloat(DailyTarget) / parseFloat(NOofhrs);

    if (isNaN(TargetHR)) {
        TargetHR = 0;
    }

    $("#txtTargethr").val(TargetHR.toFixed(0));

    calculationPotCapAll();
    CalculationFooter();
}

function CalculationFooter() {

    var SMVSum = 0,
        Req_Machine = 0,
        Act_Machine = 0,
        Manual_SMV = 0,
        Req_Man = 0,
        Act_Man = 0;


    $("#Tbody_Tbl_operationsTable tr").each(function () {

        var row = $(this);
        var CurrRow = row.data("rowid");   // <tr data-rowid="1"> — important!

        SMVSum += parseFloat($("#TextBoxSMV-" + CurrRow).val() || 0);
        Req_Machine += parseFloat($("#TextReqMachine-" + CurrRow).val() || 0);
        Act_Machine += parseFloat($("#TextAct_Machine-" + CurrRow).val() || 0);
        Manual_SMV += parseFloat($("#TextBoxManual_SMV-" + CurrRow).val() || 0);
        Req_Man += parseFloat($("#TextReqMan-" + CurrRow).val() || 0);
        Act_Man += parseFloat($("#TextBoxAct_Man-" + CurrRow).val() || 0);
    });


    $("#txtNOHelper").val(Act_Man.toFixed(0));
    $("#txtsmv").val(SMVSum.toFixed(2));


    $("#TextBoxSMV-").attr("disabled", true);
    $("#TextAct_Machine-").attr("disabled", true);
    $("#TextBoxManual_SMV-").attr("disabled", true);
    $("#TextBoxAct_Man-").attr("disabled", true);
}



function calculationPotCapAll() {

    var Eff = $("#txtEff").val() == "" ? "0" : $("#txtEff").val();


    $("#Tbody_Tbl_operationsTable tr").each(function () {

        var row = $(this);
        var CurrRow = row.data("rowid");  // <tr data-rowid="1">

        var MCSMV = $("#TextBoxSMV-" + CurrRow).val() || 0;
        var Manual_SMV = $("#TextBoxManual_SMV-" + CurrRow).val() || 0;

        var PotCapval = ((parseFloat(Eff) / 100) * (60 / (parseFloat(MCSMV) + parseFloat(Manual_SMV))));

        if (isNaN(PotCapval) ||
            (MCSMV == "" && Manual_SMV == "") ||
            (Manual_SMV == "0" && MCSMV == "0")) {

            PotCapval = 0;
        }

        var PotCap = PotCapval.toFixed(0);

        $("#TextPotCap-" + CurrRow).val(PotCap);

    });
}


function DailyTargetCal() {


    var NoOfMC = $("#txtNoOfMC").val() == "" ? "0" : $("#txtNoOfMC").val();
    var PlannedMinutes = $("#txtPlannedMinutes").val() == "" ? "0" : $("#txtPlannedMinutes").val()
    var SMV = $("#txtsmv").val() == "" ? "0" : $("#txtsmv").val()
    var Eff = $("#txtEff").val() == "" ? "0" : $("#txtEff").val()
    var DailyTraget = ((parseFloat(NoOfMC) * parseFloat(PlannedMinutes) * parseFloat(Eff)) / 100) / parseFloat(SMV)
    if (isNaN(DailyTraget)) {
        DailyTraget = 0;
    }
    $("#txtDailyTarget").val(DailyTraget.toFixed(0));




}

function BindDDlAdd(InCurrRow) {
    $('#DDLParts-'+ InCurrRow).select2();
    $('#DDLMacType-' + InCurrRow).select2();
    $('#DDLSPLAttach-' + InCurrRow).select2();
    $('#DDLOP_Type-' + InCurrRow).select2();
    var CompCode = $("#HCompcode").val()

    var Type = "0";

    $('#DDLParts-' + InCurrRow).find('option').remove();
    // $('#DDLOperation-' + InCurrRow).find('option').remove();
    $('#DDLMacType-' + InCurrRow).find('option').remove();
    $('#DDLSPLAttach-' + InCurrRow).find('option').remove();

    $('#DDLParts-' + InCurrRow).append($("<option></option>").attr("value", 0).text('-Select-'));
    $.each(DllPartsData, function (i,v) {
        $('#DDLParts-' + InCurrRow).append($("<option></option>").attr("value", v.ID).text(v.Section));
    });

    $('#DDLMacType-' + InCurrRow).append($("<option></option>").attr("value", 0).text('-Select-'));
    $.each(DllMachineTypeData, function (i,v) {
        $('#DDLMacType-' + InCurrRow).append($("<option></option>").attr("value", v.ID).text(v.MachineType));
    });

    Bindoperation("", InCurrRow);

    $('#DDLSPLAttach-' + InCurrRow).append($("<option></option>").attr("value", 0).text('-Select-'));
    $.each(DllAttachmentData, function (i,v) {

        $('#DDLSPLAttach-' + InCurrRow).append($("<option></option>").attr("value", v.ID).text(v.SplAttach));
    });

    $('#DDLOP_Type-' + InCurrRow).append(`
            <option value="MID LINE">MID LINE</option>
            <option value="END LINE">END LINE</option>
        `);



    CalculationFooter();
}


function Bindoperation(SearchText, RowNo) {

    var CompCode = $("#HCompcode").val()

}

//function AddNewRowAddMode(InCurrRow) {
//    var GridJdata = new Array();
//    var Arrindex = 0;
//    GridJdata[Arrindex] = {
//        "Sno": InCurrRow
//        , "DDLParts": ''
//        , "DDLOperation": ''
//        , "SMV": 0
//        , "Req_Machine": 0
//        , "Act_Machine": 0
//        , "Manual_SMV": 0
//        , "Req_Man": 0
//        , "Act_Man": 0
//        , "Pot_Cap": 0
//        , "DDLMacType": ''
//        , "SPLAttach_Code": 0
//        , "DDLSPLAttach": ''
//        , "Remarks": ''
//        , "Create": ''
//        , "Delete": ''
//        , "Up": ''
//        , "Down": ''
//        , "Parts": 0
//        , "Operation": 0
//        , "MacType": 0
//        , "GroupSno": InCurrRow
//    }
//    Arrindex += 1;

//    return GridJdata;
//}
function AddRowToTbody(rowId) {

    let html = `
        <tr data-id="${rowId}" style="border-bottom:1px solid #dee2e6;">

            <!-- S.No. -->
            <td style="text-align:center; vertical-align:middle; padding:4px; border:1px solid #dee2e6;">
                ${rowId}
            </td>

            <!-- Parts -->
            <td style="vertical-align:middle; padding:4px; border:1px solid #dee2e6;">
                <select id="DDLParts-${rowId}" style="width:100%; padding:2px 4px; font-size:12px; 
                               border:1px solid #ced4da; border-radius:4px;">
                    <option>Select Parts</option>
                </select>
            </td>

            <!-- Operation -->
            <td style="vertical-align:middle; padding:4px; border:1px solid #dee2e6;">
             <div class="search-container" style="position: relative;">
               <input type="text" class="operation-search-input"
                           onkeydown="handleToggleOperationRslt(event, ${rowId})"
                           oninput="handleDDLOperation(event, ${rowId})"
                           style="width:100%; padding:2px 4px; font-size:12px;
                                  border:1px solid #ced4da; border-radius:4px;"
                id="DDLOperation-${rowId}">
            </div>
            </td>

            <!-- Type -->
            <td style="vertical-align:middle; padding:4px; border:1px solid #dee2e6;">
                <select id="DDLOP_Type-${rowId}" style="width:100%; padding:2px 4px; font-size:12px; 
                               border:1px solid #ced4da; border-radius:4px;">
                    <option>Select Type</option>
                </select>
            </td>

            <!-- MC/SMV -->
            <td style="text-align:right; vertical-align:middle; padding:4px; border:1px solid #dee2e6;">
                <input id="TextBoxSMV-${rowId}" type="text" value="0.00"
                       style="width:100%; text-align:right; padding:2px 4px; font-size:12px; 
                              border:1px solid #ced4da; border-radius:4px;">
            </td>

            <!-- Req.Mc -->
            <td style="text-align:right; vertical-align:middle; padding:4px; border:1px solid #dee2e6;">
                <input type="text" value="0" readonly
                       style="width:100%; text-align:right; padding:2px 4px; font-size:12px; 
                              background:#e9ecef; border:1px solid #ced4da; border-radius:4px;">
            </td>

            <!-- Act.Mc -->
            <td style="text-align:right; vertical-align:middle; padding:4px; border:1px solid #dee2e6;">
                <input id="TextAct_Machine-${rowId}" type="text" value="0"
                       style="width:100%; text-align:right; padding:2px 4px; font-size:12px; 
                              border:1px solid #ced4da; border-radius:4px;">
            </td>

            <!-- Manual SMV -->
            <td style="text-align:right; vertical-align:middle; padding:4px; border:1px solid #dee2e6;">
                <input id="TextBoxManual_SMV-${rowId}" type="text" value="0.00"
                       style="width:100%; text-align:right; padding:2px 4px; font-size:12px; 
                              border:1px solid #ced4da; border-radius:4px;">
            </td>

            <!-- Req.Man -->
            <td style="text-align:right; vertical-align:middle; padding:4px; border:1px solid #dee2e6;">
                <input type="text" value="0" readonly
                       style="width:100%; text-align:right; padding:2px 4px; font-size:12px; 
                              background:#e9ecef; border:1px solid #ced4da; border-radius:4px;">
            </td>

            <!-- Act.Man -->
            <td style="text-align:right; vertical-align:middle; padding:4px; border:1px solid #dee2e6;">
                <input id="TextBoxAct_Man-${rowId}" type="text" value="0" readonly
                       style="width:100%; text-align:right; padding:2px 4px; font-size:12px; 
                              background:#e9ecef; border:1px solid #ced4da; border-radius:4px;">
            </td>

            <!-- Pot. -->
            <td style="text-align:right; vertical-align:middle; padding:4px; border:1px solid #dee2e6;">
                <input type="text" value="0"
                       style="width:100%; text-align:right; padding:2px 4px; font-size:12px; 
                              border:1px solid #ced4da; border-radius:4px;">
            </td>

            <!-- Mac Type -->
            <td style="vertical-align:middle; padding:4px; border:1px solid #dee2e6;">
                <select id="DDLMacType-${rowId}" style="width:100%; padding:2px 4px; font-size:12px; 
                               border:1px solid #ced4da; border-radius:4px;">
                    <option>Select Machine Type</option>
                </select>
            </td>

            <!-- Attach Code -->
            <td style="vertical-align:middle; padding:4px; border:1px solid #dee2e6;">
                  <input id="TextBoxSPLAttach_Code-${rowId}" type="text" value="0" 
                       style="width:100%; text-align:right; padding:2px 4px; font-size:12px; 
                              background:#e9ecef; border:1px solid #ced4da; border-radius:4px;">
            </td>

            <!-- Attachment -->
            <td style="vertical-align:middle; padding:4px; border:1px solid #dee2e6;">
                <select id="DDLSPLAttach-${rowId}" style="width:100%; padding:2px 4px; font-size:12px; 
                               border:1px solid #ced4da; border-radius:4px;">
                    <option>Select Attachment</option>
                </select>
            </td>

            <!-- Notes -->
            <td style="vertical-align:middle; padding:4px; border:1px solid #dee2e6;">
                <input id="TextBoxRemarks-${rowId}" type="text" placeholder="Notes..."
                       style="width:100%; padding:2px 4px; font-size:12px; 
                              border:1px solid #ced4da; border-radius:4px;">
            </td>

            <!-- Actions -->
            <td style="text-align:center; vertical-align:middle; padding:4px; border:1px solid #dee2e6;">
                <div class="btn-group btn-group-sm" role="group">
                    <a class="btn btn-sm " onclick="AddRowBelow(${rowId})" data-id="${rowId}" title="Add Row Below"> <i class="fa-solid fa-plus"></i> </a> 
                    <a class="btn btn-sm btn-copy" data-id="${rowId}" title="Delete Row" onclick="DeleteRow(this,${rowId})"> <i class="fa-regular fa-copy"></i> </a> 
                    <a onclick="MoveUp(event, ${rowId})"   class="btn btn-sm btn-up"  data-id="${rowId}"  title="Move Up"> <i class="fa-solid fa-angles-up"></i></a>
                    <a onclick="MoveDown(event, ${rowId})" class="btn btn-sm btn-down" data-id="${rowId}" title="Move Down"> <i class="fa-solid fa-angles-down"></i> </a>
                </div>
            </td>

        </tr>
    `;

    $("#Tbody_Tbl_operationsTable").append(html);
}

function confirmDialog(rowId) {
    var Operation = $(`#DDLOperation-${rowId}`).val();// this.value; 
    $('#Lblmsg').text('Do want to add new operation : ' + Operation);

    $("#Dvconfirmdialog").dialog({
        title: "Warning !",
        width: 260,
        height: 140,
        resizable: false,
        modal: true,
        autoOpen: false,
        buttons: {
            "Confirm": function (e) {


                IE_Operation(rowId, Operation);
                $('#Dvconfirmdialog').dialog("close");
            },
            "Cancel": function () {
                $('#Dvconfirmdialog').dialog("close");
                return false;
            }
        }, position: ['center', 'center']
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

    $('#Dvconfirmdialog').dialog("open");
}

function IE_Operation(RowNo, Operation) {

    $.ajax(
        {
            type: "GET",
            url: URL + "/IE_Operation",
            contentType: "application/json; charset=utf-8",
            data: { Operation: JSON.stringify(Operation) },
            dataType: "json",
            success: function (response) {
                $('#DDLOperation-' + RowNo).jqxComboBox('val', Operation);
                let newString = `<span style="color:#12A1D1; font-weight: 600">${Operation.toUpperCase()}</span>`
                let st = `<li  class="hoveredLi"  onclick="handleSelectedOperation('${RowNo}', '${response.d}', '${Operation}')" style="list-style:none; cursor: pointer" data-id="${response.d}" data-value="${Operation}">${newString}</li>`
                $('#DDLOperation-' + RowNo).append(st);
                $('#operationResltDDL-' + RowNo).append(st);

                $('#DDLOperation-' + RowNo).val(Operation);

                handleSelectedOperation(RowNo, response.d, Operation)

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}

let index = 0; 

function handleDDLOperation(event, rowId) {

    let inputElement = event.target;

    fetch(`http://192.168.41.19:93/Api/Operation/GetOperation?OperationName=${inputElement.value}&DeptID=5&opid=${$("#HOPID").val()}`)
        .then(res => res.json())
        .then(data => {

            // Only required 3 parameters — FIXED
            showSearchSuggestions($(inputElement), data, rowId);

            //setTimeout(() => {
            //    let resltListContainer = document.getElementById(`operationResltDDL-${rowId}`);
            //    if (!resltListContainer) return;

            //    let allDivs = resltListContainer.querySelectorAll(".search-suggestion");

            //    if (allDivs.length > 0) {
            //        allDivs[0].classList.add("active");
            //    }

            //    index = 0; // reset selection
            //}, 100);

        })
        .catch(err => console.error(err));
}



function handleSelectedOperation(rowId, dataId, dataValue) {
    let ddlOpInp = document.getElementById(`DDLOperation-${rowId}`)
    ddlOpInp.value = dataValue
    $('#OparationBreak').jqGrid('setCell', rowId, 'Operation', dataValue)
    $(`#operationResltDDL-${rowId}`).hide()
    index = 0
}

function handleToggleOperationRslt(event, rowId) {

    const resltListContainer = document.getElementById(`operationResltDDL-${rowId}`);
    if (!resltListContainer) return;

    // since suggestions are in DIVs, not LI
    const allItems = resltListContainer.querySelectorAll(".search-suggestion");
    if (allItems.length === 0) return;

    // remove active from all
    allItems.forEach(el => el.classList.remove("active"));

    // ⬆ Arrow Up
    if (event.key === "ArrowUp") {

        index = Math.max(0, index - 1);

        allItems[index].classList.add("active");

        // scroll to keep highlighted item visible
        allItems[index].scrollIntoView({ block: "nearest" });
    }

    // ⬇ Arrow Down
    else if (event.key === "ArrowDown") {

        index = Math.min(allItems.length - 1, index + 1);

        allItems[index].classList.add("active");

        allItems[index].scrollIntoView({ block: "nearest" });
    }

    // ⏎ Enter Key
    else if (event.key === "Enter") {

        const selectedEl = allItems[index];
        if (selectedEl) {

            const value = selectedEl.getAttribute("data-value");
            const id = selectedEl.getAttribute("data-id");

            event.target.value = value;

            ChangeDDLOP_Type("", rowId);

            $('#OparationBreak').jqGrid('setCell', rowId, 'Operation', value);

            event.target.setAttribute("data-id", id);
            event.target.setAttribute("data-text", value);

            $(`#operationResltDDL-${rowId}`).hide();

            index = 0;
        } else {
            event.preventDefault();
            confirmDialog(rowId);
        }
    }

    // highlight updated index
    if (allItems[index]) {
        allItems[index].classList.add("active");
    }
}


function GridPrintColor(CopyType) {

    var BuyreID = 0, DDLStyle = 0, DDLGarment = "";

    if (CopyType == 1) {
        BuyreID = $("#DDLBuyer option:selected").val() || 0;
        DDLStyle = $("#DDLStyle option:selected").val() || 0;
        DDLGarment = $("#DDLGarment option:selected").val() || 0;
    } else {
        BuyreID = $("#DDLBuyer option:selected").val() || 0;
        DDLStyle = $("#DDLStyle option:selected").val() || 0;
        DDLGarment = $("#DDLGarment option:selected").val() || 0;
    }

    var Compcode = $("#HCompcode").val();

    $.ajax({
        url: "/IE/GridPrintColor",
        type: "POST",
        contentType: "application/json",
        data: JSON.stringify({
            BuyreID: BuyreID,
            DDLStyle: DDLStyle,
            DDLGarment: DDLGarment,
            Compcode: Compcode
        }),
        success: function (res) {

            var data = JSON.parse(res);

            var tbody = $("#Tbody_Tbl_PrintColorQty");
            tbody.empty();

            var totalQty = 0;

            if (data.length === 0) {
                tbody.append(`
                    <tr class="print-colour-item">
                        <td colspan="2" class="text-center text-muted">
                            Record Not Found
                        </td>
                    </tr>
                `);
                $("#txtTotal").text(0);
                return;
            }

            $.each(data, function (i, item) {

                var qty = parseFloat(item.qty) || 0;
                totalQty += qty;

                var tr = `
                    <tr class="print-colour-item">
                        <td>${item.COLOUR}</td>
                        <td class="text-end">
                            <span class="badge bg-light text-dark">${qty}</span>
                        </td>
                    </tr>
                `;

                tbody.append(tr);
            });

            $("#txtTotal").text(totalQty);

            var Type = $("#HType").val();
            if (Type == "1") {
                IE_TargetCost();
            }
        },
        error: function () {
            alert("Error while loading Print/Colour data");
        }
    });
}


function IE_TargetCost() {
    var Total = $("#txtTotal").val();
    $.ajax(
        {
            type: "GET",
            url: "/IE/IE_TargetCost",
            contentType: "application/json; charset=utf-8",
            data: { Total: JSON.stringify(Total) },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    $("#txtTargetCostToMer").val(response.d);
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function onOBStageChange() {
    selectedOBStage = $('#DDLOBStage').val();
    checkFiltersAndLoadTable();
}

function checkFiltersAndLoadTable() {

    if (selectedBuyer && selectedStyle && selectedGarment) {
        loadTableData();
    } else {
        if (dataTable) {
            dataTable.clear().draw();
        }
    }
}

function loadTableData() {

    //Ensure DataTable is initialized
    if (!dataTable) {
        //initializeDataTable();

        // Wait a bit for DataTable to initialize
        setTimeout(loadTableData, 100);
        return;
    }

    const data = window.operationBreakdownData.sampleOperations || [];

    if (dataTable && $.fn.DataTable.isDataTable('#Tbl_operationsTable')) {
        try {
            ensureSerialNumbers(data);
            renumberSerials(data);

            // Clear existing data
            dataTable.clear();

            // Add new data
            if (data.length > 0) {
                dataTable.rows.add(data).draw();
            } else {
                dataTable.draw();
            }

            // Trigger calculations after data is loaded
            setTimeout(function () {
                updateAllPOTValues();
                updateFilterSectionCalculations();
                updateFooterTotals(); // Update footer totals

                // Fix scrollbar visibility
                $('.dataTables_scrollBody').css('overflow-y', 'auto');
            }, 300);

        } catch (error) {
            showNotification('Error loading table data. Please try again.', 'error');
        }
    } else {
        // Try to reinitialize
        //initializeDataTable();
        setTimeout(loadTableData, 200);
    }
}

//=======Process flow Functionality implemented here ========

// Open Process Flow Modal
// ==================================================
// PROCESS FLOW MODAL FUNCTIONALITY

// Open Process Flow Modal
function openProcessFlowModal() {

    // Check if buyer and style are selected
    if (!selectedBuyer || !selectedStyle) {
        showNotification('⚠️ Please select Buyer and Style No before opening Process Flow', 'warning');
        return;
    }

    // Set buyer, style, and garment values in modal
    const buyerText = $('#DDLBuyer option:selected').text() || selectedBuyer;
    const styleText = $('#DDLStyle option:selected').text() || selectedStyle;
    const garmentText = $('#DDLGarment option:selected').text() || selectedGarment;

    $('#pfBuyerValue').text(buyerText);
    $('#pfStyleValue').text(styleText);
    $('#pfGarmentValue').text(garmentText || 'Not Selected');

    // Clear existing rows
    $('#processFlowTableBody').empty();

    // Add initial row
    addProcessFlowRow();

    // Initialize draggable functionality
    makeProcessFlowDraggable();

    // Show modal with animation
    $('#processFlowModal').fadeIn(300);
    $('.process-flow-card').addClass('modal-show');

    // Prevent body scroll when modal is open
    $('body').css('overflow', 'hidden');

}

// Close Process Flow Modal
function closeProcessFlowModal() {
    // Prevent default behavior first
    if (event) {
        event.preventDefault();
        event.stopPropagation();
        event.stopImmediatePropagation();
    }


    $('.process-flow-card').removeClass('modal-show');
    $('#btnProcessflow').removeClass('active');

    // Fade out and hide modal
    $('#processFlowModal').fadeOut(300, function () {
        // Clear the table body
        $('#processFlowTableBody').empty();

        // Restore body scroll
        $('body').css('overflow', 'auto');

    });
}

// Add Process Flow Row  (prevents event propagation)
function addProcessFlowRow(event) {
    // Prevent event propagation to stop modal from closing
    if (event) {
        event.preventDefault();
        event.stopPropagation();
        event.stopImmediatePropagation();
    }

    const rowCount = $('#processFlowTableBody tr').length + 1;

    // Process options
    const processOptions = [
        { value: '', text: '-Select-' },
        { value: 'CUTTING', text: 'CUTTING' },
        { value: 'FUSING', text: 'FUSING' },
        { value: 'PRINTING', text: 'PRINTING' },
        { value: 'EMBROIDERY', text: 'EMBROIDERY' },
        { value: 'SEWING', text: 'SEWING' },
        { value: 'WASHING', text: 'WASHING' },
        { value: 'FINISHING', text: 'FINISHING' },
        { value: 'PACKING', text: 'PACKING' },
        { value: 'INSPECTION', text: 'INSPECTION' },
        { value: 'DELIVERY', text: 'DELIVERY' }
    ];

    // Build select dropdown
    let processSelect = '<select class="form-select form-select-sm process-select">';
    processOptions.forEach(function (opt) {
        processSelect += '<option value="' + opt.value + '">' + opt.text + '</option>';
    });
    processSelect += '</select>';

    // Build row HTML
    const rowHTML = `
        <tr class="process-flow-row">
            <td class="text-center">${rowCount}</td>
            <td>${processSelect}</td>
            <td>
                <input type="number" class="form-control form-control-sm text-end process-cost" 
                       value="0.00" min="0" step="0.01" placeholder="0.00">
            </td>
        </tr>
    `;

    // Append row to table
    $('#processFlowTableBody').append(rowHTML);

    // Focus on the new row's process select
    const newRow = $('#processFlowTableBody tr').last();
    newRow.find('.process-select').focus();

    // Add animation effect
    newRow.css('opacity', '0')
        .animate({ opacity: 1 }, 300);

}

// Save Process Flow  (prevents event propagation)
function saveProcessFlow(event) {
    // Prevent event propagation
    if (event) {
        event.preventDefault();
        event.stopPropagation();
        event.stopImmediatePropagation();
    }


    const rows = [];
    let isValid = true;
    let totalCost = 0;

    // Collect all process flow data
    $('#processFlowTableBody tr').each(function (index) {
        const process = $(this).find('.process-select').val();
        const cost = $(this).find('.process-cost').val();
        const rowNumber = index + 1;

        // Validate each row
        if (!process || process === '-Select-') {
            showNotification(`⚠️ Please select a process for row ${rowNumber}`, 'warning');
            isValid = false;
            return false;
        }

        if (!cost || parseFloat(cost) <= 0) {
            showNotification(`⚠️ Please enter a valid cost for "${process}"`, 'warning');
            isValid = false;
            return false;
        }

        rows.push({
            rowNumber: rowNumber,
            process: process,
            targetCost: parseFloat(cost).toFixed(2)
        });

        totalCost += parseFloat(cost);
    });

    if (!isValid) return;

    // Validate at least one row
    if (rows.length === 0) {
        showNotification('⚠️ Please add at least one process with cost', 'warning');
        return;
    }

    // Log data

    // Show success message
    showNotification(`✅ Process Flow saved successfully! Total Cost: $${totalCost.toFixed(2)}`, 'success');
}
// Make Process Flow Card Draggable
function makeProcessFlowDraggable() {
    const card = document.querySelector('.process-flow-card');
    if (!card) return;

    const header = card.querySelector('.process-flow-header');
    if (!header) return;

    let isDragging = false;
    let startX, startY, initialLeft, initialTop;

    // Remove existing event listeners if any
    header.removeEventListener('mousedown', startDrag);
    document.removeEventListener('mousemove', drag);
    document.removeEventListener('mouseup', stopDrag);

    // Add event listeners
    header.addEventListener('mousedown', startDrag);
    document.addEventListener('mousemove', drag);
    document.addEventListener('mouseup', stopDrag);

    function startDrag(e) {
        // Only start dragging if clicking on header (not on close button)
        if (e.target.classList.contains('btn-close-modal') ||
            e.target.closest('.btn-close-modal')) {
            return;
        }

        e.preventDefault();
        e.stopPropagation();

        isDragging = true;

        // Get starting positions
        startX = e.clientX;
        startY = e.clientY;

        // Get current position of modal
        const rect = card.getBoundingClientRect();
        initialLeft = rect.left;
        initialTop = rect.top;

        // Set cursor style
        header.style.cursor = 'grabbing';
        card.style.transition = 'none'; // Disable transition during drag
    }

    function drag(e) {
        if (!isDragging) return;

        e.preventDefault();

        // Calculate new position
        const deltaX = e.clientX - startX;
        const deltaY = e.clientY - startY;

        // Apply new position
        card.style.left = (initialLeft + deltaX) + 'px';
        card.style.top = (initialTop + deltaY) + 'px';
        card.style.transform = 'none'; // Remove translate transform
    }

    function stopDrag() {
        if (!isDragging) return;

        isDragging = false;
        header.style.cursor = 'grab';
        card.style.transition = 'all 0.3s ease'; // Restore transition
    }

    // Set initial cursor for header
    header.style.cursor = 'grab';
}

// Close modal when clicking outside 
$(document).on('click', function (e) {
    // Check if click is on modal overlay (not on the card itself)
    if ($(e.target).is('#processFlowModal') &&
        !$(e.target).closest('.process-flow-card').length &&
        $('#processFlowModal').is(':visible')) {
        closeProcessFlowModal();
    }
});

// Close modal with 
$(document).on('keydown', function (e) {
    if (e.key === 'Escape' && $('#processFlowModal').is(':visible')) {
        closeProcessFlowModal();
    }
});

// Export functions to window
window.closeProcessFlowModal = closeProcessFlowModal;
window.addProcessFlowRow = addProcessFlowRow;
window.saveProcessFlow = saveProcessFlow;
//window.viewSketchFromModal = viewSketchFromModal;


function onAddNewRow() {
    //if (!selectedBuyer || !selectedStyle || !selectedGarment || !selectedOBStage) {
    //    showNotification('⚠️ Please select all filters first', 'warning');
    //    return;
    //}

    const allData = dataTable ? dataTable.rows().data().toArray() : [];
    const newRow = {
        id: Date.now().toString(),
        sno: "",
        parts: '',
        operation: '',
        type: 'MID-LINE',
        mcSmv: '0',
        reqMc: '0',
        actMc: '0',
        manualSmv: '0',
        reqMan: '0',
        actMan: '0',
        pot: '0',
        macType: '0',
        attachCode: '0',
        attachment: '0',
        notes: ''
    };

    allData.push(newRow);
    renumberSerials(allData);
    dataTable.clear().rows.add(allData).draw();

    setTimeout(function () {
        const tr = $('#Tbl_operationsTable tbody tr[data-rowid="' + newRow.id + '"]');
        if (tr.length) {
            initializeSelect2ForRow(tr);
        }
        applyConsistentRowStyling();

        // Set the new row as active
        setActiveRow(newRow.id);

        // Update calculations
        updateAllPOTValues();
        updateFilterSectionCalculations();
        updateFooterTotals(); // Update footer totals
    }, 200);

    showNotification('✅ New row added successfully at the end', 'success');
}

function onViewSketch() {
    alert('View Sketch / Garments Pic functionality - To be implemented');
}

// ==================================================
// AUTO-CALCULATION FUNCTIONS - TEXT/STRING VERSION

function calculatePOTValue(mcSmv) {
    // Convert string to number for calculation, then back to string
    const mcValue = isNaN(parseFloat(mcSmv)) ? 0 : parseFloat(mcSmv);

    // Return as string with 2 decimal places
    return (mcValue).toFixed(2);
}

function calculateTotalSMV() {
    if (!dataTable) return "0";

    const allData = dataTable.rows().data().toArray();
    let totalSMV = 0;

    $.each(allData, function (index, row) {
        const mcSmv = isNaN(parseFloat(row.mcSmv)) ? 0 : parseFloat(row.mcSmv);
        totalSMV += mcSmv;
    });

    return totalSMV.toFixed(2);
}

function calculateTargetCost() {
    const totalSMV = parseFloat(calculateTotalSMV()) || 0;
    const perMinCost = parseFloat($('#txtPerMinCost').val()) || 1.5;

    if (totalSMV === 0 || isNaN(totalSMV)) {
        return "0";
    }

    const targetCost = totalSMV * perMinCost;
    return isNaN(targetCost) ? "0" : targetCost.toFixed(2);
}

function updateFilterSectionCalculations() {
    const totalSMV = calculateTotalSMV();
    const targetCost = calculateTargetCost();


    // Update SMV in filter section
    $('#txtsmv').val(totalSMV);

    // Update Target Cost in filter section
    $('#txtTargetCost').val(targetCost);
}

function updatePOTForRow(rowId) {
    const allData = dataTable.rows().data().toArray();
    const rowIndex = allData.findIndex(function (r) { return r.id == rowId; });

    if (rowIndex !== -1) {
        const row = allData[rowIndex];
        const potValue = calculatePOTValue(row.mcSmv);
        row.pot = potValue;

        const potInput = $('#Tbl_operationsTable tbody tr[data-rowid="' + rowId + '"] input[data-field="pot"]');
        if (potInput.length) {
            potInput.val(potValue);
        }

        // Also update the dataTable to reflect the change
        dataTable.row(rowIndex).data(row).invalidate();
    }
}

function updateAllPOTValues() {
    if (!dataTable) return;

    const allData = dataTable.rows().data().toArray();
    $.each(allData, function (index, row) {
        const potValue = calculatePOTValue(row.mcSmv);
        row.pot = potValue;
    });

    if (dataTable) {
        dataTable.rows().invalidate().draw(false);
    }
}

function updateRowData(rowId, field, value) {
    if (!rowDataChanges.has(rowId)) {
        rowDataChanges.set(rowId, {});
    }
    const changes = rowDataChanges.get(rowId);
    changes[field] = value;

    // Also update the visible row immediately
    const allData = dataTable.rows().data().toArray();
    const rowIndex = allData.findIndex(function (r) { return r.id == rowId; });
    if (rowIndex !== -1) {
        allData[rowIndex][field] = value;
    }

    //  Update footer totals when data changes
    if (field === 'mcSmv' || field === 'manualSmv' || field === 'reqMc' ||
        field === 'actMc' || field === 'reqMan' || field === 'actMan') {
        setTimeout(updateFooterTotals, 10);
    }

}

// ==================================================
// SMV VALIDATION - HANDLES TEXT INPUTS

function attachSMVValidation() {
    // Real-time validation for SMV inputs
    $(document).on('input', 'input[data-field="mcSmv"]', function () {
        const $input = $(this);
        const value = $input.val();

        // If value is not a valid number, set to "0" and show warning
        if (value !== '' && isNaN(parseFloat(value))) {
            $input.val('0');
            showNotification('⚠️ Only numbers are allowed in SMV fields', 'warning');

            // Force update the row data
            const field = $input.data('field');
            const rowId = $input.data('id');
            updateRowData(rowId, field, '0');

            // Update POT immediately
            updatePOTForRow(rowId);
            updateFilterSectionCalculations();
            updateFooterTotals(); //Update footer totals
        } else if (value !== '') {
            // Valid number - update calculations
            const field = $input.data('field');
            const rowId = $input.data('id');
            updateRowData(rowId, field, value);
            updatePOTForRow(rowId);
            updateFilterSectionCalculations();
            updateFooterTotals();
        }
    });

    // Also handle blur event to catch any remaining invalid values
    $(document).on('blur', 'input[data-field="mcSmv"]', function () {
        const $input = $(this);
        const value = $input.val();

        if (value === '' || isNaN(parseFloat(value))) {
            $input.val('0');
            const field = $input.data('field');
            const rowId = $input.data('id');
            updateRowData(rowId, field, '0');
            updatePOTForRow(rowId);
            updateFilterSectionCalculations();
            updateFooterTotals(); // ✅ Update footer totals
        }
    });
}

// ==================================================
// FOOTER TOTALS FUNCTIONALITY 
// ==================================================

function updateFooterTotals() {

    if (!dataTable) {
        return;
    }

    // Initialize totals
    let totalMC_SMV = 0;
    let totalReqMc = 0;
    let totalActMc = 0;
    let totalManualSMV = 0;
    let totalReqMan = 0;
    let totalActMan = 0;
    let totalPot = 0;
    let rowCount = 0;

    // Get all row data
    const allData = dataTable.rows().data().toArray();

    // Calculate totals
    allData.forEach(function (row) {
        // Convert to numbers safely
        const mcSmv = parseFloat(row.mcSmv) || 0;
        const reqMc = parseFloat(row.reqMc) || 0;
        const actMc = parseFloat(row.actMc) || 0;
        const manualSmv = parseFloat(row.manualSmv) || 0;
        const reqMan = parseFloat(row.reqMan) || 0;
        const actMan = parseFloat(row.actMan) || 0;


        // Add to totals
        totalMC_SMV += mcSmv;
        totalReqMc += reqMc;
        totalActMc += actMc;
        totalManualSMV += manualSmv;
        totalReqMan += reqMan;
        totalActMan += actMan;
        rowCount++;
    });



    // Update footer cells
    $('.footer-mcsmv').text(totalMC_SMV.toFixed(2));
    $('.footer-reqmc').text(totalReqMc.toFixed(0));
    $('.footer-actmc').text(totalActMc.toFixed(0));
    $('.footer-manualsmv').text(totalManualSMV.toFixed(2));
    $('.footer-reqman').text(totalReqMan.toFixed(0));
    $('.footer-actman').text(totalActMan.toFixed(0));
    $('.footer-count').text('Grand Total: ' + rowCount + ' Operations');


}

// ==================================================
// DATA TABLE INITIALIZATION
// ==================================================


$('#Tbl_operationsTable_wrapper .dataTables_scrollFoot').css({
    'display': 'block',
    'overflow': 'visible',
    'width': '100%'
});

// Ensure footer calculations show
setTimeout(function () {
    updateFooterTotals();
    $('#Tbl_operationsTable tfoot').show();
}, 100);

// ==================================================
// TABLE CELL CREATION FUNCTIONS

function createSelectCell(fieldName, rowId, currentValue, options, Type) {
    if (!options || !Array.isArray(options)) {
        return '<select class="form-select form-control-sm select2-table" data-field="' + fieldName + '" data-id="' + rowId + '"><option value="">Select</option></select>';
    }

    let html = '<select class="form-select form-control-sm select2-table" data-field="' + fieldName + '" data-id="' + rowId + '" id="' + Type + '_' + rowId + '">';
    html += '<option value="">Select</option>';

    $.each(options, function (index, opt) {
        const selected = opt.value === currentValue ? "selected" : "";
        html += '<option value="' + opt.value + '" ' + selected + '>' + opt.text + '</option>';
    });

    html += '</select>';
    return html;
}

//function createSearchInputCell(fieldName, rowId, currentValue, inputClass, placeholder, Type) {
//    const displayValue = '';
//    const placeholderClass = (currentValue && currentValue.trim() !== '') ? '' : 'placeholder-text';

//    return `
//        <div class="search-container" style="position: relative;">
//            <input type="text" 
//                   class="form-control form-control-sm search-input ${inputClass} ${placeholderClass}" 
//                   data-field="${fieldName}" 
//                   id="${Type}_${rowId}"
//                   data-id="${rowId}"
//                   value="${displayValue}"
//                   placeholder="${placeholder}"
//                   style="width: 100%;">
//        </div>
//    `;
//}

// ==================================================
// TABLE EVENT HANDLERS - UPDATED FOR FOOTER TOTALS

function attachTableEventHandlers() {


    // When user clicks on any table row, set it as active
    $(document).on('click', '#Tbl_operationsTable tbody tr.operation-row', function () {
        const rowId = $(this).attr('data-rowid');
        if (rowId) {
            setActiveRow(rowId);
        }
    });

    // When user changes a select, update row data immediately
    $(document).on('change', 'select.select2-table', function () {
        const field = $(this).data('field');
        const rowId = $(this).data('id');
        const value = $(this).val();
        updateRowData(rowId, field, value);
    });

    // When user types into text inputs update the row data immediately
    $(document).on('input', 'input[data-field].input-number', function () {
        const field = $(this).data('field');
        const rowId = $(this).data('id');
        const value = $(this).val();
        updateRowData(rowId, field, value);

        // ✅ Update footer totals for numeric fields
        if (field === 'mcSmv' || field === 'manualSmv' || field === 'reqMc' ||
            field === 'actMc' || field === 'reqMan' || field === 'actMan' ||
            field === 'attachCode') {
            setTimeout(updateFooterTotals, 50);
        }
    });

    // When user types into search inputs operations and notes - REAL-TIME UPDATE
    $(document).on('input', 'input.operation-search-input, input.notes-search-input', function () {
        const field = $(this).data('field');
        const rowId = $(this).data('id');
        const value = $(this).val();
        if (value !== $(this).attr('placeholder')) {
            updateRowData(rowId, field, value);
        }
    });

    // When user changes SMV values, update calculations immediately
    $(document).on('input change', 'input[data-field="mcSmv"], input[data-field="manualSmv"]', function () {
        const field = $(this).data('field');
        const rowId = $(this).data('id');
        const value = $(this).val();

        // Only update if it's a valid number
        if (!isNaN(parseFloat(value)) || value === '') {
            updateRowData(rowId, field, value || '0');
            updatePOTForRow(rowId);
            updateFilterSectionCalculations();
            updateFooterTotals(); // ✅ Update footer totals
        }
    });

    // Row operation buttons
    $('#Tbl_operationsTable tbody').on('click', '.btn-copy', function (e) {
        e.stopPropagation();
        const rowId = $(this).data('id');
        copyRow(rowId);
    });

   
    $('#Tbl_operationsTable tbody').on('click', '.btn-up', function (e) {
            
       
    });

    $('#Tbl_operationsTable tbody').on('click', '.btn-down', function (e) {
        e.stopPropagation();
        const rowId = $(this).data('id');
        moveRowDown(rowId);
    });

    //$('#Tbl_operationsTable tbody').on('click', '.btn-add-row', function (e) {
    //    e.stopPropagation();
    //    const rowId = $(this).data('id');
    //    AddRowBelow(rowId);
    //    debugger
    //    alert('vshdj')
    //});

    $('#Tbl_operationsTable tbody').on('click', '.btn-update', function (e) {
        e.stopPropagation();
        const rowId = $(this).data('id');
        updateRow(rowId);
    });

    $('#Tbl_operationsTable tbody').on('click', '.btn-delete', function (e) {
        e.stopPropagation();
        const rowId = $(this).data('id');
        DeleteRow(rowId);
    });

}



// ==================================================
// ROW OPERATION FUNCTIONS - UPDATED FOR FOOTER TOTALS

function setActiveRow(rowId) {
    $('.operation-row').removeClass('active-row');
    $('#Tbl_operationsTable tbody tr[data-rowid="' + rowId + '"]').addClass('active-row');
    activeRowId = rowId;
}

function copyRow(rowId) {
    try {
        const rowData = dataTable.rows().data().toArray().find(function (r) { return r.id == rowId; });
        if (!rowData) {
            showNotification('Row not found!', 'error');
            return;
        }

        const textToCopy = `
            Operation: ${rowData.operation}
            Parts: ${rowData.parts}
            Type: ${rowData.type}
            MC/SMV: ${rowData.mcSmv}
            Manual SMV: ${rowData.manualSmv}
            Notes: ${rowData.notes}
        `.trim();

        copyTextToClipboard(textToCopy);
        showNotification('✅ Row data copied to clipboard!', 'success');
    } catch (error) {
        console.error('❌ Error copying row:', error);
        showNotification('Failed to copy row data!', 'error');
    }
}

function copyTextToClipboard(text) {
    if (navigator.clipboard && window.isSecureContext) {
        return navigator.clipboard.writeText(text);
    } else {
        const textarea = document.createElement('textarea');
        textarea.value = text;
        textarea.style.position = 'fixed';
        textarea.style.left = '-999999px';
        textarea.style.top = '-999999px';
        document.body.appendChild(textarea);
        textarea.focus();
        textarea.select();
        try {
            document.execCommand('copy');
        } catch (err) {
            console.error('❌ Fallback copy failed: ', err);
            throw err;
        } finally {
            document.body.removeChild(textarea);
        }
    }
}


function MoveUp(e, rowId) {
    e.preventDefault();

    const $currentRow = $('#Tbody_Tbl_operationsTable')
        .find(`tr[data-id='${rowId}']`);

    const $prevRow = $currentRow.prev('tr');

    // Agar first row nahi hai
    if ($prevRow.length > 0) {
        $currentRow.insertBefore($prevRow);

        renumberRows();              // S.No update
        updateAllPOTValues();
        updateFilterSectionCalculations();
        updateFooterTotals();
    }
}

function MoveDown(e, rowId) {
    e.preventDefault();

    const $currentRow = $('#Tbody_Tbl_operationsTable')
        .find(`tr[data-id='${rowId}']`);

    const $nextRow = $currentRow.next('tr');

    if ($nextRow.length > 0) {
        $currentRow.insertAfter($nextRow);

        renumberRows();
        updateAllPOTValues();
        updateFilterSectionCalculations();
        updateFooterTotals();
    }
}



//function moveRowUp(rowId) {
//    
//    const allData = dataTable.rows().data().toArray();
//    const currentIndex = allData.findIndex(function (r) { return r.id == rowId; });

//    if (currentIndex > 0) {
//        [allData[currentIndex], allData[currentIndex - 1]] = [allData[currentIndex - 1], allData[currentIndex]];
//        renumberSerials(allData);
//        dataTable.clear().rows.add(allData).draw();
//        setActiveRow(rowId);
//        updateAllPOTValues();
//        updateFilterSectionCalculations();
//        updateFooterTotals(); // ✅ Update footer totals
//    }
//}

//function moveRowDown(rowId) {
//    const allData = dataTable.rows().data().toArray();
//    const currentIndex = allData.findIndex(function (r) { return r.id == rowId; });

//    if (currentIndex < allData.length - 1) {
//        [allData[currentIndex], allData[currentIndex + 1]] = [allData[currentIndex + 1], allData[currentIndex]];
//        renumberSerials(allData);
//        dataTable.clear().rows.add(allData).draw();
//        setActiveRow(rowId);
//        updateAllPOTValues();
//        updateFilterSectionCalculations();
//        updateFooterTotals(); // ✅ Update footer totals
//    }
//}


function renumberRows() {
    $('#Tbody_Tbl_operationsTable tr').each(function (index) {
        $(this).find('td:first').text(index + 1);
    });
}


//function addRowBelow(rowId) {
//    const allData = dataTable.rows().data().toArray();
//    const currentIndex = allData.findIndex(function (r) { return r.id == rowId; });

//    if (currentIndex !== -1) {
//        const newRow = {
//            id: Date.now().toString(),
//            sno: "",
//            parts: '',
//            operation: '',
//            type: 'MID-LINE',
//            mcSmv: '0',
//            reqMc: '0',
//            actMc: '0',
//            manualSmv: '0',
//            reqMan: '0',
//            actMan: '0',
//            pot: '0',
//            macType: '0',
//            attachCode: '0',
//            attachment: '0',
//            notes: ''
//        };

//        allData.splice(currentIndex + 1, 0, newRow);
//        renumberSerials(allData);
//        dataTable.clear().rows.add(allData).draw();

//        setTimeout(function () {
//            const tr = $('#Tbl_operationsTable tbody tr[data-rowid="' + newRow.id + '"]');
//            if (tr.length) {
//                initializeSelect2ForRow(tr);
//            }
//            applyConsistentRowStyling();
//            setActiveRow(newRow.id);
//            updateAllPOTValues();
//            updateFilterSectionCalculations();
//            updateFooterTotals(); // ✅ Update footer totals
//        }, 200);

//    } else {
//        showNotification('❌ Row not found!', 'error');
//    }
//}

function AddRowBelow(rowId) {
   
    // current row
    let $currentRow = $('#Tbody_Tbl_operationsTable tr[data-id="' + rowId + '"]');

    if ($currentRow.length === 0) {
        alert("Row not found");
        return;
    }

    // new unique row id
    let newRowId = Date.now();

    let html = `
        <tr data-id="${newRowId}" style="border-bottom:1px solid #dee2e6;">

            <!-- S.No. -->
            <td class="sno" style="text-align:center; vertical-align:middle; padding:4px; border:1px solid #dee2e6;">
                0
            </td>

            <!-- Parts -->
            <td style="vertical-align:middle; padding:4px; border:1px solid #dee2e6;">
                <select id="DDLParts-${newRowId}" style="width:100%; padding:2px 4px; font-size:12px;">
                    <option>Select Parts</option>
                </select>
            </td>

            <!-- Operation -->
            <td style="vertical-align:middle; padding:4px; border:1px solid #dee2e6;">
                <div class="search-container">
                    <input type="text"
                        id="DDLOperation-${newRowId}"
                        class="operation-search-input"
                        onkeydown="handleToggleOperationRslt(event, ${newRowId})"
                        oninput="handleDDLOperation(event, ${newRowId})"
                        style="width:100%; padding:2px 4px; font-size:12px;">
                </div>
            </td>

            <!-- Type -->
            <td style="vertical-align:middle; padding:4px; border:1px solid #dee2e6;">
                <select id="DDLOP_Type-${newRowId}" style="width:100%; padding:2px 4px; font-size:12px;">
                    <option>Select Type</option>
                </select>
            </td>

            <!-- MC/SMV -->
            <td style="text-align:right; padding:4px; border:1px solid #dee2e6;">
                <input id="TextBoxSMV-${newRowId}" type="text" value="0.00" style="width:100%; text-align:right;">
            </td>

            <td><input type="text" value="0" readonly></td>

            <td>
                <input id="TextAct_Machine-${newRowId}" type="text" value="0">
            </td>

            <td>
                <input id="TextBoxManual_SMV-${newRowId}" type="text" value="0.00">
            </td>

            <td><input type="text" value="0" readonly></td>

            <td>
                <input id="TextBoxAct_Man-${newRowId}" type="text" value="0" readonly>
            </td>

            <td><input type="text" value="0"></td>

            <td>
                <select id="DDLMacType-${newRowId}">
                    <option>Select Machine Type</option>
                </select>
            </td>

            <td>
                <input id="TextBoxSPLAttach_Code-${newRowId}" type="text" value="0">
            </td>

            <td>
                <select id="DDLSPLAttach-${newRowId}">
                    <option>Select Attachment</option>
                </select>
            </td>

            <td>
                <input id="TextBoxRemarks-${newRowId}" type="text" placeholder="Notes...">
            </td>

            <!-- Actions -->
            <td style="text-align:center;">
                <div class="btn-group btn-group-sm">
                    <a class="btn btn-sm " onclick="AddRowBelow(${newRowId})">
                        <i class="fa-solid fa-plus"></i>
                    </a>
                    <a class="btn btn-sm btn-copy" onclick="DeleteRow(this,${newRowId})">
                        <i class="fa-regular fa-copy"></i>
                    </a>
                    <a onclick="MoveUp(event, ${newRowId})" class="btn btn-sm btn-up">
                        <i class="fa-solid fa-angles-up"></i>
                    </a>
                    <a onclick="MoveDown(event, ${newRowId})" class="btn btn-sm btn-down">
                        <i class="fa-solid fa-angles-down"></i>
                    </a>
                </div>
            </td>

        </tr>
    `;

    // 👇 Insert BELOW current row
    $currentRow.after(html);

    // re-number serials
    BindDDlAdd(newRowId);
    DailyTargetCal();
    Effiance();
}


function updateRow(rowId) {
    if (rowDataChanges.has(rowId)) {
        const changes = rowDataChanges.get(rowId);
        const allData = dataTable.rows().data().toArray();
        const rowIndex = allData.findIndex(function (r) { return r.id == rowId; });

        if (rowIndex !== -1) {
            allData[rowIndex] = { ...allData[rowIndex], ...changes };
            rowDataChanges.delete(rowId);
            dataTable.rows().invalidate().draw(false);
            showNotification('✅ Row updated successfully!', 'success');
            updateAllPOTValues();
            updateFilterSectionCalculations();
            updateFooterTotals(); // ✅ Update footer totals
        }
    } else {
        showNotification('ℹ️ No changes to update for this row', 'info');
    }
}

//function deleteRow(rowId) {
//    Swal.fire({
//        title: "Delete This Row?",
//        text: "You cannot undo after deleting!",
//        icon: "warning",
//        showCancelButton: true,
//        confirmButtonColor: "#3498DB",
//        cancelButtonColor: "#d33",
//        confirmButtonText: "Yes, delete!"
//    }).then(function (result) {
//        if (result.isConfirmed) {
//            const allData = dataTable.rows().data().toArray();
//            const rowIndex = allData.findIndex(function (r) { return r.id == rowId; });

//            if (rowIndex !== -1) {
//                allData.splice(rowIndex, 1);
//                renumberSerials(allData);
//                dataTable.clear().rows.add(allData).draw();

//                rowDataChanges.delete(rowId);
//                originalRowData.delete(rowId);
//                activeRowId = null;

//                updateAllPOTValues();
//                updateFilterSectionCalculations();
//                updateFooterTotals(); //  Update footer totals

//                Swal.fire({
//                    title: "Deleted!",
//                    text: "Row has been removed.",
//                    icon: "success",
//                    timer: 1500,
//                    showConfirmButton: false
//                });
//            } else {
//                showNotification(' Row not found!', 'error');
//            }
//        }
//    });
//}

function DeleteRow(rowId) {

    const $tbody = $('#Tbody_Tbl_operationsTable');
    const $row = $tbody.find('#' + rowId);

    if ($row.length === 0) {
        console.warn('Row not found:', rowId);
        return;
    }

    // Remove row from DOM
    $row.remove();

    // Build array from tbody rows
    const arr = [];
    $('#Tbody_Tbl_operationsTable tr').each(function () {
        const rowData = $(this).data('row'); // assume row data stored here
        if (rowData) arr.push(rowData);
    });

    // Re-number using existing function
    renumberSerials(arr);

    // Update S.No column in UI
    $('#Tbody_Tbl_operationsTable tr').each(function (i) {
        $(this).find('td:first').text(i + 1);
    });

    // Footer & calculations
    $('.footer-count').text('Grand Total: ' + arr.length + ' Operations');
    updateAllPOTValues();
    updateFilterSectionCalculations();
    updateFooterTotals();
}



// ==================================================
// UTILITY FUNCTIONS

function ensureSerialNumbers(arr) {
    if (!Array.isArray(arr)) return;
    let max = arr.reduce(function (m, r) {
        return Math.max(m, (parseInt(r.sno) || 0));
    }, 0);
    $.each(arr, function (index, r) {
        if (!r.sno || r.sno === "0") {
            max += 1;
            r.sno = max.toString();
        }
    });
}

function renumberSerials(arr) {
    if (!Array.isArray(arr)) return;
    $.each(arr, function (i, r) {
        r.sno = (i + 1).toString();
    });
}

function applyConsistentRowStyling() {
    $('.operation-row .form-control').css({
        'height': '28px',
        'min-height': '28px',
        'line-height': '1.2',
        'font-size': '12px'
    });

    $('.operation-row .select2-container .select2-selection--single').css({
        'height': '28px',
        'min-height': '28px',
        'border': '1px solid #ced4da',
        'border-radius': '0.25rem'
    });

    $('.operation-row .select2-selection__rendered').css({
        'line-height': '26px',
        'font-size': '12px'
    });

    $('.operation-row td').addClass('align-middle');
}

function attachNumberFormatting() {
    $(document).on('input', 'input.input-number', function (e) {
        formatNumberInput(this);
    });
}

function formatNumberInput(input) {
    if (input.value === '' || input.value === '0') {
        input.value = '0';
    } else {
        let value = parseFloat(input.value);
        if (!isNaN(value)) {
            input.value = value.toString();
        }
    }
}

function preventNegativeInputs() {
    $(document).on('input', 'input.input-number', function (e) {
        if (parseFloat($(this).val()) < 0) {
            $(this).val('0');
            showNotification('⚠️ Negative values are not allowed', 'warning');
        }
    });

    $('input.input-number').attr('min', '0');
}

function validateDataStructure() {
    const data = window.operationBreakdownData;
    if (!data) {
        console.error('❌ operationBreakdownData is not defined');
        showNotification('❌ Operation breakdown data is not available. Please refresh the page.', 'error');
        return false;
    }
    return true;
}

function showNotification(message, type = "info") {
    if (typeof Swal !== 'undefined') {
        Swal.fire({
            title: type.charAt(0).toUpperCase() + type.slice(1),
            text: message,
            icon: type,
            timer: 2000,
            showConfirmButton: false
        });
    } else {
        alert(message);
    }
}

// ==================================================
// DEBUGGING & EXPORT

window.operationBreakdown = {
    dataTable,
    isAddModeActive,
    selectedBuyer,
    selectedStyle,
    selectedGarment,
    selectedOBStage,
    isModifyMode,
    rowDataChanges,
    originalRowData,
    activeRowId,
    updateRow,
    activateAddMode,
    deactivateAddMode,
    initializeSelect2Filters,
    setActiveRow,
    calculatePOTValue,
    calculateTotalSMV,
    calculateTargetCost,
    updateFilterSectionCalculations,
    updateAllPOTValues,
    updateFooterTotals
};
