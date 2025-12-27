import {APIURL} from "../../Helper/helper.js"

let styleT = ""
export const jqTableGenerator =  function (KeyNum, styleType = "F") {
  styleT = styleType

  $("#jqGrid").jqGrid({
    url: `${APIURL}/BOM/GetMaterialConsumptionApprovalData?KEY_NUMBER=${KeyNum}&User=Test`,
    mtype: "GET",
    datatype: "json",
    colModel: [
      {
        key: true,
        name: '',
        width: 14,
        formatter: 'checkbox',
        formatoptions: { disabled: false },
        value: "true",
        offval: "off",
        align: "center"
      },
      {
        label: `<p>Key</p><p>Number</p> `,
        name: 'Key_number',
        key: true,
        width: 55,
        resizable: false,
      },
      {
        label: '<p>Style#</p>',
        name: 'StyleNo',
        width: 50,
        resizable: false,
        classes: 'wrappedJqGridCell'
      },
      {
        label: '<p>Total Order</p><p>Qty</p> ',
        name: 'TotalOrderQty',
        width: 60,
        resizable: false,
        classes: 'wrappedJqGridCell'
      },
      {
        label: '<p>Cancel</p><p>Qty</p> ',
        name: 'CancelQty',
        width: 40,
        resizable: false,
        classes: 'wrappedJqGridCell'
      },
      {
        label: '<p>Revised</p><p>Qty</p> ',
        name: 'CancelQty',
        width: 40,
        resizable: false,
        classes: 'wrappedJqGridCell'
      },
      {
        label: '<p>Item</p>',
        name: 'Item',
        width: 150,
        resizable: false
      },
      {
        label: '<p>Process</p>',
        name: 'Process',
        width: 80,
        resizable: false
      },
      {
        label: '<p>UOM</p>',
        name: 'UOM',
        width: 30,
        resizable: false
      },
      {
        label: '<p>Required</p> <p>Qty</p>',
        name: 'Required_QTY',
        width: 70,
        resizable: false,
        fixed: true,
        classes: 'wrappedJqGridCell'
      },
      {
        label: '<p>Extra</p> <p>Per</p>',
        name: 'Extra_Per',
        width: 30,
        resizable: false,
        classes: 'wrappedJqGridCell'
      },
      {
        label: '<p>Requisition</p>  <p>Qty</p>',
        name: 'Requisition_Qty',
        width: 40,
        resizable: false,
        classes: 'wrappedJqGridCell'
      },
      {

        label: '<p>PO</p> <p>Qty</p>',
        name: 'PO_Qty',
        width: 40,
        resizable: false,
        classes: 'wrappedJqGridCell'
      },
      {
        label: "<p>Merchant </p>",
        name: 'merchant-select',
        editable: true,
        index: 'merchant-select',
        edittype: "custom",
        formatter: merchantSelectRenderer,
        formatoptions: {},
        classes: "selectedValue",
        width: 65,
        hidden: styleType === "M" ? false : true
      },
      {
        label: "<p>Fabric </p>",
        name: 'fabric-select',
        editable: true,
        index: 'fabric-select',
        edittype: "custom",
        formatter: fabricSelectRendrer,
        classes: "selectedValue",
        width: 80,
        hidden: styleType === "F" ? false : true
      },
      {
        label: "<p>MatType </p>",
        name: 'MatType',
        index: '',
        classes: "selectedValue",
        hidden: true,
        width: 70
      },
      {
        label: "<p>StyleId </p>",
        name: 'StyleId',
        index: '',
        classes: "selectedValue",
        hidden: true,
        width: 70
      },
      {
        label: "<p>style_fab_id </p>",
        name: 'style_fab_id',
        index: '',
        classes: "selectedValue",
        hidden: true,
        width: 70
      },
      {
        label: "<p>FabricId </p>",
        name: 'FabricId',
        index: '',
        classes: "selectedValue",
        hidden: true,
        width: 70
      },
      {
        label: "<p>ColourId </p>",
        name: 'ColourId',
        index: '',
        classes: "selectedValue",
        hidden: true,
        width: 70
      },
      {
        label: "<p>PrintId </p>",
        name: 'PrintId',
        index: '',
        classes: "selectedValue",
        hidden: true,
        width: 70
      },
      {
        label: "<p>QualityID </p>",
        name: 'QualityID',
        index: '',
        classes: "selectedValue",
        hidden: true,
        width: 70
      },
      {
        label: "<p>Merchant Remarks</p>",
        editable: true,
        name: 'Remarks_input_merchant',
        edittype: "custom",
        formatter: remarkTextFieldMerchant,
        classes: "selectedValue",
        width: 80,
        hidden: styleType === "M" ? false : true
      },
      {
        label: "<p>Fabric Remarks</p>",
        editable: true,
        name: 'Remarks_input_fabric',
        edittype: "custom",
        formatter: remarkTextFieldFabric,
        classes: "selectedValue",
        width: 80,
        hidden: styleType === "F" ? false : true
      },
    ],


    // gridComplete: function () {
    //   var currentPage = $(this).getGridParam('page').toString(); //retrieve any previously stored rows for this page and re-select them
    //   var retrieveSelectedRows = $(this).data(currentPage);
    //   if (retrieveSelectedRows) {
    //      $.each(retrieveSelectedRows, function (index, value) {
    //      $('#jqGrid').setSelection(value, false);
    //   });
     
    //  }
    // },
    // onPaging: function (a) {
    //   var pagerId = this.p.pager.substr(1); // ger paper id like "pager" 
    //   var pageValue = $('input.ui-pg-input', "#pg_" +           $.jgrid.jqID(pagerId)).val();
    //   var saveSelectedRows = $(this).getGridParam('selrow'); //Store any selected rows 
      
    //   $(this).data(pageValue.toString(), saveSelectedRows);
    //   console.log($(this).getGridParam())
    // },
    page: 1,
    height: 400,
    rowNum: 10,
    scroll: false,
    viewrecords: true,
    hoverrows: true,
    loadonce: true,
    pagination: true,
    rownumber: true,
    multiPageSelection: true,
    rowList: [15, 25,35],
    //  multiselect: true, 

    // scroll: 1, // set the scroll property to 1 to enable paging with scrollbar - virtual loading of records
    emptyrecords: 'Scroll to bottom to retrieve new page', // the message will be displayed at the bottom 
    pager: "#jqGridPager"
  });


}



let typedValue = ""
let selectedData = []
let selectedReason = ""

//For merchant

function merchantSelectRenderer() {
  let selector = `
  <select class="merchant-select" onchange="gettingRowsFromMerchant(event)">
      <option value = ""></option>
      <option value = "Debit To Party">Debit To Party</option>
      <option value = "Buyer Liability">Buyer Liability</option>
      <option value = "Merchant Liability">Merchant Liability</option>
      <option value = "Reusable">Reusable</option>
      </select>`;//options can be prepared from some local array


  return selector
}
function remarkTextFieldMerchant(ceLlValue, options, rowObject) {
  return `
  <input type="text" class="merchant-input" onblur="gettingInputFieldFromMerchant(event)" onkeydown="doCheckCurrentRowInput(event)"></input>
  `
}



function gettingRowsFromMerchant(selectedEl) {
  if (selectedEl) {
    selectedReason = selectedEl.target.value
    console.log(selectedReason)
  }

}

function gettingInputFieldFromMerchant(inputEl) {
  passingElemets(inputEl.target, selectedReason)
}



//For fabric

function fabricSelectRendrer() {
  let selector = `
  <select class="fabric-select" onchange="gettingRowsFromFabric(event)">
  <option value = ""></option>
  <option value = "PO TO BE REDUCED">PO TO BE REDUCED</option>
  </select>`;
  return selector
}

function remarkTextFieldFabric() {

  return `
  <input class="fabric-input" type="text" onblur="gettingInputFieldFromFabric(event)" onkeydown="doCheckCurrentRowInput(event)"></input>
  `
}

function gettingRowsFromFabric(selectedEl) {

  if (selectedEl) {
    selectedReason = selectedEl.target.value
    console.log(selectedReason)
  }

}

function gettingInputFieldFromFabric(inputEl) {
  passingElemets(inputEl.target, selectedReason)
}




function passingElemets(ele, selectedValue) {

  let rowId = $(ele).closest('tr')[0].id

  jQuery('#jqGrid').jqGrid('setSelection',rowId);
  let dataFromTheRow = jQuery('#jqGrid').getRowData(rowId);
  if (styleT === "M") {
    const { QualityID, PrintId, ColourId, FabricId, style_fab_id, StyleId, MatType, Remarks_input_merchant } = dataFromTheRow
    const newData = {
      QualityID,
      PrintId,
      ColourId,
      FabricId,
      style_fab_id,
      StyleId,
      MatType,
      MerchantRemark: ele.value,
      MerchantType: selectedValue,
      DateTime: Date.now().toString()
    }

    selectedData.push(newData)
  }
  if (styleT === "F") {
    const { QualityID, PrintId, ColourId, FabricId, style_fab_id, StyleId, MatType, Remarks_input_merchant } = dataFromTheRow
    const newData = {
      QualityID,
      PrintId,
      ColourId,
      FabricId,
      style_fab_id,
      StyleId,
      MatType,
      FabricRemark: ele.value,
      FabricType: selectedValue,
      DateTime: Date.now().toString()
    }

    selectedData.push(newData)
  }

}


function doCheckCurrentRowInput(elem) {

  let selectedElem = $(elem.target).closest('tr')[0]
  let rowCheckBox = selectedElem.querySelector("[type='checkbox']")
  rowCheckBox.checked = true
  return true
}

function dataSaving() {

  let newData = {
    QualityID: 1245,
    PrintId: 3445,
    ColourId: 849345,
    FabricId: 2445056,
    style_fab_id: 2340034,
    StyleId: 93494334,
    MatType: 5435345,
    FabricRemark: "test",
    FabricType: "test",
    DateTime: Date.now().toString()
  }

  let saveBtn = document.querySelector(".save-btn")
  saveBtn.addEventListener("click", function () {
    let response = fetch("http://192.168.41.149/Vgems_WebApi/Api/BOM/SaveMaterialConsumptionApprovalData", {
      method: "POST", // *GET, POST, PUT, DELETE, etc.
      headers: {
        "Content-Type": "application/json",
        // 'Content-Type': 'application/x-www-form-urlencoded',
      },
      redirect: "follow", // manual, *follow, error
      body: JSON.stringify(newData), // body data type must match "Content-Type" header
    })


    console.log(selectedData);
    selectedData = []
    $('#jqGrid').trigger('reloadGrid');

  })
}



window.addEventListener("load", () => {

  window.gettingRowsFromMerchant = gettingRowsFromMerchant
  window.gettingInputFieldFromMerchant = gettingInputFieldFromMerchant
  window.gettingRowsFromFabric = gettingRowsFromFabric
  window.gettingInputFieldFromFabric = gettingInputFieldFromFabric
  window.doCheckCurrentRowInput = doCheckCurrentRowInput


  
  $("#jqGrid").setGridWidth(Math.round($(window).width() - 100, true))
  dataSaving()
})







