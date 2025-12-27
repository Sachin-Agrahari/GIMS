import {
    GetExportInvStyle, GetGRNDetail, GetBillItemTypes, GetEditedRecvNo, GetBuyer, GetCINo, GetStyleNo, GetGenerateGrnNo, GetExportInvNo, GetBillReceivingNo
    , GetBillReceivingDetail, awbPostApi, postBillRecevingData, GetReceivingParty, GetBillType, GetKeyNo, GetReceive_BillDetailAWB
} from "/Bundle_JS/GlobalApi/Bill_Receiving_API/allBillReceivingApi.js";
import { GetPremise } from "../../GlobalApi/PremiseApi/Get_Premise.js";
import { APIURL } from "/Bundle_JS/Helper/helper.js";
import { globalModal } from "/Bundle_JS/utils/modalFunction.js";
const { IgCombo } = await import("/Bundle_JS/utils/igcombo/igcombo.js")



// selecting Dom nodes


let newBillBtn = document.getElementById("newBill")
let openEditBillBtn = document.getElementById("openEditRecvNo")
let billTypeDrown = document.getElementById("billType")
let debitNotePartyDropDown = document.getElementById("debitNoteParty")
//let debitNoteTagForm = document.getElementById("debitNoteTagForm")
let receivingDataModal = document.getElementById("receivingDataModal")
let recvPartyDropDown = document.getElementById("partyName")
let debitAmtInput = document.getElementById("mDebitAmt")
let numberInpFields = document.querySelectorAll(".number-inp")

let selectedBillType = ""

let generatedGrnNoInp = document.getElementById("generatedGrnNo")


let debitNoteCloseBtn = document.getElementById("debitNoteCloseBtn")
let postDataBtn = document.getElementById("postDataBtn")
let addDataBtn = document.querySelector(".addingDataRowBtn")
let invoiceRadioBtn = document.querySelectorAll(".invoice-type-box input")
let awbDetailBtn = document.getElementById("awbDetailBtn")
let saveDataBtn = document.getElementById("SaveDataBtn")
let updateDataBtn = document.getElementById("UpdateDataBtn")
let closeBtn = document.querySelector(".close-btn")
let debitNoteSubmitBtn = document.querySelector(".debitNoteSubmitBtn")
let notification = document.getElementById("notification")


// for storing localDataValues

let grnDetail = []

let pageMode = "add"

let editMode = false

let allBuyer = []
let allStyles = []
let isRecvNoOpen = false
let ciGrnNoValue = ""
let rowId = ""
let invoiceType = "exportInvoice"
let ciTypeValue = ""
let vendorNameValue = ""
let allAwbEntries = []
let getDataFromModal = []
let fetchedDataFrominvApi = []
let allDebitNoteDetails = []
let selectedDnParty = ""

//let importFromDate = new Intl.DateTimeFormat('en-GB', {
//    year: 'numeric',
//    month: 'short',
//    day: 'numeric',
//}).format(new Date())
//let importToDate = new Intl.DateTimeFormat('en-GB', {
//    year: 'numeric',
//    month: 'short',
//    day: 'numeric',
//}).format(new Date())

let todayDate = new Intl.DateTimeFormat('en-GB', {
    year: 'numeric',
    month: 'short',
    day: 'numeric',
}).format(new Date())
let importCIType = ""
let importVendorValue = ""

// dropdowns for main page (receiving party, bill type)
export function gettingGenerateGrnNo(compCode, date) {
    GetGenerateGrnNo(compCode, date).then(data => {
        generatedGrnNoInp.value = data
        gettingBillReceivingDetail(compCode, data)
    })
}
function gettingBillReceivingDetail(compCode) {
    let grnNo = GetSelectedItemValuesfromDropDown("recvNo", "Grn_no", "Grn_no").join("")

    fetch(`${APIURL}/Buyer/1`)
        .then(res => res.json())
        .then(data => {
            allBuyer = data
        })

    GetBillReceivingDetail(compCode, grnNo).then(data => {
        //invoiceType = data.length > 1 ?   (data[0] ?.Imp_Exp_Flag != "E" ? "importInvoice" : "exportInvoice") : "exportInvoice"

        if (data[0] ?.TC) {
            alert("GRN No. " + grnNo + "  Voucher Already Tagged. Can't Edit ");
            $("#postDataBtn").hide();
        }

        gettingRecvParty(data[0] ?.Vendor)
        gettingBillType(data[0] ?.Bill_Type)
        gettingBillItemsType(data[0] ?.Bill_Type_Items)
        gettingSelectBillType(data[0] ?.Bill_Type)


        if (data.length > 0 && Boolean(data[0].TC)) {
            $('#recvDataGrid').jqGrid('hideCol', [""])

        } else {
            $('#recvDataGrid').jqGrid('showCol', [""])
        }

        if (data[0] ?.Imp_Exp_Flag == "I") {
            invoiceType = "importInvoice"
            $('#recvDataGrid').jqGrid('hideCol', ["ExportInvNo", "ExportInvDate"])
            $('#recvDataGrid').jqGrid('showCol', ["CIGRNNO", "CIType", "CIGRNDATE", "PINO"])
        } else {
            invoiceType = "exportInvoice"
            $('#recvDataGrid').jqGrid('showCol', ["ExportInvNo", "ExportInvDate"])
            $('#recvDataGrid').jqGrid('hideCol', ["CIGRNNO", "CIType", "CIGRNDATE", "PINO"])
        }
        getDataFromModal = data.map(el => {
            let modifiedBillDt = new Intl.DateTimeFormat("en-GB", {
                year: "numeric",
                month: "short",
                day: "numeric"
            }).format(new Date(el ?.invoice_dt))
            let modifiedCIGRNDt = new Intl.DateTimeFormat("en-GB", {
                year: "numeric",
                month: "short",
                day: "numeric"
            }).format(new Date(el ?.invoice_dt))
            let modifiedExpInvDt = new Intl.DateTimeFormat("en-GB", {
                year: "numeric",
                month: "short",
                day: "numeric"
            }).format(new Date(el ?.Exp_Inv_Date))




            return {
                BillNo: el ?.Invoice_no,
                BillDate: modifiedBillDt.replaceAll(" ", "-"),

                BillType: el ?.Bill_Type,
                Type: el ?.Bill_Type_Items,
                Remarks: el ?.Remarks,
                DebitNotePartyName: el ?.Debit_Party,
                DebitNoteInput: el ?.Dn_No,
                DebitNoteDate: el ?.Dn_Dt,
                CIType: el ?.GrnFabAccType == "F" ? "GRN_FAB" : el ?.GrnFabAccType == "A" ? "GRN_ACC" : el ?.CInGRNType == "C" ? "CI" : "",
                CIGRNNO: el ?.CINO,
                BillAmount: el ?.Bill_Amount,
                CIGRNDATE: modifiedCIGRNDt.replaceAll(" ", "-"),
                ExportInvNo: el ?.Bill_Type != 5 ? el ?.Exp_Inv_no : "",
                ExportInvDate: el ?.Bill_Type != 5 ? modifiedExpInvDt.replaceAll(" ", "-") : "",

                ReportNo: el ?.Bill_Type == 5 ? el ?.Exp_Inv_no : "",
                ReportDate: el ?.Bill_Type == 5 ? modifiedExpInvDt.replaceAll(" ", "-") : "",

                Premises: el ?.Premises,
                KeyNo: el ?.Key_Number,
                StyleNo: el ?.Style,
                StyleId: el ?.Style,
                BuyerId: allBuyer.filter(ele => ele.DataID == el ?.Buyer)[0] ?.DataID,
                Buyer: allBuyer.filter(ele => ele.DataID == el ?.Buyer)[0] ?.NAME,
                TC: el.TC

            }
        })

        console.log(getDataFromModal);

        $('#recvDataGrid').jqGrid('clearGridData')
            .jqGrid('setGridParam', { data: getDataFromModal })
            .trigger('reloadGrid')

        let sumBillAmt = $('#recvDataGrid').jqGrid("getCol", "BillAmount", false, "sum");

        $('#recvDataGrid').jqGrid("footerData", "set", {
            BillNo: "Total:",
            BillAmount: sumBillAmt.toFixed(2),
        });

    }).then(() => {
        setTimeout(function () {
            ScreenSetup();
        }, 500)

    }).catch(err => console.log(err))

    GetReceive_BillDetailAWB(compCode, grnNo).then(data => {
        allAwbEntries = data.map(el => {
            return {
                AWB_No: el ?.AWB_No,
                AWB_Dt: el ?.AWB_Dt.replaceAll(" ", "-")
            }
        })
    })

    allAwbEntries.length > 0 ?
        allAwbEntries.map((awbEntry, i) => {
            console.log(awbEntry)
            $('#awb_detail_table').jqGrid('setRowData', i + 1, { awbDate: awbEntry.AWB_Dt, awbNo: awbEntry.AWB_No })
        }) : ""


}

function gettingRecvNumber(compCode, userName) {
    let selectedValues = GetSelectedItemValuesfromDropDown("recvNo", "Grn_no", "Grn_no")
    GetEditedRecvNo(compCode, userName)
        .then(data => {
            let options = {
                valueKey: "Grn_no",
                textKey: "Grn_no",
                placeHolder: "GRN NO.",
                autoComplete: false,
                SelectedValue: selectedValues,
                height: 40
            }
            IgCombo("recvNo", data, options, () => {

                gettingBillReceivingDetail(compCode)
            })

        })




}
function gettingRecvParty(partyId) {


    let selectedValues = GetSelectedItemValuesfromDropDown("partyName", "Id", "NAME")
    GetReceivingParty().then(data => {
        let options = {
            valueKey: "Id",
            textKey: "NAME",
            placeHolder: "Buyer",
            autoComplete: false,
            SelectedValue: partyId || selectedValues,
            height: 40
        }
        IgCombo("partyName", data, options, () => {
        })
    })
}
function gettingBillType(billTypeId) {
    let selectedValues = GetSelectedItemValuesfromDropDown("billType", "ID", "Bill_Type1")
    GetBillType().then(data => {
        let options = {
            valueKey: "ID",
            textKey: "Bill_Type1",
            placeHolder: "Bill Type",
            autoComplete: false,
            SelectedValue: billTypeId || selectedValues,
            dropDownWidth: 260,
            height: 40

        }
        IgCombo("billType", data, options, () => gettingSelectBillType())
    })

    if (selectedValues.length > 0) {
        gettingSelectBillType()
    }





}

function gettingSelectBillType(billItemTypeId) {
    let selectedValue = GetSelectedItemfromDropDown("billType", "ID", "Bill_Type1").join("").replaceAll(",", "")
    if (!selectedValue) {
        $('#recvDataGrid').jqGrid('showCol', ["ExportInvNo", "ExportInvDate"])
        awbDetailBtn.classList.add("d-none")
        return
    }

    selectedBillType = selectedValue
    ScreenSetup();

}


function ScreenSetup() {
    let billItemTypeId = GetSelectedItemValuesfromDropDown("billType", "ID", "Bill_Type1").join("").replaceAll(",", "")
    let selectedValue = GetSelectedItemfromDropDown("billType", "ID", "Bill_Type1").join("").replaceAll(",", "")
    console.log(billItemTypeId, selectedValue);
    if (billItemTypeId == 10 || billItemTypeId == 25 || selectedValue === "COURIER CHARGES" || selectedValue === "DUTY CHARGE") {
        awbDetailBtn.classList.remove("d-none")
        $("#billItemTypeContainer").hide()
        $(".report").addClass("d-none")
    }
    else {
        awbDetailBtn.classList.add("d-none")
    }

    if (billItemTypeId == 5 || selectedValue === "TESTING CHARGES") {
        $('#recvDataGrid').jqGrid('showCol', ["Type", "ReportNo", "ReportDate"])
        $("#billItemTypeContainer").show()
        $(".report").removeClass("d-none")
        $(".expInvN").hide()
        $(".expInvDt").hide()

        $('.ciType').hide()
        $('.vendor').hide()
        $('.fromDt').hide()
        $('.toDt').hide()
        $('.cgrNo').hide()
        $('.cgrnDt').hide()
        $('.piN').hide()

        $('#recvDataGrid').jqGrid('hideCol', ["ExportInvNo", "ExportInvDate"])
    }
    else {
        console.log(billItemTypeId)

        if (invoiceType == "exportInvoice") {
            $('#recvDataGrid').jqGrid('showCol', ["ExportInvNo", "ExportInvDate"])
        }
        $('#recvDataGrid').jqGrid('hideCol', ["Type", "ReportNo", "ReportDate"])
        $("#billItemTypeContainer").hide()
        $(".report").addClass("d-none")
        $(".expInvN").removeClass("d-none")

        if (invoiceType == "exportInvoice") {
            $('.expInvN').show()
            $('.expInvDt').show()
            $('.ciType').hide()
            $('.vendor').hide()
            $('.fromDt').hide()
            $('.toDt').hide()
            $('.cgrNo').hide()
            $('.cgrnDt').hide()
            $('.piN').hide()
        }

        if (invoiceType == "importInvoice") {
            $('.expInvN').hide()
            $('.expInvDt').hide()
            $('.ciType').show()
            $('.vendor').show()
            $('.fromDt').show()
            $('.toDt').show()
            $('.cgrNo').show()
            $('.cgrnDt').show()
            $('.piN').show()
            //$('#fromDateLabel').text(importFromDate.replaceAll(" ", "-"))
            //$('#toDateLabel').text(importToDate.replaceAll(" ", "-"))
            //$('#fromDate').val(importFromDate.replaceAll(" ", "-"))
            //$('#toDate').val(importToDate.replaceAll(" ", "-"))
        }

    }
}

function gettingBillItemsType(billTypeItemsId) {
    let selectedValues = GetSelectedItemValuesfromDropDown("billItemType", "ID", "Bill_type_Items1")
    GetBillItemTypes().then(data => {
        let options = {
            valueKey: "ID",
            textKey: "Bill_type_Items1",
            placeHolder: "Bill Type Items",
            autoComplete: false,
            SelectedValue: billTypeItemsId || selectedValues,
            dropDownWidth: 260,
            height: 40

        }
        IgCombo("billItemType", data, options)
    })

}

function awbDetailHtmlGenerator() {
    let html = `
   <table class="table table-bordered" id="awb_detail_table">
   </table>
   <div class="d-flex justify-content-end my-2">
     <button class="modalDataSaveBtn" type="button" onclick="handleAwbDetails()">Save Details</button>
   </div>
   `
    return html
}
function awbGridGenerator(gridId) {
    $(`#${gridId}`).jqGrid({
        datatype: "local",
        data: Array.from({ length: 100 }, () => {
            return {
                awbNo: "",
                awbDate: ""
            }
        }),
        editurl: 'clientArray',
        colModel: [
            {
                label: "AWB No.",
                name: "awbNo",
                width: 255,
                resizable: false,
                formatter: (cellvalue, options, rowObject) => {

                    return `<div class="p-0"><input type="text" value="${cellvalue}" id="awbInp-${options.rowId}"  class=" p-0 w-100 border-0" onblur="handleDuplicateAwbNum(${options.rowId}, event)" onchange="handleAwbDetailsInput(${options.rowId}, 'awbNo', event)" ></div>`
                },

            },
            {
                label: 'AWB Date', name: 'awbDate', resizable: false, formatter: (cellvalue, options, rowObject) => {
                    return `<div class="p-0"><input type="text" value="${cellvalue}" class="p-0 border-0 text-center awbDate" id="awbDt-${options.rowId}" onchange="handleAwbDetailsInput(${options.rowId}, 'awbDate', event)"></div>`
                }
            },

        ],
        width: 430,
        height: 400,
        rowNum: 500,
        sortable: false,
        shrinkToFit: false,

    });
}


// section for export invoice
function gettingExportInvNo(selectedInv) {
    GetExportInvNo().then(data => {
        let options = {
            valueKey: "InvNo",
            textKey: "InvNo",
            placeHolder: "Exp. No.",
            autoComplete: false,
            SelectedValue: selectedInv || "",
            dropDownWidth: 260,
            dropDownHeight: 100,
            height: 40

        }
        IgCombo("mExportInvNo", data, options, () => gettingExportInvStyle())
        $("mExportInvNo").trigger("change")
        return data
    }).then(() => {
        gettingExportInvStyle(selectedInv)
    })

}
function gettingExportInvStyle(invNo) {
    let selectedValues = GetSelectedItemfromDropDown("mExportInvNo", "InvNo", "InvNo").join("")
    if (!selectedValues) return
    GetExportInvStyle(invNo || selectedValues)
        .then(exportInvStyleData => {
            return exportInvStyleData
        }).then(data => {
            if (!data.length || data == undefined) return
            if (fetchedDataFrominvApi[0] ?.ExportInvNo == selectedValues) {
                return
            } else {
                fetchedDataFrominvApi = []
                fetchedDataFrominvApi.push(...data)
            }


            return data
        }).then((data) => {
            console.log(data, invNo, "chaininv")

            let existedDate = fetchedDataFrominvApi[0] ?.ExportInvDate ?.split("/").reverse().join("-")
            let newFormedInvDt = new Intl.DateTimeFormat("en-GB", {
                year: 'numeric',
                month: 'short',
                day: 'numeric',
            }).format(new Date((fetchedDataFrominvApi[0] ?.Inv_Dt ?.split("T")[0] || existedDate)))

            gettingBuyer(fetchedDataFrominvApi[0] ?.BuyerID || fetchedDataFrominvApi[0] ?.BuyerId || fetchedDataFrominvApi[0] ?.Buyer)
            gettingStyleNo(fetchedDataFrominvApi[0] ?.StyleId || fetchedDataFrominvApi[0] ?.StyleID || fetchedDataFrominvApi[0] ?.Style, fetchedDataFrominvApi[0] ?.BuyerID || fetchedDataFrominvApi[0] ?.BuyerId || fetchedDataFrominvApi[0] ?.Buyer)
            gettingKeyNo(fetchedDataFrominvApi[0] ?.StyleId || fetchedDataFrominvApi[0] ?.StyleID || fetchedDataFrominvApi[0] ?.Style)

            $("#mMerchantName").val(fetchedDataFrominvApi[0] ?.Merchant || fetchedDataFrominvApi[0] ?.User || fetchedDataFrominvApi[0] ?.MerchantName)
            $("#mExportInvDate").val(newFormedInvDt.replaceAll(" ", "-"))
        }

        )

}

// section for import invoice
function gettingVendorName() {
    let selectedValues = GetSelectedItemValuesfromDropDown("vendorName", "Id", "NAME").join("")
    GetReceivingParty().then(data => {
        // console.log(data)
        let options = {
            valueKey: "Id",
            textKey: "NAME",
            placeHolder: "Vendor",
            autoComplete: false,
            SelectedValue: selectedValues,
            dropDownWidth: 260,
            dropDownHeight: 100,
            height: 40

        }
        IgCombo("vendorName", data, options, () => {
            importVendorValue = GetSelectedItemValuesfromDropDown("vendorName", "Id", "NAME").join("")
            vendorNameValue = GetSelectedItemfromDropDown("vendorName", "Id", "NAME").join("")
            if (importCIType == undefined || importCIType == "" || importCIType == "CI") return
            gettingCIorGrnNo()
        })
    })



}
function gettingCiType(ciTypeRowValue) {
    const CITypeData = [
        {
            label: "CI No.",
            value: "CI"
        },
        {
            label: "GRN No.(ACC)",
            value: "GRN_ACC"
        },
        {
            label: "GRN No.(FAB)",
            value: "GRN_FAB"
        }
    ]

    let options = {
        textKey: "label",
        valueKey: "value",
        placeHolder: "CI TYPE",
        autoComplete: false,
        SelectedValue: ciTypeRowValue || "",
        height: 40
    }
    IgCombo("mCIType", CITypeData, options, () => {

        importCIType = GetSelectedItemValuesfromDropDown("mCIType", "value", "label") ?.join("") ?.replaceAll(",", "");
        ciTypeValue = GetSelectedItemfromDropDown("mCIType", "value", "label") ?.join("") ?.replaceAll(",", "");
        gettingCIorGrnNo()

    })


    if (ciTypeRowValue !== undefined) {
        editMode = true
        importCIType = ciTypeRowValue
        //  gettingCIorGrnNo(ciTypeRowValue)

    }
}
function gettingCIorGrnNo(CIGRNno) {
    let formattedFromDate = $("#fromDate").val()
    let formattedToDate = $("#toDate").val()

    GetCINo(importCIType == "CI" ? 0 : importVendorValue, importCIType, formattedFromDate, formattedToDate, CIGRNno)
        .then(data => {
            let uniqueCiData = uniqueDataExtractor(data, "CINo")
            if (!data.length) return
            let options = {
                textKey: "CINo",
                valueKey: "CINo",
                placeHolder: "CINo",
                autoComplete: false,
                SelectedValue: fetchedDataFrominvApi[0] ?.CIGRNNO || "",
                height: 40
            }
            IgCombo("mCIGRNNO", uniqueCiData, options, () => {
                ciGrnNoValue = GetSelectedItemValuesfromDropDown("mCIGRNNO", "CINo", "CINo").join("").replaceAll(",", "") ? GetSelectedItemValuesfromDropDown("mCIGRNNO", "CINo", "CINo").join("").replaceAll(",", "") : ciGrnNoValue
                gettingGrnDetail((GetSelectedItemValuesfromDropDown("mCIGRNNO", "CINo", "CINo").join("").replaceAll(",", "") || fetchedDataFrominvApi[0] ?.CIGRNNO))
            })
        })



    //dropDownCombo("mCIGRNNO", {
    //    url: `${APIURL}/Receive_Bill/GetCI_GRN?vendor=${importCIType == "CI" ? 0 : importVendorValue}&ItemType=${importCIType}&FromDate=${formattedFromDate}&ToDate=${formattedToDate}`,
    //    valueKey: "CINo",
    //    textKey: "CINo",
    //    dropDownHeight: 300,
    //    dropDownWidth: 370,
    //    autoComplete: false,
    //    loadInitiallyCallback: true,
    //    resultListOverFlow: true,
    //    displayedValue: (fetchedDataFrominvApi[0] ?.CIGRNNO || "")
    //}, (id, value) => {
    //    ciGrnNoValue = id ? id : ciGrnNoValue
    //    gettingGrnDetail((id || fetchedDataFrominvApi[0] ?.CIGRNNO))
    //})
}
function gettingGrnDetail(value) {

    //let existEle = false
    let itemType = fetchedDataFrominvApi[0] ?.CIItemType || ""
   GetGRNDetail((itemType || importCIType), value).then(grnDetailData => {


        //if (grnDetailData.every(grnDetail => grnDetail.CiNo == fetchedDataFrominvApi[0] ?.CIGRNNO)) {
        //    gettingBuyer(fetchedDataFrominvApi[0] ?.BuyerId)
        //    existEle = true
        //    return
        //}
        //if (existEle) return

        let formatCiDate = grnDetailData[0] ?.CiDt ?.split("T")[0].split("-").reverse().join(",").replaceAll(",", "/")
        let newFormatCiDate = grnDetailData[0] ?.CiDt ?.split("T")[0]

      newFormatCiDate !== undefined && (
            newFormatCiDate = new Intl.DateTimeFormat("en-GB", {
                year: 'numeric',
                month: 'short',
                day: 'numeric',
            }).format(new Date(newFormatCiDate))

        )

        if (!editMode) {
            fetchedDataFrominvApi = []
            fetchedDataFrominvApi.push(...grnDetailData)
        }


        gettingBuyer(!editMode ? fetchedDataFrominvApi[0] ?.Buyer : fetchedDataFrominvApi[0] ?.BuyerId)
        gettingStyleNo(!editMode ? fetchedDataFrominvApi[0] ?.Style : fetchedDataFrominvApi[0] ?.StyleId , !editMode ? fetchedDataFrominvApi[0] ?.Buyer : fetchedDataFrominvApi[0] ?.BuyerId )
        gettingKeyNo(!editMode ? fetchedDataFrominvApi[0] ?.Style : fetchedDataFrominvApi[0] ?.StyleId )



        $("#mPINO").val(fetchedDataFrominvApi[0] ?.PINO)
        // $("#mCIGRNDATE").val(newFormatedDt.replace(" ", "-"))

        $("#mCIGRNDATE").val(newFormatCiDate ?.replaceAll(" ", "-") || formatCiDate)
        $("#mMerchantName").val(fetchedDataFrominvApi[0] ?.Merchant || fetchedDataFrominvApi[0] ?.User || fetchedDataFrominvApi[0] ?.MerchantName)

    })
}

// function common for export and import 
function billDetailGridTable() {
    $("#recvDataGrid").jqGrid({
        datatype: "local",
        data: getDataFromModal,
        editurl: 'clientArray',
        colModel: [
            {
                label: "",
                name: "",
                index: "actions",
                width: 70,
                formatter: (cellvalue, options, rowObject) => {
                    // console.log(rowObject)
                    return `<div class="actionBox"><img class="rowEditBtn " src="/images/assets/edit.png" alt="edit" title="Edit row" onclick="handleEditRow(${options.rowId})"/><img class="rowEditBtn" src="/images/assets/delete.png" alt="edit" title="Delete row   " onclick="handleDeleteRow(${options.rowId})"/> </div>`
                },
            },
            { label: 'Bill No.', name: 'BillNo', index: "BillNo", align: "end", resizable: false },
            { label: 'Bill Date', name: 'BillDate', index: 'BillDate', resizable: false, width: 90, },
            { label: 'CIType', name: 'CIType', index: 'CIType', hidden: true, resizable: false, width: 80 },
            { label: 'CIItemType', name: 'CIItemType', index: 'CIItemType', hidden: true, resizable: false, width: 80 },
            { label: 'Bill Amount', name: 'BillAmount', index: 'BillAmount', align: "end", resizable: false, formatter: "number" },
            { label: 'Debit Amt.', name: 'DebitAmount', index: 'DebitAmount', align: "end", resizable: false, formatter: "number" },
            { label: "CI/GRN NO.", name: "CIGRNNO", index: "CIGRNNO", hidden: true, resizable: false },
            { label: "CI/GRN Date", name: "CIGRNDATE", index: "CIGRNDATE", hidden: true, width: 100, },
            { label: "PINO.", name: "PINO", index: "PINO", hidden: true, resizable: false },
            { label: "Type", name: "Type", index: "Type", resizable: false, hidden: true },
            { label: 'Export Inv No.', name: 'ExportInvNo', index: 'ExportInvNo', align: "end", resizable: false },
            { label: 'Export Inv Date', name: 'ExportInvDate', index: 'ExportInvDate', resizable: false, },
            { label: 'Report No.', name: 'ReportNo', index: 'ReportNo', align: "end", resizable: false, hidden: true },
            { label: 'Report Date', name: 'ReportDate', index: 'ReportDate', resizable: false, hidden: true },
            { label: 'Premises', name: 'Premises', index: 'Premises', resizable: false, width: 80 },
            { label: 'Buyer', name: 'Buyer', index: 'Buyer', resizable: false, width: 190 },
            { label: 'Style No.', name: 'StyleNo', index: 'StyleNo', resizable: false, width: 150 },
            { label: 'Key No.', name: 'KeyNo', index: 'KeyNo', align: "end", resizable: false, width: 100 },
            { label: 'Merchant Name', name: 'MerchantName', index: 'MerchantName', resizable: false },
            { label: 'Remarks', name: 'Remarks', index: 'Remarks', resizable: false },
            { label: 'BuyerId', name: 'BuyerId', index: 'BuyerId', resizable: false, hidden: true },
            { label: 'StyleId', name: 'StyleId', index: 'StyleId', resizable: false, hidden: true },
            { label: 'DebitNotePartyId', name: 'DebitNotePartyId', index: 'DebitNotePartyId', resizable: false, hidden: true },
            { label: 'DebitNotePartyName', name: 'DebitNotePartyName', index: 'DebitNotePartyName', resizable: false, hidden: true },
            { label: 'DebitNoteInput', name: 'DebitNoteInput', index: 'DebitNoteInput', resizable: false, hidden: true },
            { label: 'DebitNoteDate', name: 'DebitNoteDate', index: 'DebitNoteDate', resizable: false, hidden: true },
            { label: 'VendorId', name: 'VendorId', index: 'VendorId', resizable: false, hidden: true },
            { label: 'BillType', name: 'BillType', index: 'BillType', resizable: false, hidden: true },
            { label: 'BillTypeItem', name: 'BillTypeItem', index: 'BillTypeItem', resizable: false, hidden: true },
            { label: 'TC', name: 'TC', index: 'TC', resizable: false, hidden: true },
        ],
        width: "auto",
        height: 350,
        rowNum: 30,
        footerrow: true,
        userDataOnFooter: false,
        shrinkToFit: false,
        pager: "#recvDataGridPager"
    });
}
function populateModalInputFields() {

    if (getDataFromModal.length > 0 && !rowId) {
        $("#mBillNo").val(getDataFromModal[0].BillNo)
        $("#mBillDate").val(getDataFromModal[0].BillDate)
        $("#mBillNo").prop("disabled", true)
        $("#mBillDate").prop("disabled", true)
    } else {
        $("#mBillDate").prop("disabled", false)
        $("#mBillNo").prop("disabled", false)

    }

    if (getDataFromModal.length > 0 && rowId != 1) {
        $("#mBillDate").prop("disabled", true)
        $("#mBillNo").prop("disabled", true)
    } else {
        $("#mBillDate").prop("disabled", false)
        $("#mBillNo").prop("disabled", false)
    }


    if (!fetchedDataFrominvApi.length || fetchedDataFrominvApi == undefined) return
    let fetchedData = fetchedDataFrominvApi[0] || []
    let formatCiDate = fetchedData ?.CiDt ?.split("T")[0].split("-").reverse().join(",").replaceAll(",", "/")
        
    
    $("#mBillNo").val(fetchedData ?.BillNo || "")
    $("#mBillDate").val(fetchedData ?.BillDate || "")
    $("#mBillAmt").val(fetchedData ?.BillAmount || "")
    $("#mDebitAmt").val(fetchedData ?.DebitAmount || "")
    $("#mExportInvDate").val(fetchedData ?.ExportInvDate || "")
    $("#mRemarks").val(fetchedData ?.Remarks || "")
    $("#mPINO").val(fetchedData ?.PINO)

    //$("#mPremises").val(fetchedData ?.Premises)

    $("#mPremises").igCombo('value', fetchedData ?.Premises)

    $("#mCIGRNDATE").val(fetchedData ?.CIGRNDATE || formatCiDate)
    $("#mMerchantName").val(fetchedData ?.Merchant || fetchedData ?.User || fetchedData ?.MerchantName)
    $("#debitNoteDate").val(fetchedData ?.DebitNoteDate || "")
    $("#debitNoteInput").val(fetchedData ?.DebitNoteInput || "")


    selectedDnParty = fetchedData.DebitNotePartyId.replaceAll(",", "")

}
function gettingBuyer(buyerId, buyerNameValue) {
    GetBuyer()
        .then(data => {
            if (!data.length) return
            let options = {
                textKey: "DataValue",
                valueKey: "DataID",
                placeHolder: "Buyer",
                autoComplete: false,
                SelectedValue: buyerId,
                height: 40
            }
            IgCombo("mBuyer", data, options, () => {
                gettingStyleNo()
            })
        })
}
function gettingStyleNo(styleId, buyerId) {

    let SelectedbuyerId = GetSelectedItemValuesfromDropDown("mBuyer", "DataID", "DataValue").join("").replaceAll(",", "")

    GetStyleNo(SelectedbuyerId || buyerId).then(data => {
        let selectedVal = data[0] ?.["DataID"] != undefined ? data[0] ?.["DataID"] : "" 
        let options = {
            valueKey: "DataID",
            textKey: "DataValue",
            placeHolder: "Style No.",
            autoComplete: false,
            SelectedValue: styleId || selectedVal,
            dropDownWidth: 260,
            dropDownHeight: 100,
            height: 40
        }
        IgCombo("mStyleNo", data, options, () => {
            gettingKeyNo()
        })
    })
}

function gettingKeyNo(styleId) {
    let selectedStyleId = GetSelectedItemValuesfromDropDown("mStyleNo", "DataID", "DataValue").join("").replaceAll(",", "")

    GetKeyNo(selectedStyleId || styleId).then(data => {

        let selectedVal = data[0] ?.["DataID"] != undefined ? data[0] ?.["DataID"] : "" 
        let options = {
            valueKey: "DataID",
            textKey: "DataValue",
            placeHolder: "Key No.",
            autoComplete: false,
            SelectedValue: selectedVal || "",
            dropDownWidth: 260,
            dropDownHeight: 100,
            height: 40
        }
        IgCombo("mKeyNo", data, options)
    })
}

function gettingPremises(value) {
    let selectedValues = GetSelectedItemValuesfromDropDown("mPremises", "N_CompCode", "N_CompCode").join("")
    GetPremise().then(data => {
        // console.log(data)
        let options = {
            valueKey: "N_CompCode",
            textKey: "N_CompCode",
            placeHolder: "Premises",
            autoComplete: false,
            SelectedValue: selectedValues,
            dropDownWidth: 260,
            dropDownHeight: 100,
            height: 40

        }
        IgCombo("mPremises", data, options)
    })
}
function gettingDebitNoteDetails(e) {
    if (!e.target.value || e.target.value == "0") return
    $("#debitNoteContainer").show()
    $("#debitNoteDate").val(todayDate)


    GetReceivingParty().then(data => {
        let options = {
            valueKey: "Id",
            textKey: "NAME",
            placeHolder: "Buyer",
            autoComplete: false,
            SelectedValue: selectedDnParty,
            height: 40
        }
        IgCombo("debitNoteParty", data, options)
    })
    datePickerBinder("#debitNoteDate")
}
function submitDebitNoteDetails(e) {
    e.preventDefault()
    if (!$("#debitNoteInput").val()) {
        alert("Please Enter Debit Note Date")
        return false
    }

    selectedDnParty = GetSelectedItemValuesfromDropDown("debitNoteParty", "Id", "NAME")

    //let debitNoteSelected = $("#debitNoteParty-select-list").val()
    let debitNoteInp = $("#debitNoteInput").val()
    let debitNoteDate = $("#debitNoteDate").val()

    // console.log(debitNoteSelected, debitNoteInp, debitNoteDate)

    /*  let formDataValues = {}
      let debitNoteFormData = new FormData(debitNoteTagForm, debitNoteSubmitBtn)
      for (const [key, value] of debitNoteFormData) {
          formDataValues[key] = value
      }
  
      if (allDebitNoteDetails.length < 1) {
          allDebitNoteDetails.push(formDataValues)
      } else {
          let allExpoNo = allDebitNoteDetails.map(el => el.ExportInvNo)
          if (!(allExpoNo.includes(inputValueGetter("mExportInvNo")))) {
              allDebitNoteDetails.push(formDataValues)
          } else {
              Object.assign(allExpoNo, formDataValues)
          }
      }
  */
    $("#debitNoteContainer").hide()
}

// page actions
function handleEditRow(selectedRowId) {
    rowId = selectedRowId

    let rowData = jQuery('#recvDataGrid').getRowData(selectedRowId);
    $('#billDetailInput').show(300, "linear")
    $('#SaveDataBtn').hide()
    $('#UpdateDataBtn').show()

    fetchedDataFrominvApi = []
    ScreenSetup();
    //if (invoiceType == "exportInvoice") {
    //    $('.expInvN').show()
    //    $('.expInvDt').show()
    //    $('.ciType').hide()
    //    $('.vendor').hide()
    //    $('.fromDt').hide()
    //    $('.toDt').hide()
    //    $('.cgrNo').hide()
    //    $('.cgrnDt').hide()
    //    $('.piN').hide()
    //}

    //if (invoiceType == "importInvoice") {
    //    $('.expInvN').hide()
    //    $('.expInvDt').hide()
    //    $('.ciType').show()
    //    $('.vendor').show()
    //    $('.fromDt').show()
    //    $('.toDt').show()
    //    $('.cgrNo').show()
    //    $('.cgrnDt').show()
    //    $('.piN').show()
    //    //$('#fromDateLabel').text(importFromDate.replaceAll(" ", "-"))
    //    //$('#toDateLabel').text(importToDate.replaceAll(" ", "-"))
    //    //$('#fromDate').val(importFromDate.replaceAll(" ", "-"))
    //    //$('#toDate').val(importToDate.replaceAll(" ", "-"))
    //}



    let newDataPassProm = new Promise((resolve, reject) => {
        resolve(fetchedDataFrominvApi.push(rowData))
    })


    newDataPassProm
        .then(() => {
            if (fetchedDataFrominvApi[0] ?.CIType) {
                gettingCiType(fetchedDataFrominvApi[0] ?.CIItemType)

                gettingCIorGrnNo(pageMode == "edit" ? $(`#recvDataGrid`).jqGrid("getCell", rowId, "CIGRNNO") : "")

                if (editMode) {
                    ciGrnNoValue = ciGrnNoValue,
                        gettingGrnDetail(fetchedDataFrominvApi[0] ?.CIGRNNO)
                }

                gettingVendorName()
            }
            if (fetchedDataFrominvApi[0] ?.ExportInvNo) {
                gettingExportInvNo(fetchedDataFrominvApi[0] ?.ExportInvNo)
            }
        })
        .then(() => populateModalInputFields())




}
function handleDeleteRow(delRowId) {

    getDataFromModal = getDataFromModal.filter((el, idx) => {
        return (Number(idx) + 1 !== delRowId)
    })

    $('#recvDataGrid').jqGrid('delRowData', delRowId)
    let sumBillAmt = $('#recvDataGrid').jqGrid("getCol", "BillAmount", false, "sum");
    $('#recvDataGrid').jqGrid("footerData", "set", {
        BillNo: "Total:",
        BillAmount: sumBillAmt.toFixed(2),
    });


    if (getDataFromModal.length <= 1 && pageMode != "edit") {
        getDataFromModal = []
        $("#billType").prop("disabled", false)
        $("#billItemType").prop("disabled", false)
        $("#search-container-billType .search-bar_actions button").prop("disabled", false)
        $("#search-container-billItemType .search-bar_actions button").prop("disabled", false)

    }

}
function handleAwbDetailsInput(rowId, cellName, eventvalue, ) {

    //if (isNaN(eventvalue.target.value) && cellName !== "awbDate") {
    //    alert("Please enter valid number")
    //    eventvalue.target.value = ""
    //    return
    //}



    // $("#awb_detail_table").jqGrid("setCell", rowId, cellName, eventvalue.target.value)
}
function handleAwbDetails() {


    let grnNo = $("#generatedGrnNo").val()
    let grnDt = $("#recvDate").val()
    let compCode = $("#hdCompCode").val();

    var awbInputData = new Array();
    var idDetails = $("#awb_detail_table").getDataIDs();
    var Arrindex = 0;

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var awbNum = $(`#awbInp-${CurrRow}`).val();
        var awbDt = $(`#awbDt-${CurrRow}`).val();
        if (awbNum != "" && awbDt != "") {
            awbInputData[Arrindex] = {
                "ID": Arrindex,
                "Grn_no": grnNo,
                "Grn_DT": grnDt,
                "CompCode": compCode,
                "AWB_No": awbNum,
                "AWB_Dt": awbDt
            }

            $(`#awbInp-${CurrRow}`).val()
            Arrindex += 1;

        }


    }


    $(receivingDataModal).dialog("close")
    allAwbEntries = awbInputData

    //receivingDataModal.dialog("close");


}


function handleDuplicateAwbNum(Curr_rowId, event) {
    let currRowAwbNum = $("#awb_detail_table").jqGrid('getRowData', rowId)
    let awbGridData = $("#awb_detail_table").getGridParam('data');

    var idDetails = jQuery("#awb_detail_table").getDataIDs();


    idDetails.forEach((el, index) => {


        var rowId = idDetails[index];

        var awbNo = $(`#awbInp-${Curr_rowId}`).val();
        var CurrawbNo = $(`#awbInp-${rowId}`).val();

        if (rowId != Curr_rowId && awbNo == CurrawbNo && awbNo != "") {
            alert("Duplicate AWB no. Not Allowed")
            $(`#awbInp-${Curr_rowId}`).val("")
            $(`#awbDt-${Curr_rowId}`).val("")

            return
        }

        //else if (el.awbNo == event.target.value) {

        //    $(`#awbInp-${index+1}`).val("")
        //    $(`#awbDt-${index + 1}`).val("")
        //    $("#awb_detail_table").jqGrid("setCell", index + 1, "awbNo", "")
        //    $("#awb_detail_table").jqGrid("setCell", index + 1, "awbDate", "")

        //}


    })






}


// helper
function allInputFieldValues() {
    let exportInvNoValue = GetSelectedItemValuesfromDropDown("mExportInvNo", "InvNo", "InvNo").join("").replaceAll(",", "")
    let premiseValue = GetSelectedItemValuesfromDropDown("mPremises", "N_CompCode", "N_CompCode").join("").replaceAll(",", "")
    let buyerValue = GetSelectedItemfromDropDown("mBuyer", "DataID", "DataValue").join("").replaceAll(",", "")
    let buyerIdValue = GetSelectedItemValuesfromDropDown("mBuyer", "DataID", "DataValue").join("").replaceAll(",", "")
    let styleValue = GetSelectedItemfromDropDown("mStyleNo", "DataID", "DataValue").join("").replaceAll(",", "")
    let styleIdValue = GetSelectedItemValuesfromDropDown("mStyleNo", "DataID", "DataValue").join("").replaceAll(",", "")
    let keyNoValue = GetSelectedItemValuesfromDropDown("mKeyNo", "DataID", "DataValue").join("").replaceAll(",", "")
    let DebitNotePartyId = GetSelectedItemValuesfromDropDown("debitNoteParty", "Id", "NAME").join(",").replaceAll(",", "")
    let DebitNotePartyValue = GetSelectedItemfromDropDown("debitNoteParty", "Id", "NAME").join(",").replaceAll(",", "")
    let BillTypeValue = GetSelectedItemValuesfromDropDown("billType", "ID", "Bill_Type1").join("").replaceAll(",", "")
    let BillTypeText = GetSelectedItemfromDropDown("billType", "ID", "Bill_Type1").join("").replaceAll(",", "")
    let billItemTypesValue = GetSelectedItemValuesfromDropDown("billItemType", "ID", "Bill_type_Items1").join("").replaceAll(",", "")
    let billItemTypesText = GetSelectedItemfromDropDown("billItemType", "ID", "Bill_type_Items1").join("").replaceAll(",", "")
    let vendorNameValue = GetSelectedItemValuesfromDropDown("vendorName", "Id", "NAME").join("").replaceAll(",", "")
    let CIGRNNoValue = GetSelectedItemValuesfromDropDown("mCIGRNNO", "CINo", "CINo").join("").replaceAll(",", "")





    let allData = {
        BillNo: inputValueGetter("mBillNo"),
        BillDate: inputValueGetter("mBillDate"),
        CIType: ciTypeValue,
        CIGRNNO: CIGRNNoValue,//inputValueGetter("mCIGRNNO"),
        CIGRNDATE: inputValueGetter("mCIGRNDATE"),
        PINO: inputValueGetter("mPINO"),
        BillAmount: inputValueGetter("mBillAmt"),
        DebitAmount: inputValueGetter("mDebitAmt"),
        ExportInvNo: exportInvNoValue,
        ExportInvDate: inputValueGetter("mExportInvDate"),
        Premises: premiseValue,
        Buyer: buyerValue,
        StyleNo: styleValue,
        KeyNo: keyNoValue,
        MerchantName: inputValueGetter("mMerchantName"),
        Remarks: inputValueGetter("mRemarks"),
        BuyerId: buyerIdValue,
        StyleId: styleIdValue,
        DebitNotePartyId: DebitNotePartyId,
        DebitNotePartyName: DebitNotePartyValue,
        DebitNoteInput: inputValueGetter("debitNoteInput"),
        DebitNoteDate: inputValueGetter("debitNoteDate"),
        ReportNo: inputValueGetter("reportNoInp"),
        ReportDate: inputValueGetter("reportDt"),
        VendorId: Number(vendorNameValue),
        BillType: Number(BillTypeValue),
        Type: Number(billItemTypesValue),
    }

    return allData
}
function inputValueGetter(inputId) {
    return $(`#${inputId}`).val()
}
function datePickerBinder(pickerId, callBackFn) {

    $(`${pickerId}`).datepicker({
        dateFormat: 'dd-M-yy',
        maxDate: 0
    });
    $(`${pickerId}`).on("change", function (e) {

        callBackFn && callBackFn(this.value)

        if (pickerId == "#mBillDate") {
            dateValidation()
        }

    });
}

function datePickerRange() {
    // var dateFormat = 'dd/mm/yy',
    $("#fromDate").datepicker({
        dateFormat: 'dd-M-yy',
        //defaultDate: "+1w",
        changeMonth: true,
        numberOfMonths: 1
    }).datepicker("setDate", "0")
        .on("change", function () {

            //importFromDate = this.value

            $("#fromDateLabel").text(this.value)
            //  to.datepicker("option", "minDate", getDate(this));
            gettingCIorGrnNo()
        });
    $("#toDate").datepicker({
        dateFormat: 'dd-M-yy',
        //defaultDate: "+1w",
        changeMonth: true,
        numberOfMonths: 1
    }).datepicker("setDate", "0")
        .on("change", function () {
            //   importToDate = this.value
            $("#toDateLabel").text(this.value)
            //   from.datepicker("option", "maxDate", getDate(this));
            gettingCIorGrnNo()
        });

    $("#fromDateLabel").text($("#fromDate").val());
    $("#toDateLabel").text($("#toDate").val());
    //function getDate(element) {
    //    var date;
    //    try {
    //        date = $.datepicker.parseDate(dateFormat, element.value);
    //    } catch (error) {
    //        date = null;
    //    }
    //    return date;
    //}
}
function resetInputFields() {
    //importFromDate = new Intl.DateTimeFormat('en-GB', {
    //    year: 'numeric',
    //    month: 'short',
    //    day: 'numeric',
    //}).format(new Date())

    //importToDate = new Intl.DateTimeFormat('en-GB', {
    //    year: 'numeric',
    //    month: 'short',
    //    day: 'numeric',
    //}).format(new Date())
    $(`#mExportInvNo`).val("")
    $(`#mCIType`).val("")
    $(`#mCIGRNNO`).val("")
    $(`#mBillNo`).val("")
    $(`#mBillDate`).val("")
    $(`#mBillAmt`).val("")
    $(`#mDebitAmt`).val("")
    $(`#debitNoteInput`).val("")
    $(`#debitNoteDate`).val(todayDate)
    //$(`#fromDateLabel`).text(importFromDate.replaceAll(" ", "-"))
    //$(`#toDateLabel`).text(importToDate.replaceAll(" ", "-"))
    //$(`#fromDate`).val(importFromDate.replaceAll(" ", "-"))
    //$(`#toDate`).val(importToDate.replaceAll(" ", "-"))
    $(`#mRemarks`).val("")


}



$("#mBillAmt").on("input", function (e) {
    if (Number(e.target.value) > 100000000) {
        alert("Maximum Amount Limit Exceeded")
        e.target.value = ""
        return
    }
})

// validation for input
numberInpFields.forEach((numInput) => {
    numInput.onkeypress = function (e) {
        if (isNaN(this.value + "" + String.fromCharCode(e.charCode)))
            return false;
    }
})
// adding data to table
debitNoteSubmitBtn.addEventListener("click", submitDebitNoteDetails)

addDataBtn.addEventListener("click", () => {
    resetInputFields()

    //console.log(getDataFromModal)

    $('#billDetailInput').show(300, "linear")
    ScreenSetup()
    //if (invoiceType == "exportInvoice") {
    //    $('.expInvN').show()
    //    $('.expInvDt').show()
    //    $('.ciType').hide()
    //    $('.vendor').hide()
    //    $('.fromDt').hide()
    //    $('.toDt').hide()
    //    $('.cgrNo').hide()
    //    $('.cgrnDt').hide()
    //    $('.piN').hide()
    //}

    //if (invoiceType == "importInvoice") {
    //    $('.expInvN').hide()
    //    $('.expInvDt').hide()
    //    $('.ciType').show()
    //    $('.vendor').show()
    //    $('.fromDt').show()
    //    $('.toDt').show()
    //    $('.cgrNo').show()
    //    $('.cgrnDt').show()
    //    $('.piN').show()
    //    //$('#fromDateLabel').text(importFromDate.replaceAll(" ", "-"))
    //    //$('#toDateLabel').text(importToDate.replaceAll(" ", "-"))
    //    //$('#fromDate').val(importFromDate.replaceAll(" ", "-"))
    //    //$('#toDate').val(importToDate.replaceAll(" ", "-"))
    //}

    $('#UpdateDataBtn').hide()
    $('#SaveDataBtn').show()
    datePickerBinder("#mBillDate")
    datePickerBinder("#mExportInvDate")
    datePickerBinder("#mCIGRNDATE")

    let newDataProm = new Promise((resolve, reject) => {
        if (invoiceType == "exportInvoice") {
            resolve(
                gettingExportInvNo()
            )
        }
        if (invoiceType == "importInvoice") {
            resolve(
                gettingCiType()
            )
        }
    })
    newDataProm.then(() => {
        setTimeout(() => {
            populateModalInputFields()
        }, 100)
    })

    fetchedDataFrominvApi = []

})
saveDataBtn.addEventListener("click", () => {
    let exportInvNoValue = GetSelectedItemValuesfromDropDown("mExportInvNo", "InvNo", "InvNo").join("").replaceAll(",", "")
    let premiseValue = GetSelectedItemValuesfromDropDown("mPremises", "N_CompCode", "N_CompCode").join("").replaceAll(",", "")
    let BillTypeValue = GetSelectedItemValuesfromDropDown("billType", "ID", "Bill_Type1").join("").replaceAll(",", "")
    let BillTypeText = GetSelectedItemfromDropDown("billType", "ID", "Bill_Type1").join("").replaceAll(",", "")
    let CIGRNNoValue = GetSelectedItemValuesfromDropDown("mCIGRNNO", "CINo", "CINo").join("").replaceAll(",", "")
    let vendorNameValue = GetSelectedItemValuesfromDropDown("partyName", "Id", "NAME").join("").replaceAll(",", "")
    let billItemTypesValue = GetSelectedItemValuesfromDropDown("billItemType", "ID", "Bill_type_Items1").join("").replaceAll(",", "")


    if (invoiceType == "exportInvoice") {
        if (!inputValueGetter("mBillNo")) {
            alert("Please Enter Bill No.")
            return
        }
        if (!inputValueGetter("mBillDate")) {
            alert("Please Enter Bill Date.")
            return
        }
        if (!inputValueGetter("mBillAmt")) {
            alert("Please Enter Bill Amount.")
            return

        }
        if (!exportInvNoValue) {
            alert("Please Select Invoice No.")
            return
        }
        if (!inputValueGetter("mExportInvDate")) {
            alert("Please Select Invoice Date.")
            return
        }

    }
    if (invoiceType == "importInvoice") {
        if (!inputValueGetter("mBillNo")) {
            alert("Please Enter Bill No.")
            return
        }
        if (!inputValueGetter("mBillDate")) {
            alert("Please Enter Bill Date.")
            return
        }
        if (!inputValueGetter("mBillAmt")) {
            alert("Please Enter Bill Amount.")
            return

        }
        if (!CIGRNNoValue) {
            alert("Please Select Valid CI /GRN No.")
            return
        }
    }

    if (getDataFromModal.length > 0 && getDataFromModal[0]["BillNo"] != inputValueGetter("mBillNo")) {
        alert("Please Enter Same Bill Number.")
        return
    }


    fetchedDataFrominvApi.map(el => {

        let debitAmountAvg = (Number(inputValueGetter("mBillAmt")) * (((el ?.Amount) ?.toFixed(2) / (el ?.TotAmount) ?.toFixed(2)) * 100)) / 100;

        getDataFromModal.push({
            BillNo: inputValueGetter("mBillNo"),
            BillDate: inputValueGetter("mBillDate"),
            Buyer: (el ?.Buyer_Name || el ?.Buyer || $("#mBuyer").text()),
            BuyerId: (el ?.BuyerID || el ?.Buyer || $("#mBuyer-h-id").val()),
            Type: BillTypeText,
            ExportInvNo: invoiceType == "exportInvoice" ? exportInvNoValue : "",
            ExportInvDate: invoiceType == "exportInvoice" ? (inputValueGetter("mExportInvDate")) : "",
            CIType: invoiceType == "importInvoice" ? ciTypeValue : "",
            CIItemType: invoiceType == "importInvoice" ? importCIType : "",
            CIGRNNO: invoiceType == "importInvoice" ? CIGRNNoValue : "",
            CIGRNDATE: inputValueGetter("mCIGRNDATE") || "",
            PINO: invoiceType == "importInvoice" ? el.PINO : "",
            BillAmount: (Number(debitAmountAvg) || inputValueGetter("mBillAmt")),
            DebitAmount: inputValueGetter("mDebitAmt"),
            ReportNo: $("#reportNoInp").val(),
            ReportDate: $("#reportDt").val(),
            StyleNo: el.StyleNo || $("#mBuyer").text(),
            StyleId: (el ?.Style || el ?.StyleID),
            KeyNo: el.Key_number || el.Key_Number,
            MerchantName: el.Merchant || el.User,
            Remarks: inputValueGetter("mRemarks"),
            Premises: premiseValue,
            DebitNotePartyId: selectedDnParty,
            DebitNotePartyName: $("#debitNoteParty").text(),
            DebitNoteInput: inputValueGetter("debitNoteInput"),
            DebitNoteDate: inputValueGetter("debitNoteDate"),
            VendorId: Number(vendorNameValue),
            BillType: Number(BillTypeValue),
            Type: Number(billItemTypesValue)
        })


        // if (!getDataFromModal.length) {
        // }
        // if (getDataFromModal.length >= 1) {

        //    if ((getDataFromModal.every(ele => ele.KeyNo == (el.Key_number || el.Key_Number)) ||   getDataFromModal.every(ele => ele.PINO == el.PINO))) {
        //       return
        //    } else {
        //       getDataFromModal.push({
        //          BillNo: inputValueGetter("mBillNo"),
        //          BillDate: inputValueGetter("mBillDate"),
        //          Buyer: (el?.Buyer_Name || el?.Buyer || $("#mBuyer").text()),
        //          BuyerId: (el?.BuyerID || el?.Buyer || inputValueGetter("mBuyer")),
        //          ExportInvNo: invoiceType == "exportInvoice" ? inputValueGetter("mExportInvNo") : "",
        //          ExportInvDate: invoiceType == "exportInvoice" ? formatExpInvDt : "",
        //          CIType: invoiceType == "importInvoice" ? ciTypeValue : "",
        //          CIGRNNO: invoiceType == "importInvoice" ? inputValueGetter("mCIGRNNO") : "",
        //          CIGRNDATE: formatCiDate || "",
        //          PINO: invoiceType == "importInvoice" ? el.PINO : "",
        //          BillAmount: inputValueGetter("mBillAmt"),
        //          DebitAmount: Number(debitAmountAvg),
        //          StyleNo: el.StyleNo || $("#mBuyer").text(),
        //          StyleId: (el?.Style || el?.StyleID),
        //          KeyNo: (el.Key_number || el.Key_Number),
        //          MerchantName: (el.Merchant || el.User),
        //          Remarks: inputValueGetter("mRemarks"),
        //          Premises: inputValueGetter("mPremises"),
        //          DebitNotePartyId: inputValueGetter("debitNoteParty"),
        //          DebitNotePartyName: $("#debitNoteParty").text(),
        //          DebitNoteInput: inputValueGetter("debitNoteInput"),
        //          DebitNoteDate: inputValueGetter("debitNoteDate")
        //       })
        //    }

        // }



    })

    $('#billDetailInput').hide(100, "linear")
    $('#recvDataGrid').jqGrid('clearGridData')
        .jqGrid('setGridParam', { data: getDataFromModal })
        .trigger('reloadGrid')



    let allRowIds = $('#recvDataGrid').jqGrid('getDataIDs');
    let sumBillAmt = $('#recvDataGrid').jqGrid("getCol", "BillAmount", false, "sum");

    //let lastRowId = allRowIds[allRowIds.length - 1]
    //if (invoiceType == "importInvoice") {
    //    if (Number(sumBillAmt) < Number(inputValueGetter("mBillAmt")) && invoiceType == "importInvoice") {
    //        let differenceValue = Number(inputValueGetter("mBillAmt")) - sumBillAmt
    //        let lastCellValue = $('#recvDataGrid').jqGrid('getCell', lastRowId, 'BillAmount')
    //        $('#recvDataGrid').jqGrid('setCell', lastRowId, 'BillAmount', (Number(lastCellValue) + differenceValue))
    //        sumBillAmt = $('#recvDataGrid').jqGrid("getCol", "BillAmount", false, "sum")
    //    }
    //    if (Number(sumBillAmt) > Number(inputValueGetter("mBillAmt")) && invoiceType == "importInvoice") {
    //        let differenceValue = sumBillAmt - Number(inputValueGetter("mBillAmt"))
    //        let lastCellValue = $('#recvDataGrid').jqGrid('getCell', lastRowId, 'BillAmount')
    //        $('#recvDataGrid').jqGrid('setCell', lastRowId, 'BillAmount', (Number(lastCellValue) + differenceValue))
    //        sumBillAmt = $('#recvDataGrid').jqGrid("getCol", "BillAmount", false, "sum")
    //    }
    //}

    $('#recvDataGrid').jqGrid("footerData", "set", {
        BillNo: "Total:",
        BillAmount: sumBillAmt.toFixed(2),
    });


    if (getDataFromModal.length > 0) {
        $("#billType").prop("disabled", true)
        $("#billItemType").prop("disabled", true)
        $("#search-container-billType .search-bar_actions button").prop("disabled", true)
        $("#search-container-billItemType .search-bar_actions button").prop("disabled", true)
    }

    editMode = false

}
)
updateDataBtn.addEventListener("click", () => {


    if (rowId == 1) {
        let allRowIds = $('#recvDataGrid').jqGrid('getDataIDs')

        allRowIds.forEach((el, i) => {
            getDataFromModal[i].BillNo = inputValueGetter("mBillNo")
            getDataFromModal[i].BillDate = inputValueGetter("mBillDate")
            $("#recvDataGrid").jqGrid('setCell', Number(el), 'BillNo', inputValueGetter("mBillNo"))
            $("#recvDataGrid").jqGrid('setCell', Number(el), 'BillDate', inputValueGetter("mBillDate"))
        })
    }

    $('#recvDataGrid').jqGrid('setRowData', rowId, allInputFieldValues())
    let sumBillAmt = $('#recvDataGrid').jqGrid("getCol", "BillAmount", false, "sum");
    $('#recvDataGrid').jqGrid("footerData", "set", {
        BillNo: "Total:",
        BillAmount: sumBillAmt.toFixed(2),
    });
    $('#billDetailInput').hide(100, "linear")

    rowId = ""
    editMode = false

}
)


openEditBillBtn.addEventListener("click", () => {
    $("#recvDate").prop("disabled", true)
    $("#partyName").prop("disabled", true)
    $("#billType").prop("disabled", true)
    $("#billItemType").prop("disabled", true)
    $(".invoice-type-box input").prop("disabled", true)
    $("#search-container-billType .search-bar_actions button").prop("disabled", true)
    $("#search-container-billItemType .search-bar_actions button").prop("disabled", true)
    $("#search-container-partyName .search-bar-actions button").prop("disabled", true)

    $('#recvDataGrid').jqGrid('clearGridData')
    $('#recvDataGrid').jqGrid("footerData", "set", {
        BillNo: "Total:",
        BillAmount: 0,
    });
    $("#pageModeTag").text("Edit Mode")
    $(".addModeRecvNo").addClass("d-none")
    $(".EditModeRecvNo").removeClass("d-none")
    $(".addingDataRowBtn").hide()


    getDataFromModal = []
    fetchedDataFrominvApi = []
    resetInputFields()
})

newBillBtn.addEventListener("click", () => {

    $("#recvDate").prop("disabled", false)
    $("#billType").igCombo({ disabled: false })
    $("#billItemType").igCombo({ disabled: false })
    $(".invoice-type-box input").prop("disabled", false)
    $(".addingDataRowBtn").prop("disabled", false)
    $("#partyName").igCombo({ disabled: false })

    $("#postDataBtn").show();

    $('#recvDataGrid').jqGrid('clearGridData')
    $('#recvDataGrid').jqGrid("footerData", "set", {
        BillNo: "Total:",
        BillAmount: 0,
    });

    invoiceType = $("input[type='radio']:checked").val()

    $("#pageModeTag").text("Add Mode")
    $(".EditModeRecvNo").addClass("d-none")
    $(".addModeRecvNo").removeClass("d-none")
    $(".addingDataRowBtn").show()
    getDataFromModal = []
    fetchedDataFrominvApi = []
    resetInputFields()
    $('#recvDataGrid').jqGrid('showCol', [""])

    if (invoiceType === "exportInvoice") {
        $('#recvDataGrid').jqGrid('showCol', ["ExportInvNo", "ExportInvDate"])
        $('#recvDataGrid').jqGrid('hideCol', ["CIGRNNO", "CIType", "CIGRNDATE", "PINO"])
    } else {
        $('#recvDataGrid').jqGrid('hideCol', ["ExportInvNo", "ExportInvDate"])
        $('#recvDataGrid').jqGrid('showCol', ["CIGRNNO", "CIType", "CIGRNDATE", "PINO"])
    }
})


closeBtn.addEventListener("click", () => {
    $('#billDetailInput').hide()
})
awbDetailBtn.addEventListener("click", () => {
    globalModal(receivingDataModal, 480, 560, "AWB Details", awbDetailHtmlGenerator(), ".modalDataSaveBtn")
    awbGridGenerator("awb_detail_table")
    datePickerBinder(".awbDate")
    allAwbEntries.length > 0 ?
        allAwbEntries.map((awbEntry, i) => {
            console.log(awbEntry)
            $('#awb_detail_table').jqGrid('setRowData', i + 1, { awbDate: awbEntry.AWB_Dt, awbNo: awbEntry.AWB_No })
        }) : ""
})
invoiceRadioBtn.forEach(radioBtn => {
    radioBtn.addEventListener("change", function () {

        invoiceType = this.value

        if (this.value === "exportInvoice") {
            $('#recvDataGrid').jqGrid('showCol', ["ExportInvNo", "ExportInvDate"])
            $('#recvDataGrid').jqGrid('hideCol', ["CIGRNNO", "CIType", "CIGRNDATE", "PINO"])
        } else {
            $('#recvDataGrid').jqGrid('hideCol', ["ExportInvNo", "ExportInvDate"])
            $('#recvDataGrid').jqGrid('showCol', ["CIGRNNO", "CIType", "CIGRNDATE", "PINO"])
        }

        getDataFromModal = []
        fetchedDataFrominvApi = []
        resetInputFields()
        $('#recvDataGrid').jqGrid('clearGridData')

        $("#billType").prop("disabled", false)
        $("#billItemType").prop("disabled", false)
        $("#search-container-billType .search-bar_actions button").prop("disabled", false)
        $("#search-container-billItemType .search-bar_actions button").prop("disabled", false)

        $('#recvDataGrid').jqGrid("footerData", "set", {
            BillNo: "Total:",
            BillAmount: 0,
        });
    })


})

postDataBtn.addEventListener("click", () => {

    var mode = 1;
    let grnNo = $("#generatedGrnNo").val()
    if ($("#pageModeTag").text() == "Edit Mode") {
        grnNo = GetSelectedItemValuesfromDropDown("recvNo", "Grn_no", "Grn_no").join("");
        mode = 2;
    }

    let grnDt = $("#recvDate").val()
    let billGridData = $('#recvDataGrid').jqGrid('getGridParam', 'data')
    let recvDataIdDetails = $("#recvDataGrid").getDataIDs();
    let vendorName = GetSelectedItemValuesfromDropDown("partyName", "Id", "NAME").join("").replaceAll(",", "")

    let billType = GetSelectedItemValuesfromDropDown("billType", "ID", "Bill_Type1")

    let selectedValue = GetSelectedItemfromDropDown("billType", "ID", "Bill_Type1").join("").replaceAll(",", "")
    if (billGridData.length < 1) {
        return
    }

    var awbInputData = new Array();
    var Arrindex = 0;
    for (var j = 0; j < recvDataIdDetails.length; j++) {
        var CurrRow = j + 1;


        let vendorId = vendorName;//$(`#recvDataGrid`).jqGrid("getCell", CurrRow, "VendorId");
        let billType = $(`#recvDataGrid`).jqGrid("getCell", CurrRow, "BillType");
        let billItemType = $(`#recvDataGrid`).jqGrid("getCell", CurrRow, "Type");
        let remarks = $(`#recvDataGrid`).jqGrid("getCell", CurrRow, "Remarks");
        let invDt = $(`#recvDataGrid`).jqGrid("getCell", CurrRow, "BillDate");
        let invNum = $(`#recvDataGrid`).jqGrid("getCell", CurrRow, "BillNo");
        let billAmt = $(`#recvDataGrid`).jqGrid("getCell", CurrRow, "BillAmount");
        let buyer = $(`#recvDataGrid`).jqGrid("getCell", CurrRow, "BuyerId");
        let style = $(`#recvDataGrid`).jqGrid("getCell", CurrRow, "StyleId");
        let dnParty = $(`#recvDataGrid`).jqGrid("getCell", CurrRow, "DebitNotePartyName");
        let dnNote = $(`#recvDataGrid`).jqGrid("getCell", CurrRow, "DebitNoteInput");
        let dnInpDt = $(`#recvDataGrid`).jqGrid("getCell", CurrRow, "DebitNoteDate");
        let CIGRNNO = $(`#recvDataGrid`).jqGrid("getCell", CurrRow, "CIGRNNO");
        let CITYPE = $(`#recvDataGrid`).jqGrid("getCell", CurrRow, "CIType");
        let CIGRNDATE = $(`#recvDataGrid`).jqGrid("getCell", CurrRow, "CIGRNDATE");
        let PINO = $(`#recvDataGrid`).jqGrid("getCell", CurrRow, "PINO");
        let ExportInvNo = $(`#recvDataGrid`).jqGrid("getCell", CurrRow, "ExportInvNo");
        let ExportInvDate = $(`#recvDataGrid`).jqGrid("getCell", CurrRow, "ExportInvDate");

        let ReportNo = $(`#recvDataGrid`).jqGrid("getCell", CurrRow, "ReportNo");
        let ReportDate = $(`#recvDataGrid`).jqGrid("getCell", CurrRow, "ReportDate");

        let Premises = $(`#recvDataGrid`).jqGrid("getCell", CurrRow, "Premises");
        let KeyNum = $(`#recvDataGrid`).jqGrid("getCell", CurrRow, "KeyNo");
        let debitAmt = $(`#mDebitAmt`).val();
        let invoiceFlag = invoiceType == "exportInvoice" ? "E" : "I"
        console.log(vendorId);
        awbInputData[Arrindex] = {
            "ID": "",
            "Grn_no": grnNo,
            "Grn_DT": grnDt,
            "Vendor": Number(vendorId),
            "Invoice_no": invNum,
            "invoice_dt": invDt,
            "Bill_Amount": billAmt,
            "Buyer": buyer,
            "Style": style,
            "Company": "",
            "DTTM": "",
            "CUserName": "",
            "SUserName": "",
            "CompName": "",
            "CompCode": $("#hdCompCode").val(),
            "Exp_Inv_no": selectedValue == "TESTING CHARGES" ? ReportNo : ExportInvNo,
            "Exp_Inv_Date": selectedValue == "TESTING CHARGES" ? ReportDate : ExportInvDate,
            "PassDt": "",
            "inv_amt": "",
            "TC": "",
            "Voucher_no": "",
            "PASS_DTTM": "",
            "PASS_CUserName": "",
            "PASS_SUserName": "",
            "PASS_CompName": "",
            "User_ID": "",
            "Add_UserName": "",
            "Entry_Type": "",
            "ForwDt": "",
            "Forw_TO": "",
            "Forw_DTTM": "",
            "Forw_CUserName": "",
            "Forw_SUserName": "",
            "Forw_CompName": "",
            "Forward": "",
            "CINO": CIGRNNO,
            "Export_Sale_Flag": "",
            "TAG_DTTM": "",
            "TAG_CUserName": "",
            "TAG_SUserName": "",
            "TAG_CompName": "",
            "Ch_Ord_no": "",
            "TagDt": "",
            "Premises": Premises,
            "Bill_Type": billType,
            "Bill_Type_Items": billItemType,
            "Remarks": remarks,
            "QC_Flag": "",
            "matType": "",
            "Key_Number": KeyNum,
            "Billable": "",
            "ExtraQtyLock": "",
            "Imp_Exp_Flag": invoiceFlag,
            "CIDt": CIGRNNO == "" ? null : CIGRNDATE,
            "PINO": PINO,
            "CInGRNType": CITYPE == "CI" ? "C" : CITYPE == "GRN_FAB" ? "G" : CITYPE == "GRN_ACC" ? "G" : "",
            "GrnFabAccType": CITYPE == "GRN_FAB" ? "F" : CITYPE == "GRN_ACC" ? "A" : "",
            "Grn_Status": "",
            "Dn_No": "",
            "Dn_Dt": dnInpDt,
            "Dn_Amt": debitAmt,
            "Debit_Party": selectedDnParty,
            "Qty": '',
            "Bill_Type_Process": "",
            "GEDate": "",
            "P_DN_Amt": "",
            "P_DN_Remark": "",
            "BILL_IN": "",
            "HSN_CODE": "",
            "SAC_CODE": "",
            "GST_Per": "",
            "Basic_Amount": "",
            "IGST_Per": "",
            "CGST_Per": "",
            "SGST_Per": "",
            "Others_NT": "",
            "fabric": "",
            "Print": "",
            "Colour": "",
            "Quality": "",
            "Process": "",
            "Uom": "",
            "Web_Flag": "",
            "Rate": "",
            "Others": "",
            "Other_GST_Per": "",
            "RoundOff": "",
            "SGST_VAlue": "",
            "CGST_VAlue": "",
            "IGST_VAlue": "",
            "TRFRef": "",
            "max_Check": ""

        }

        Arrindex += 1;
    }



    //awbPostApi(allAwbEntries)
    postBillRecevingData(awbInputData, allAwbEntries, mode, grnDt, grnNo)


    //if (notification.classList.contains("anim-exit")) {
    //    notification.classList.replace("anim-exit", "anim-enter")
    //} else {
    //    notification.classList.add("anim-enter")
    //}
    //setTimeout(() => {
    //    notification.classList.replace("anim-enter", "anim-exit")
    //}, 2000)



    //getDataFromModal = []
    //fetchedDataFrominvApi = []
    //resetInputFields()

    //$('#recvDataGrid').jqGrid('clearGridData')
    //let sumBillAmt = $('#recvDataGrid').jqGrid("getCol", "BillAmount", false, "sum");
    //$('#recvDataGrid').jqGrid("footerData", "set", {
    //    BillNo: "Total:",
    //    BillAmount: sumBillAmt.toFixed(2),
    //});

    //selectedDnParty = ""
})

debitNoteCloseBtn.addEventListener("click", function () {
    $("#debitNoteContainer").hide()
})
//debitNoteTagForm.addEventListener("submit", submitDebitNoteDetails)
debitAmtInput.addEventListener("blur", gettingDebitNoteDetails)

export function pageInitialLoad(CompCode, BackDate, GrnDate, User) {

    $("#hdCompCode").val(CompCode);

    let grnDate = new Intl.DateTimeFormat("en-GB", {
        year: "numeric",
        month: "short",
        day: "numeric"
    }).format(GrnDate)

    gettingGenerateGrnNo(CompCode, grnDate.replaceAll(" ", "-"))
    gettingBuyer()
    gettingPremises()
    gettingVendorName()
    gettingRecvParty()
    gettingRecvNumber(CompCode, User)
    gettingBillType()
    gettingBillItemsType()
    billDetailGridTable()

    datePickerBinder("#recvDate", function (value) {
        gettingGenerateGrnNo(CompCode, value)
    })
    datePickerBinder("#reportDt")
    datePickerRange()
    $('#recvDate').val(todayDate.toString().replaceAll(" ", "-"))
    $('#billDetailInput').hide()
    $('#billItemTypeContainer').hide()
    $("#generatedGrnNo").prop("disabled", true)
    //$("#fromDateLabel").text(importFromDate)
    //$("#toDateLabel").text(importFDate)

    $("#recvDate").prop("disabled", true)
    $("#billType").igCombo({ disabled: true })
    $("#billItemType").igCombo({ disabled: true })
    $(".invoice-type-box input").prop("disabled", true)
    $(".addingDataRowBtn").prop("disabled", true)
    $("#partyName").igCombo({ disabled: true })

    //$(".ui-igcombo-button.ui-state-default.ui-unselectable.ui-igcombo-button-ltr.ui-corner-right").css("pointer-events", "none")

}



function GetSelectedItemfromDropDown(Dropdown, valueKey, textKey) {
    if ($(`#${Dropdown}`).igCombo() == null) return
    var items = $("#" + Dropdown).igCombo('selectedItems');
    // var checkedItems = "";
    var checkedText = "";
    if (items != null) {
        $.each(items, function (index) {
            if (items[index] ?.data[textKey] == null ) {
                return
            }
            /// checkedItems += items[index]?.data[valueKey] + ",";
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
    //  var checkedText = "";
    if (items != null) {
        $.each(items, function (index) {
            if (items[index] ?.data[valueKey] == null ) {
                return
            }
            checkedItems += items[index] ?.data[valueKey] + ",";
            // checkedText += items[index]?.data[textKey].trim() + ",";
        });
        $("#" + Dropdown).attr('title', checkedItems);
    }
    return checkedItems.length > 0 ? checkedItems.split(",") : [];
}




$("#closeBillInputContainer").click(function () {
    $("#billDetailInput").hide()
    resetInputFields()
    rowId = ""
    editMode = false
})

$("#debitNoteOpnBtn").click(function () {
    if ($("#mDebitAmt").val() !== "") {
        $("#debitNoteContainer").show()
    }
})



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

function dateValidation() {
    let recvDt = new Date($("#recvDate").val())
    let billDt = new Date($("#mBillDate").val())

    if (billDt.getTime() > recvDt.getTime()) {
        $("#mBillDate").val("")
        alert("Bill Date is greater than receiving date. Please select valid date")
    }
}

window.handleEditRow = handleEditRow
window.handleDeleteRow = handleDeleteRow
window.handleAwbDetails = handleAwbDetails
window.handleAwbDetailsInput = handleAwbDetailsInput
window.handleDuplicateAwbNum = handleDuplicateAwbNum
