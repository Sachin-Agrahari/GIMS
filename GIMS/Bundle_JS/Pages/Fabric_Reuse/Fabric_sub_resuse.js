import dropDownCombo from "/Bundle_JS/utils/DropDownCombo/dropDownCombo.js"
import { FabricReuseApi } from "/Bundle_JS/GlobalApi/Fabric_Reuse_API/Fabric_Reuse_Api.js";

let saveBtn = document.getElementById("save-sub-grid")

let urlData = new URLSearchParams(window.location.search)
let fabAccId = urlData.get("FabAccId")
let printTypeId = urlData.get("PrintTypeId")
let colorId = urlData.get("ColourId")
let process = urlData.get("Process")
let sizeId = urlData.get("QualitySizeId")
let uom = urlData.get("UOM")
let purchaseType = urlData.get("purchaseType")
let checkedRowId = []



let count = 0

function rendeGrid() {
    var url = FabricReuseApi(2, "", "", purchaseType, fabAccId, printTypeId, colorId, sizeId, "", uom);

    $("#fabric_reuse-sub-grid").jqGrid({
        datatype: "json",
        url: url,
        colModel: [
            {
                label: "",
                name: "",
                index: "",
                align: "center",
                width: 15,
                formatter: (cellvalue, options, rowObject) => {
                    return `<div > <input type="checkbox" onchange="handleSubGridCheckBox(event, ${options.rowId})" id="chk-${options.rowId}"> </div>`
                },
            },
            { label: 'Process', name: 'Process', index: 'Buyer', resizable: false, width: 50, hidden: true },
            { label: 'Buyer', name: 'Buyer', index: 'Buyer', resizable: false, width: 30 },
            { label: 'Style', name: 'STYLENO', index: 'STYLENO', resizable: false, width: 60 },
            { label: 'Key Number', name: 'Key_Number', index: 'Key_Number', resizable: false, width: 40  },
            { label: 'UOM', name: 'UOM', index: 'UOM', resizable: false, width: 20, hidden: true },
            { label: 'Qty', name: 'Qty', index: 'Qty', resizable: false, width: 20, align: "end" },
            { label: 'Item', name: 'Item', index: 'Item', resizable: false, width: 150, hidden: true },
            { label: 'Buyer_ID', name: 'Buyer_ID', index: 'Buyer_ID', resizable: false, width: 60, hidden: true },
            { label: 'Style_ID', name: 'Style_ID', index: 'Style_ID', resizable: false, width: 60, hidden: true },
            { label: 'Accessory_ID', name: 'Accessory_ID', index: 'Accessory_ID', resizable: false, width: 60, hidden: true },
            { label: 'Type_ID', name: 'Type_ID', index: 'Type_ID', resizable: false, width: 60, hidden: true },
            { label: 'Size_ID', name: 'Size_ID', index: 'Size_ID', resizable: false, width: 60, hidden: true },
            { label: 'Colour_ID', name: 'Colour_ID', index: 'Colour_ID', resizable: false, width: 60, hidden: true },
            { label: 'Uom_ID', name: 'Uom_ID', index: 'Uom_ID', resizable: false, width: 60, hidden: true },


            {
                label: "Reason",
                name: "",
                index: "",
                width: 60,
                resizable: false,
                formatter: (cellvalue, options, rowObject) => {
                    var html = '<select id="ddlOption-' + options.rowId + '" onchange="handleSubGridCheckBox(this,' + options.rowId + ');">';
                    html += '<option value=""></option>';
                    html += '<option value="0">Allocate</option>';
                    html += '<option value="1">Not Matching</option>';
                    html += '</select>'


                    return html
                },
            },
            {
                label: "Qty",
                name: "Qty",
                index: "",
                width: 45,
                resizable: false,
                formatter: (cellvalue, options, rowObject) => {
                    return `  <input type="text" id="txtQty-${options.rowId}" oninput="handleSubGridInput(event,${options.rowId},${rowObject.Qty})" class="row-input" disabled> `
                },
            },
            {
                label: "Selected Reason",
                name: "selectedReason",
                index: "selectedReason",
                width: 45,
                hidden: true,
                resizable: true,
            },
            {
                label: "Input Qty",
                name: "inputQty",
                index: "inputQty",
                width: 45,
                hidden: true,
                resizable: true,
            },
        ],
        autowidth: false,
        forceFit: true,
        height: 550,
        width: 900,
        rowNum: 30,
        pager: "#fabric_reuse-sub-pager",
        loadComplete: function () {
            var idDetails = jQuery("#getDataIDs").getDataIDs();

            for (var j = 0; j < idDetails.length; j++) {

            }
        }
    });

}





function initialLoad() {
    let newProm = new Promise((resolve, reject) => {
    })
    rendeGrid()
    renderRowDdl()


}

function renderRowDdl() {
    let allIds = $("#fabric_reuse-sub-grid").jqGrid('getDataIDs')
    setTimeout(() => {

        console.log(allIds)
    }, 200)
}


function dropDownForSubGrid(elemId, rowId) {
    let localOptions = [
        {
            label: "Use for further",
            value: 0
        },
        {
            label: "Use in style",
            value: 1
        },
        {
            label: "Not for further use",
            value: 2
        },
    ]
    dropDownCombo(elemId, {
        localData: localOptions,
        valueKey: "value",
        textKey: "label",
        dropDownWidth: 210,
        dropDownHeight: 100,
        resultListBgColor: "rgb(10 96 129)",
        resultListFontColor: "white",

        resultListHighLightedColor: "white"
    }, (value, text) => {


        $(`#${rowId}-checked`).prop('checked', false)
        jQuery("#fabric_reuse-sub-grid").setCell(rowId, 'inputQty', "")
        jQuery("#fabric_reuse-sub-grid").setCell(rowId, 'selectedReason', text)

        if (value == 1) {
            if (!checkedRowId.find(i => i == rowId)) {
                checkedRowId.push(rowId)
            }
        } else {
            checkedRowId = checkedRowId.filter(id => id != rowId)
            $(`#${rowId}-input`).val("")
        }


        count = checkedRowId.length

        if (checkedRowId.find(id => id == rowId)) {
            $(`#${rowId}-input`).prop("disabled", false)
        } else {
            $(`#${rowId}-input`).prop("disabled", true)

        }


        if (count > 0) {
            $("#fabric_reuse-sub-grid").showCol("Qty");

        } else {
            $("#fabric_reuse-sub-grid").hideCol("Qty");

        }

    })

}


function handleSubGridCheckBox(event, rowId) {
    var Option = $(`#ddlOption-${rowId}`).find('option:selected').val();
   
    if (Option != "") {
        $(`#chk-${rowId}`).prop('checked', true);
        if (Option == "0")
            $(`#txtQty-${rowId}`).removeAttr('disabled');
    }
    else {
        $(`#chk-${rowId}`).prop('checked', false);
        $(`#txtQty-${rowId}`).attr('disabled', true);
    }

}


function handleSubGridInput(event, rowId, Qty) {

    if (isNaN(Number(event.target.value))) {
        event.target.value = ""
        return
    }


    if (Number(event.target.value) > Qty) {
        alert("Qty can't grater than :" + Qty)
        event.target.value = Qty;
    } 
}


saveBtn.addEventListener("click", function () {

    if (checkedRowId.length > 0) {
        let allData = checkedRowId.map(el => {
            let rowData = jQuery('#fabric_reuse-sub-grid').jqGrid('getRowData', el)
            console.log(rowData)
            let { Buyer, Key_Number, STYLENO, inputQty, selectedReason } = jQuery('#fabric_reuse-sub-grid').jqGrid('getRowData', el)
            $(`#${el}-input`).val() == "" && selectedReason == "Use in style" && alert("Please enter valid quantity")
            let newRowData = {
                Buyer, Key_Number, STYLENO, inputQty, selectedReason
            }
            return newRowData
        }
        )
    }
})


initialLoad()
window.handleSubGridInput = handleSubGridInput
window.handleSubGridCheckBox = handleSubGridCheckBox