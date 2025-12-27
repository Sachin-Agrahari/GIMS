const API_BASE_URL = "OperationBreak.aspx";

class OperationBreakdownAPIService {

    // ==================================================
    // MAIN DATA LOADING APIs
    // ==================================================

    /**
     * Load all buyers
     * @param {string} type - Type parameter (e.g., "BUYER")
     * @param {string} compCode - Company code
     * @returns {Promise} Promise with buyers data
     */
    static loadBuyers(type = "BUYER", compCode = "") {
        return $.ajax({
            type: "GET",
            url: API_BASE_URL + "/BindBuyer",
            contentType: "application/json; charset=utf-8",
            data: {
                Type: JSON.stringify(type),
                CompCode: JSON.stringify(compCode || $("#HCompcode").val())
            },
            dataType: "json"
        });
    }

    /**
     * Load styles for a specific buyer
     * @param {string} buyerId - Buyer ID
     * @param {string} type - Type parameter
     * @param {string} compCode - Company code
     * @returns {Promise} Promise with styles data
     */
    static loadStyles(buyerId, type = "0", compCode = "") {
        return $.ajax({
            type: "GET",
            url: API_BASE_URL + "/BindStyle",
            contentType: "application/json; charset=utf-8",
            data: {
                Type: JSON.stringify(type),
                BuyerID: JSON.stringify(buyerId),
                CompCode: JSON.stringify(compCode || $("#HCompcode").val())
            },
            dataType: "json"
        });
    }

    /**
     * Load garments for a specific buyer and style
     * @param {string} buyerId - Buyer ID
     * @param {string} styleId - Style ID
     * @param {string} type - Type parameter
     * @param {string} compCode - Company code
     * @returns {Promise} Promise with garments data
     */
    static loadGarments(buyerId, styleId, type = "0", compCode = "") {
        return $.ajax({
            type: "GET",
            url: API_BASE_URL + "/BindDESCRIPTION",
            contentType: "application/json; charset=utf-8",
            data: {
                Type: JSON.stringify(type),
                BuyerID: JSON.stringify(buyerId),
                StyleID: JSON.stringify(styleId),
                CompCode: JSON.stringify(compCode || $("#HCompcode").val())
            },
            dataType: "json"
        });
    }

    /**
     * Load OB Stages
     * @param {object} params - Parameters including BuyerID, StyleID, DESC
     * @param {string} type - Type parameter
     * @param {string} compCode - Company code
     * @returns {Promise} Promise with OB stages data
     */
    static loadOBStages(params = {}, type = "1", compCode = "") {
        const defaultParams = {
            BuyerID: params.BuyerID || 0,
            StyleID: params.StyleID || 0,
            DESC: params.DESC || "",
            Type: JSON.stringify(type),
            CompCode: JSON.stringify(compCode || $("#HCompcode").val())
        };

        return $.ajax({
            type: "GET",
            url: API_BASE_URL + "/BindOBStage",
            contentType: "application/json; charset=utf-8",
            data: defaultParams,
            dataType: "json"
        });
    }

    /**
     * Load operations data
     * @param {object} filters - Filter parameters
     * @returns {Promise} Promise with operations data
     */
    static loadOperations(filters = {}) {
        const defaultFilters = {
            Type: filters.Type || 0,
            CompCode: filters.CompCode || $("#HCompcode").val() || "",
            BuyerID: filters.BuyerID || 0,
            StyleID: filters.StyleID || 0,
            DESC: filters.DESC || "",
            ObStage: filters.ObStage || ""
        };

        return $.ajax({
            type: "GET",
            url: API_BASE_URL + "/OparationBreak",
            contentType: "application/json; charset=utf-8",
            data: defaultFilters,
            dataType: "json"
        });
    }

    /**
     * Load process data
     * @returns {Promise} Promise with process data
     */
    static loadProcesses() {
        return $.ajax({
            type: "GET",
            url: API_BASE_URL + "/BindProcess",
            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json"
        });
    }

    /**
     * Load machine types
     * @param {string} compCode - Company code
     * @returns {Promise} Promise with machine types data
     */
    static loadMachineTypes(compCode = "") {
        return $.ajax({
            type: "GET",
            url: API_BASE_URL + "/BindMacType",
            contentType: "application/json; charset=utf-8",
            data: { CompCode: JSON.stringify(compCode || $("#HCompcode").val()) },
            dataType: "json"
        });
    }

    /**
     * Load attachments
     * @param {string} compCode - Company code
     * @returns {Promise} Promise with attachments data
     */
    static loadAttachments(compCode = "") {
        return $.ajax({
            type: "GET",
            url: API_BASE_URL + "/BindAttach",
            contentType: "application/json; charset=utf-8",
            data: { CompCode: JSON.stringify(compCode || $("#HCompcode").val()) },
            dataType: "json"
        });
    }

    /**
     * Load sections (parts)
     * @param {string} compCode - Company code
     * @returns {Promise} Promise with sections data
     */
    static loadSections(compCode = "") {
        return $.ajax({
            type: "GET",
            url: API_BASE_URL + "/BindSECTION",
            contentType: "application/json; charset=utf-8",
            data: { CompCode: JSON.stringify(compCode || $("#HCompcode").val()) },
            dataType: "json"
        });
    }

    /**
     * Search operations
     * @param {string} searchText - Search text
     * @param {string} compCode - Company code
     * @param {number} tasrno - TASrno
     * @param {string} type - Type parameter
     * @returns {Promise} Promise with search results
     */
    static searchOperations(searchText, compCode = "", tasrno = 1, type = 1) {
        return $.ajax({
            type: "GET",
            url: API_BASE_URL + "/Bindoperation",
            contentType: "application/json; charset=utf-8",
            data: {
                SearchText: JSON.stringify(searchText),
                CompCode: JSON.stringify(compCode || $("#HCompcode").val()),
                Tasrno: JSON.stringify(tasrno),
                Type: JSON.stringify(type)
            },
            dataType: "json"
        });
    }

    /**
     * Load print/color data
     * @param {object} params - Parameters
     * @returns {Promise} Promise with print/color data
     */
    static loadPrintColor(params = {}) {
        return $.ajax({
            type: "GET",
            url: API_BASE_URL + "/GridPrintColor",
            contentType: "application/json; charset=utf-8",
            data: {
                BuyreID: params.BuyreID || 0,
                DDLStyle: params.DDLStyle || 0,
                DDLGarment: params.DDLGarment || "",
                Compcode: params.Compcode || $("#HCompcode").val() || ""
            },
            dataType: "json"
        });
    }

    /**
     * Load process flow data
     * @param {string} tasrno - TASrno
     * @param {string} compCode - Company code
     * @returns {Promise} Promise with process flow data
     */
    static loadProcessFlow(tasrno = "", compCode = "") {
        return $.ajax({
            type: "GET",
            url: API_BASE_URL + "/ProcessFlow",
            contentType: "application/json; charset=utf-8",
            data: {
                TASrno: tasrno || "",
                CompCode: compCode || $("#HCompcode").val() || ""
            },
            dataType: "json"
        });
    }

    // ==================================================
    // SAVE/UPDATE APIs
    // ==================================================

    /**
     * Save operation breakdown data
     * @param {object} data - Data to save
     * @returns {Promise} Promise with save result
     */
    static saveOperationBreakdown(data) {
        return $.ajax({
            type: 'POST',
            url: API_BASE_URL + "/TALinePlanMaster",
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(data),
            dataType: 'json'
        });
    }

    /**
     * Insert/Edit operation
     * @param {string} operation - Operation text
     * @returns {Promise} Promise with result
     */
    static insertEditOperation(operation) {
        return $.ajax({
            type: "GET",
            url: API_BASE_URL + "/IE_Operation",
            contentType: "application/json; charset=utf-8",
            data: { Operation: JSON.stringify(operation) },
            dataType: "json"
        });
    }

    /**
     * Load TALinePlanMaster edit data
     * @param {object} params - Parameters
     * @returns {Promise} Promise with edit data
     */
    static loadTALinePlanMasterEdit(params = {}) {
        const defaultParams = {
            Type: JSON.stringify(params.Type || 0),
            CompCode: JSON.stringify(params.CompCode || $("#HCompcode").val() || ""),
            BuyerID: JSON.stringify(params.BuyerID || 0),
            StyleID: JSON.stringify(params.StyleID || 0),
            DESC: JSON.stringify(params.DESC || ""),
            ObStage: JSON.stringify(params.ObStage || "")
        };

        return $.ajax({
            type: "GET",
            url: API_BASE_URL + "/TALinePlanMasterEdit",
            contentType: "application/json; charset=utf-8",
            data: defaultParams,
            dataType: "json"
        });
    }

    /**
     * Calculate target cost
     * @param {number} total - Total value
     * @returns {Promise} Promise with target cost
     */
    static calculateTargetCost(total) {
        return $.ajax({
            type: "GET",
            url: API_BASE_URL + "/IE_TargetCost",
            contentType: "application/json; charset=utf-8",
            data: { Total: JSON.stringify(total) },
            dataType: "json"
        });
    }

    /**
     * Delete master and details
     * @param {string} tasrno - TASrno
     * @param {string} compCode - Company code
     * @returns {Promise} Promise with delete result
     */
    static deleteMasterAndDetails(tasrno, compCode) {
        return $.ajax({
            type: 'POST',
            url: API_BASE_URL + "/DeleteMasterAnddetails",
            contentType: 'application/json; charset=utf-8',
            data: JSON.stringify({
                TASrno: tasrno,
                compcode: compCode
            }),
            dataType: 'json'
        });
    }

    // ==================================================
    // UTILITY FUNCTIONS
    // ==================================================

    /**
     * Format API response to standard {value, text} format
     * @param {Array} data - Raw API data
     * @param {string} valueField - Field name for value
     * @param {string} textField - Field name for text
     * @returns {Array} Formatted data
     */
    static formatDropdownData(data, valueField = "IDVAL", textField = "VALUES") {
        if (!data || !Array.isArray(data)) return [];

        return data.map(item => ({
            value: item[valueField] || item.value || "",
            text: item[textField] || item.text || ""
        }));
    }

    /**
     * Check session
     * @returns {Promise} Promise with session status
     */
    static checkSession() {
        return $.ajax({
            type: "GET",
            url: API_BASE_URL + "/Session_Expired",
            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            async: false
        });
    }

    // ==================================================
    // ADDITIONAL APIs FROM EXISTING CODE
    // ==================================================

    /**
     * Load sections data (same as loadSections but with different name for backward compatibility)
     */
    static bindSections(compCode = "") {
        return this.loadSections(compCode);
    }

    /**
     * Fetch external operation data from VGEMS API
     * @param {string} searchText - Search text
     * @param {number} deptId - Department ID
     * @param {string} opId - Operation ID
     * @returns {Promise} Promise with operation data
     */
    static fetchExternalOperations(searchText, deptId = 5, opId = "") {
        const externalApiUrl = "http://192.168.41.19:93/Api/Operation/GetOperation";
        // Alternative URL: "http://192.168.41.148/Vgems_WebApi//Api/Operation/GetOperation"

        return $.ajax({
            type: "GET",
            url: externalApiUrl,
            data: {
                OperationName: searchText,
                DeptID: deptId,
                opid: opId || $("#HOPID").val() || ""
            },
            dataType: "json"
        });
    }
}

// Make it available globally
window.OperationBreakdownAPI = OperationBreakdownAPIService;s