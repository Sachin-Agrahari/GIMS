const dateNow = Date.now()
const { APIURL } = await import(`/Bundle_JS/Helper/helper.js?v=${dateNow}`)
const { IMG_URL } = await import(`/Bundle_JS//Helper/helper.js?v=${dateNow}`)
const { exportToExcel } = await import(`/Bundle_JS//utils/ExportExcelReport/ExportToExcel.js?v=${dateNow}`)
const { GetFabricReport } = await import(`/Bundle_JS//GlobalApi/Style_Catalogue_Api/ALL_STYLE_CATALOGUE_API.js?v=${dateNow}`)
const { GetOtherData } = await import(`/Bundle_JS//GlobalApi/Style_Catalogue_Api/ALL_STYLE_CATALOGUE_API.js?v=${dateNow}`)
const { toastNotification } = await import(`/Bundle_JS//Helper/Toast_Notification/Toast_ Notification.js?v=${dateNow}`)
let catalogueItemsSection = document.getElementById("catalogue-items-box")
 
let selectedStylePreviewContainer = document.getElementById("selectedPreviewContainer")
let selectedStylePrevCloseBtn = document.getElementById("selectedPrevCloseBtn")
let selectedSwatchContainer = document.getElementById("selectedSwatchContainer")
let selectedSwatchCloseBtn = document.getElementById("selectedSwatchCloseBtn")
let previewSelectedBtn = document.getElementById("previewSelectedItem")
let PrintSwatchSelectedBtn = document.getElementById("PrintSwatchSelectedItem")
let btnSave = document.getElementById("btnSave")
let btnPrint = document.getElementById("btnPrint")
let printableIframe = document.getElementById("printable-iframe")
let printableiframeSwatch = document.getElementById("printable-iframeSwatch")
let materialBreakupContainer = document.getElementById("material_breakup_container")
let materialBreakupContainerTableBody = document.getElementById("material_breakup_tbody")
let zoomedImgContainer = document.getElementById("zoomed-img-container")
let zoomedImg = document.getElementById("zoomed-img")
let zoomedImgCloseBtn = document.getElementById("close-zoomed-image")
let zoomedStyleDetailContainer = document.getElementById("zoomed-style-detail-container")
let fetchedData = []
let selecteDataArr = []
let selectDataSaveForSaleArr = []
let selectDataSaveReusableArr = []
let selectDataSaveLibArr = []
let type = 5
 
function GenerateGrid(data, status) {

    var EnableTransfer = $('#hdnEnabletransfer').val();

    if (data.length == 0) {
        let innerHtml = ` <div class="text-center text-danger">
                    <div class="empty-state-icon">📭</div>
                    <div>No Data Found</div>
                </div>`
        return innerHtml
    }

    const checkedDataValues = Array.from(document.querySelectorAll('.nav-w-chk:checked'))
        .map(item => item.getAttribute('data-value'))
        .filter(val => val !== null && val !== '');

    var ForSale = "";
    let itemHtml = `<div class="catalogue-rows my-4" id="dvprintReport">`

    let TotalQty = 0;
    data.forEach(item => {


        itemHtml += `   
                    <div class="catalogue-item"  onclick="fabricDetailBreakup( ${item ?.DataType}, ${item ?.RowID}, ${item ?.FABRIC}, ${item ?.Colour}, ${item ?.print},${item ?.Quality},event)">
                            <div class="d-flex justify-content-between px-1">
                                ${item ?.Premises ? `<span class="catalogue_item-styleNo">${item ?.Premises}</span>` : ""}
                                 <span class="catalogue_item-styleNo">${item ?.Process}</span>
                                 <span class="catalogue_item-styleNo">${item ?.FileIndex}</span>
                                 <input  class="style-catalogue-item-checkbox" name="style-item-checkbox"  type="checkbox" data-row-id="${item ?.DataType}*${item ?.RowID}">
                            </div>
                            <div class="catalogue_item-img-container fabric-img-container" >
                                <img class="catalogue_item-img"
                                    loading="lazy"
                                    src=${IMG_URL}Test/ImageHander.ashx?ImgID=${item ?.ImgID}
                                />
                           </div>
                           <div class="catalogue-fabric-info">
                                 <div class="catalogue-item-material">
                                        ${item ?.Material}
                                </div>
                                <div class="catalogue-fabric-qty">
                                    <label style="margin-left:7px" >Style : ${item.Style || ""}</label>
                                    ${(item ?.Width || item ?.GSM || item ?.Act_LeftOver) ? `<div class="catalogue-fabric-sub-qty1">
                                        ${parseInt(item ?.Width) > 0 ? `<div><span>Width:</span> <span>${item ?.Width}</span> </div>` : ""}               
                                        ${parseInt(item ?.GSM) > 0 ? `<div><span>GSM:</span> <span>${item ?.GSM}</span> </div>` : ""}                 
                                        ${parseInt(item ?.Act_LeftOver) > 0 ? `<div><span style="text-decoration: underline;"> Qty Available: ${item ?.Act_LeftOver}</span> </div>` : ""}                 
                                    </div>` : ""}
                                    ${(item ?.OrderQty || item ?.Shipped_Quantity) ? `<div class="catalogue-fabric-sub-qty1">
                                        ${parseInt(item ?.OrderQty) > 0 ? `<div><span>Order Qty:</span> <span>${item ?.OrderQty || ""}</span> </div>` : ""}
                                        ${parseInt(item ?.Shipped_Quantity) > 0 ? `<div><span>Shipped Qty:</span> <span>${item ?.Shipped_Quantity || ""}</span> </div>` : ""}                 
                                   </div>` : ""}
                                   ${item ?.CancelledQty || item ?.ShortShipped ? `<div class="catalogue-fabric-sub-qty1">
                                   ${parseInt(item ?.CancelledQty) > 0 ? `<div><span>Cancelled Qty:</span> <span>${item ?.CancelledQty}</span> </div> ` : ""}   
                                   ${parseInt(item ?.ShortShipped) > 0 ? `<div><span>Short Shipped:</span> <span>${item ?.ShortShipped}</span> </div>` : ""}
                                   </div>` : ""}

                                   ${item ?.LastShippedDt ? `<div class="catalogue-fabric-sub-qty1">
                                       ${item ?.LastShippedDt ? `<div><span>Ship Dt :</span> <span>${item ?.LastShippedDt || ""}</span> </div>` : ""}
                                       ${item ?.Max_GrnDate ? `<div><span>Rec In Store :</span> <span>${item ?.Max_GrnDate || ""}</span> </div>` : ""}
                                   </div>` : ""}

                                   ${item ?.Max_GrnDate ? `<div class="catalogue-fabric-sub-qty1">
                                        <div><span >${(checkedDataValues.length > 1 ? item.DataGroup : "")}</span> </div> 
                                   </div> ` : ""}

                                </div> `
        if (checkedDataValues.length == 1) {
            if (item ?.DataType == 1 || item ?.DataType == 5) {
                
                if (EnableTransfer == "1") {

                
                    itemHtml += `    <div class="catalogue-shared-item" style="text-align: center; justify-content: space-evenly;  display: flex;margin-top: -10px;${ForSale}" >
                                                             <div>
                                                                    <input  class="style-ForSale-item-checkbox" onchange="handleCheckboxChange();" name="style-ForSale-checkbox" id="chkForSale_${item ?.RowIDs}" data-id="${item ?.RowIDs}" type="checkbox" data-row-id="${item ?.DataType}*${item ?.RowIDs}">
                                                                    <span class="catalogue_item-styleNo">For Sale</span>                              
                                                                </div>
                                                            <div>
                                                                 <input  class="style-Lib-item-checkbox" name="style-Lib-checkbox"  onchange="handleCheckboxChange();" type="checkbox" id="chkLib_${item ?.RowIDs}"  data-id="${item ?.RowIDs}" data-row-id="${item ?.DataType}*${item ?.RowIDs}"><span class="catalogue_item-styleNo"> Liability </span>
                                                            </div>
                                                            <div>
                                                                 <input  class="style-Reusable-item-checkbox" name="style-Reusable-checkbox"  onchange="handleCheckboxChange();" type="checkbox" id="chkReusable_${item ?.RowIDs}"  data-id="${item ?.RowIDs}" data-row-id="${item ?.DataType}*${item ?.RowIDs}"><span class="catalogue_item-styleNo"> Reusable </span>
                                                            </div>
                                                        </div> `
                }
            }
        }
        

        itemHtml += `                 </div>
                                               <input id="material_${item ?.RowID}" type="hidden" value="${item ?.Material}">
                                         </div> 
                                    `

        TotalQty += parseFloat(item.Act_LeftOver) || 0
    })



    itemHtml += `</div >`
    $('#lblTotalQty').text(TotalQty);
    return itemHtml;
}

function GenerateList(data, status) {

    if (data.length == 0) {
        let innerHtml = ` <div class="text-center text-danger">
                    <div class="empty-state-icon">📭</div>
                    <div>No Data Found</div>
                </div>`
        return innerHtml
    }

    var ForSale = "";
    let itemHtml = `<div class="catalogue-rows my-4" id="dvprintReport">`

    itemHtml += `   <table border="1" style="text-align: left !important;width: 100%;vertical-align: top;  border-color:#dee2e6; font-size:10px;border-collapse: collapse; margin-bottom: 1rem;" >
            <thead>
                <tr style="font-size:13px;">
                    <th></th>
                    <th>Fabric</th>
                    <th>Buyer</th>
                    <th>Style#</th>
                    <th>Key#</th>
                    <th>Premises</th>                   
                    <th>Width</th>
                    <th>Shipped Date</th>
                    <th>Qty</th>
                </tr>
            </thead>
            <tbody id="material_breakup_tbody">`
    var FabricName = "";
    var TotalActQty = 0;

    var GrandTotalLiabilty = 0;
    var GrandTotalOther = 0;
    var GrandTotalActQty = 0;

    data.forEach(item => {

        if (FabricName != '' && item ?.FabricName != FabricName) {
            itemHtml += `<tr >    
                        <td style="text-align: right;font-weight: bold;  padding-right:50px; font-size: 13px;  font-family: 'Segoe UI'; border-bottom-width: 1px;  padding: 4px;" colspan="9" >`

            if (parseFloat(TotalActQty) > 0)
                itemHtml += `    Total : ${TotalActQty.toLocaleString('en-IN')} `
            itemHtml += ` </td></tr>`
           
            TotalActQty = 0;
        }


        var ShipDt = ((parseFloat(item.ShippedStatus) == 2) ? "Cancelled" : (item ?.LastShippedDt || ``))
        var status = item ?.DataGroup;//(item ?.DataGroup == "Liabilty") ? "Liabilty" : "";


        itemHtml += `<tr id="rowId_${item.$id}" >                        
                        <td style="text-align: center;    font-size: .8rem;    font-family: 'Segoe UI'; border-bottom-width: 1px;  padding: 4px;">
                            <img
                                class="material_breakup_img"
                                    loading="lazy"
                                    src=${IMG_URL}Test/ImageHander.ashx?ImgID=${item ?.ImgID}
                                />        
                        </td>   
                        <td style="text-align: left; font-size: .8rem;    font-family: 'Segoe UI'; border-bottom-width: 1px;  padding: 4px;width: 200px;" >${item ?.FabricName} ${item ?.QUALITYName || ``}<br/> ${item ?.PrintName || ``} ${item ?.ColorName || ``}</td>
                        <td  style="text-align: left; font-size: .8rem;    font-family: 'Segoe UI'; border-bottom-width: 1px;  padding: 4px;" >${item ?.buyername}</td>
                        <td  style="text-align: left; font-size: .8rem;    font-family: 'Segoe UI'; border-bottom-width: 1px;  padding: 4px;" >${item ?.Style}</td>
                        <td  style="text-align: left; font-size: .8rem;    font-family: 'Segoe UI'; border-bottom-width: 1px;  padding: 4px;" >${item ?.KEY_NUMBER}</td>
                        <td  style="text-align: left; font-size: .8rem;    font-family: 'Segoe UI'; border-bottom-width: 1px;  padding: 4px;" >${item ?.Premises}</td> 
                        <td  style="text-align: left; font-size: .8rem;    font-family: 'Segoe UI'; border-bottom-width: 1px;  padding: 4px;" >${item ?.Width || ``}</td> 
                        <td  style="text-align: left; font-size: .8rem;    font-family: 'Segoe UI'; border-bottom-width: 1px;  padding: 4px;" >${ShipDt}<br/>${status}</td> 
                        <td style="text-align: right; font-size: .8rem;    font-family: 'Segoe UI'; border-bottom-width: 1px;  padding: 4px;">${item ?.Act_LeftOver}</td>                        
               </tr>`

        //DataGroup = item ?.DataGroup;
        FabricName = item ?.FabricName;

        TotalActQty += parseFloat(item ?.Act_LeftOver);


        GrandTotalLiabilty += item ?.DataGroup == "Liabilty" ? parseFloat(item ?.Act_LeftOver) : 0;
        GrandTotalOther += item ?.DataGroup != "Liabilty" ? parseFloat(item ?.Act_LeftOver) : 0;
        GrandTotalActQty += parseFloat(item ?.Act_LeftOver);

    })

    itemHtml += `<tr >    
                        <td style="text-align: right;font-weight: bold;  padding-right:50px; font-size: 13px;  font-family: 'Segoe UI'; border-bottom-width: 1px;  padding: 4px;" colspan="9" >`

    if (parseFloat(TotalActQty) > 0)
        itemHtml += `    Total : ${TotalActQty.toLocaleString('en-IN')} `
    itemHtml += ` </td></tr>`

    itemHtml += `<tr >    
                        <td style="text-align: right;font-weight: bold;  padding-right:50px; font-size: 13px;  font-family: 'Segoe UI'; border-bottom-width: 1px;  padding: 4px;" colspan="8" > `

    if (parseFloat(GrandTotalLiabilty) > 0)
        itemHtml += `    Liabilty :<br/> `
    if (parseFloat(GrandTotalOther) > 0)
        itemHtml += `    Other :<br/> `
    if (parseFloat(GrandTotalActQty) > 0)
        itemHtml += `    Grand Total :`

    itemHtml += `      </td>  <td style="text-align: right;font-weight: bold;   font-size: 13px;  font-family: 'Segoe UI'; border-bottom-width: 1px;  padding: 4px;">      `
    if (parseFloat(GrandTotalLiabilty) > 0)
        itemHtml += `${GrandTotalLiabilty.toLocaleString('en-IN')}<br/> `
    if (parseFloat(GrandTotalOther) > 0)
        itemHtml += `${GrandTotalOther.toLocaleString('en-IN')}<br/> `
    if (parseFloat(GrandTotalActQty) > 0)
        itemHtml += `${GrandTotalActQty.toLocaleString('en-IN')} `

    itemHtml += `       </td>       </tr>`

    itemHtml += `   </tbody>  </table > `


    itemHtml += `</div >`

    return itemHtml;
}

export function creatingFabricCatalogueItems(data, status, GroupStyle) {
    debugger
    fetchedData = data
    type = status
     
    var ForSale = "";
    let itemHtml = ``;


    if (GroupStyle == "Y") {
        itemHtml = GenerateGrid(data, status);
    }
    // new changes 
    else if (GroupStyle == "TableView") {
        itemHtml = TableView(data);
    }
    else{
        itemHtml = GenerateList(data, status);
    }

    catalogueItemsSection.innerHTML = itemHtml
     
    setTimeout(() => {
        handleCheckBox()
        handleZoomImg()
        handleSaveReusableButtonView()
        handleSaveForSaleButtonView()
        handleSaveLibButtonView()
    }, 200)
     
    initialLoad()
}

let checkedFabricRowId = [];
let checkedSaveReusableFabricRowId = [];
let checkedSaveForSaleFabricRowId = [];
let checkedSaveLibFabricRowId = [];

function handleCheckBox() {
    
    let checkCount = 0;
    let allCheckBoxes = document.querySelectorAll(".style-catalogue-item-checkbox")
    
    allCheckBoxes.forEach(el => {
        el.addEventListener("change", function () {
            let checkedCheckboxes = document.querySelectorAll(".style-catalogue-item-checkbox:checked");
            let uncheckedCheckboxes = document.querySelectorAll(".style-catalogue-item-checkbox:not(:checked)");
            if (this.checked) {
                checkCount = checkCount + 1
                checkedFabricRowId.push(this.getAttribute("data-row-id"))

            } else {
                checkCount = checkCount - 1
                checkedFabricRowId = checkedFabricRowId.filter(el => el !== this.getAttribute("data-row-id"))
            }
            let checkedData = fetchedData.filter(rowData => {
                if (checkedFabricRowId.find(el => {
                    let elValues = el.split("*")
                    if (elValues[0] == rowData ?.DataType && elValues[1] == rowData ?.RowID) {
                        return rowData
                    }
                })) {
                    return rowData
                }
            })
            if (checkCount > 0 || checkedCheckboxes.length > 0) {
                $("#previewSelectedItem").show()
                $("#PrintSwatchSelectedItem").show()
                $(".select-all-fabric").show()

            } else {
                $("#previewSelectedItem").hide()
                $("#PrintSwatchSelectedItem").hide()
            }
            if (uncheckedCheckboxes.length > 0) {
                $('#select-all-fabric-chk').prop('checked', false);
            }

            selecteDataArr = checkedData
            var result = gettingPrintableData(checkedData)
            console.log(result)
            gettingPrintableSwatchData(checkedData)
        })
    })
}

function handleZoomImg() {
    $(zoomedImgCloseBtn).click(function () {
        zoomedImgContainer.classList.add("d-none")
    })
    $(".catalogue_item-img-container").on("click", function (e) {

        let clickedImg = this.querySelector(".catalogue_item-img")
        zoomedImg.src = clickedImg.src
        zoomedImgContainer.classList.remove("d-none")
        zoomedStyleDetailContainer.style.display = "none"

    })
}

function handleSaveReusableButtonView() {

    let checkCount = 0;
    let allCheckBoxes = document.querySelectorAll(".style-Reusable-item-checkbox")
    allCheckBoxes.forEach(el => {
        el.addEventListener("change", function () {
            if (this.checked) {
                checkCount = checkCount + 1
                checkedSaveReusableFabricRowId.push(this.getAttribute("data-row-id"))

                var rowid = this.getAttribute("data-id")
                var rowDatavalue = this.getAttribute("data-row-id").split("*");
                $("#chkLib_" + rowid).prop('checked', false);
                $("#chkForSale_" + rowid).prop('checked', false);

                selectDataSaveForSaleArr = selectDataSaveForSaleArr.filter(item => item !== rowDatavalue[1]);
                selectDataSaveLibArr = selectDataSaveLibArr.filter(item => item !== rowDatavalue[1]);

                checkedSaveLibFabricRowId = checkedSaveLibFabricRowId.filter(el => el !== rowDatavalue);
                checkedSaveForSaleFabricRowId = checkedSaveForSaleFabricRowId.filter(el => el !== rowDatavalue);

            } else {
                checkCount = checkCount - 1
                checkedSaveReusableFabricRowId = checkedSaveReusableFabricRowId.filter(el => el !== this.getAttribute("data-row-id"))
            }

            let checkedData = fetchedData.filter(rowData => {
                if (checkedSaveReusableFabricRowId.find(el => {
                    let elValues = el.split("*")
                    if (elValues[0] == rowData ?.DataType && elValues[1] == rowData ?.RowIDs) {
                        return rowData.RowIDs
                    }
                })) {
                    return rowData.RowIDs
                }
            })


            selectDataSaveReusableArr = checkedData.map(item => item.RowIDs);

            if (selectDataSaveReusableArr.length > 0 || selectDataSaveForSaleArr.length > 0 || selectDataSaveLibArr.length > 0) {
                $("#btnSave").show()

            } else {
                $("#btnSave").hide()
            }
        })
    })
}

function handleSaveForSaleButtonView() {

    let checkCount = 0;
    let allCheckBoxes = document.querySelectorAll(".style-ForSale-item-checkbox")
    allCheckBoxes.forEach(el => {
        el.addEventListener("change", function () {
            if (this.checked) {
                checkCount = checkCount + 1
                checkedSaveForSaleFabricRowId.push(this.getAttribute("data-row-id"))

                var rowid = this.getAttribute("data-id")
                var rowDatavalue = this.getAttribute("data-row-id").split("*");
                $("#chkLib_" + rowid).prop('checked', false);
                $("#chkReusable_" + rowid).prop('checked', false);

                selectDataSaveLibArr = selectDataSaveLibArr.filter(item => item !== rowDatavalue[1]);
                checkedSaveLibFabricRowId = checkedSaveLibFabricRowId.filter(el => el !== rowDatavalue);

                selectDataSaveReusableArr = selectDataSaveReusableArr.filter(item => item !== rowDatavalue[1]);
                checkedSaveReusableFabricRowId = checkedSaveReusableFabricRowId.filter(el => el !== rowDatavalue);

            } else {
                checkCount = checkCount - 1
                checkedSaveForSaleFabricRowId = checkedSaveForSaleFabricRowId.filter(el => el !== this.getAttribute("data-row-id"))
            }
            let checkedData = fetchedData.filter(rowData => {
                if (checkedSaveForSaleFabricRowId.find(el => {
                    let elValues = el.split("*")
                    if (elValues[0] == rowData ?.DataType && elValues[1] == rowData ?.RowIDs) {
                        return rowData.RowIDs
                    }
                })) {
                    return rowData.RowIDs
                }
            })


            selectDataSaveForSaleArr = checkedData.map(item => item.RowIDs);

            if (selectDataSaveReusableArr.length > 0 || selectDataSaveForSaleArr.length > 0 || selectDataSaveLibArr.length > 0) {
                $("#btnSave").show()

            } else {
                $("#btnSave").hide()
            }
        })
    })
}

function handleSaveLibButtonView() {

    let checkCount = 0;
    let allCheckBoxes = document.querySelectorAll(".style-Lib-item-checkbox")
    allCheckBoxes.forEach(el => {
        el.addEventListener("change", function () {
            if (this.checked) {
                checkCount = checkCount + 1
                checkedSaveLibFabricRowId.push(this.getAttribute("data-row-id"))
                var rowDatavalue = this.getAttribute("data-row-id").split("*");
                var rowid = this.getAttribute("data-id")

                $("#chkForSale_" + rowid).prop('checked', false);
                $("#chkReusable_" + rowid).prop('checked', false);
                selectDataSaveForSaleArr = selectDataSaveForSaleArr.filter(item => item !== rowDatavalue[1]);
                checkedSaveForSaleFabricRowId = checkedSaveForSaleFabricRowId.filter(el => el !== rowDatavalue)


                selectDataSaveReusableArr = selectDataSaveReusableArr.filter(item => item !== rowDatavalue[1]);
                checkedSaveReusableFabricRowId = checkedSaveReusableFabricRowId.filter(el => el !== rowDatavalue);

            } else {
                checkCount = checkCount - 1
                checkedSaveLibFabricRowId = checkedSaveLibFabricRowId.filter(el => el !== this.getAttribute("data-row-id"))
            }

            let checkedData = fetchedData.filter(rowData => {
                if (checkedSaveLibFabricRowId.find(el => {
                    let elValues = el.split("*")
                    if (elValues[0] == rowData ?.DataType && elValues[1] == rowData ?.RowIDs) {
                        return rowData
                    }
                })) {
                    return rowData
                }
            })
           
            selectDataSaveLibArr = checkedData.map(item => item.RowIDs);

            if (selectDataSaveReusableArr.length > 0 || selectDataSaveForSaleArr.length > 0 || selectDataSaveLibArr.length > 0) {

                $("#btnSave").show()
                console.log('LinilityData', selectDataSaveLibArr)

            } else {
                $("#btnSave").hide()
            }
        })
    })
}

function handleCheckboxChange() {

    handleSaveReusableButtonView()
    handleSaveForSaleButtonView()
    handleSaveLibButtonView()
}

btnPrint.addEventListener("click", function () {
 
    var ReportName = "Report"
    var panel = document.getElementById("dvprintReport");
    var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
    printWindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head>');
    printWindow.document.write(' <style> @page    {   size:  auto;      margin: 5mm;margin-left: 17mm;   }');
    printWindow.document.write(' .InHead {      padding-left: 3px;   }');
    printWindow.document.write(' .InHeadright {   text-align: right;        padding-right: 3px;    }');
    printWindow.document.write(' .material_breakup_img {        height: 50px;        width: 100px;        object-fit: fill;        padding: 0;        margin: 0;}  ');
    printWindow.document.write(' table { padding: 0.5rem 0.5rem;  background-color: #fff;  border-bottom-width: 1px; }');
    printWindow.document.write(' @media screen {  .myButtons {  visibility: visible;        }    }');
    printWindow.document.write('@media print {    .myButtons {  visibility: hidden; }    }   .TblClass td{    padding-left:5px;   padding-right:5px;}');
    printWindow.document.write('</style><title>' + ReportName + '</title>');
    printWindow.document.write('</head><body>');
    printWindow.document.write(panel.innerHTML);
    printWindow.document.write('</body></html>');
    setTimeout(function () {
        printWindow.print();
    }, 500);
   
    $("#BtnPrint").show();

})
 
btnSave.addEventListener("click", function () {

    const dataValue = document.querySelector('.fabric-status-active').getAttribute('data-value');
    const _FabricStockcomplied = {
        MarkForSale: selectDataSaveForSaleArr.join(','),
        MarkForlib: selectDataSaveLibArr.join(','),
        MarkReusable: selectDataSaveReusableArr.join(','),
        DataType: dataValue
    };

    fetch(`${APIURL}/FabricDetail/UpdateForSale`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(_FabricStockcomplied)
    })
        .then(response => {
            if (!response.ok) {
                throw new Error(`HTTP error! Status: ${response.status}`);
            }
            return response.json();
        })
        .then(data => {
            alert(data);
            console.log("Success:", data);
        })
        .catch(error => {
            console.error("Error:", error);
        });
});
 
previewSelectedBtn.addEventListener("click", function () {
    selectedStylePreviewContainer.style.display = "block"
    printableIframe.style.display = "block"
})
 
selectedStylePrevCloseBtn.addEventListener("click", function () {
    selectedStylePreviewContainer.style.display = "none"

})

PrintSwatchSelectedBtn.addEventListener("click", function () {
    selectedSwatchContainer.style.display = "block"
    printableiframeSwatch.style.display = "block"
})
 
selectedSwatchCloseBtn.addEventListener("click", function () {
    selectedSwatchContainer.style.display = "none"

})

$("#select-all-fabric-chk").on("change", function () {
    let allCheckBoxes = document.querySelectorAll(".style-catalogue-item-checkbox")

    if (this.checked) {

        allCheckBoxes.forEach(el => {
            if (checkedFabricRowId.find(id => id != el.getAttribute("data-row-id"))) {
                checkedFabricRowId.push(el.getAttribute("data-row-id"))

            }
            el.checked = true
        })

        $("#previewSelectedItem").show();
        $("#PrintSwatchSelectedItem").show();
        
        gettingPrintableData(fetchedData);
        gettingPrintableSwatchData(fetchedData);
    } else {
        allCheckBoxes.forEach(el => el.checked = false)
        checkedFabricRowId = []
        $("#previewSelectedItem").hide()
        $("#PrintSwatchSelectedItem").hide()

        gettingPrintableData([])
        gettingPrintableSwatchData([])
    }
})

function initialLoad() {
    $("#fab_sub-filter1").hide()
    $(".date-range").hide() 
    $("#addInNotfBtn").hide()
    $("#fabric_filter-check").prop("checked", false); 
    $(".style-filter").hide()
    $(".fabric-filter").show()
    $(".fab-types").show()
    $(".fabric-date").hide()
    $("#exportExcelBtn").hide()
    $("#btnSave").hide() 
}

$("#exportExcelBtn").on("click", function (e) {
    if (selecteDataArr.length > 0) {
        exportToExcel(e, "", selecteDataArr, `FabricReport${new Date().getTime()}`)
    } else {
        exportToExcel(e, "", fetchData, `FabricReport${new Date().getTime()}`)
    }

    selecteDataArr = []
})
  
function fabricDetailBreakup(dataType, rowId, fabricId, colorId, printId, qualityId, event) {
    
    if (event.target.classList.contains("catalogue_item-img") || event.target.classList.contains("style-catalogue-item-checkbox")
        || event.target.classList.contains("style-ForSale-item-checkbox") || event.target.classList.contains("style-Lib-item-checkbox")
        || event.target.classList.contains("style-Reusable-item-checkbox")) {
        return
    }
    toastNotification("Fabric detail is loading...", 2500)
    GetFabricReport(dataType, "", "", "", "", fabricId, printId, colorId, qualityId, "n")
        .then(data => fabricDetailBreakTable(data, rowId))
}

function fabricDetailBreakTable(data, rowId) {
    console.log("Fabric Data", data);
    materialBreakupContainer.style.display = "block";
    let fabricMaterial = $(`#material_${rowId}`).val()
    $(".material_breakup_title").html(fabricMaterial)
    var Item = $("<div>").html(fabricMaterial).text();
    materialBreakupContainerTableBody.innerHTML = data.map(item => {

        return `<tr id="rowId_${item.$id}" >
                        <input type="hidden" id="Fabric_${item.$id}" value="${item.FABRIC}" />
                        <input type="hidden" id="FabricName_${item.$id}" value="${item.FabricName}" />
                        <input type="hidden" id="print_${item.$id}" value="${item.print}" />
                        <input type="hidden" id="PrintName_${item.$id}" value="${item.PrintName}" />
                        <input type="hidden" id="Colour_${item.$id}" value="${item.Colour}" />
                        <input type="hidden" id="ColorName_${item.$id}" value="${item.ColorName}" />
                        <input type="hidden" id="Quality_${item.$id}" value="${item.Quality}" />
                        <input type="hidden" id="QUALITYName_${item.$id}" value="${item.QUALITYName}" />
                        <input type="hidden" id="KeyNo_${item.$id}" value="${item.KEY_NUMBER}" />
                        <input type="hidden" id="Style_${item.$id}" value="${item.Style}" />
                        <input type="hidden" id="StyleId_${item.$id}" value="${item.StyleId}" />
                        <input type="hidden" id="RackNo_${item.$id}" value="${item.RackNo}" />
                        <input type="hidden" id="BinNo_${item.$id}" value="${item.BinNo}" />
                        <input type="hidden" id="Width_${item.$id}" value="${item.Width}" />
                        <input type="hidden" id="Act_LeftOver_${item.$id}" value="${item.Act_LeftOver}" />
                        <input type="hidden" id="Process_${item.$id}" value="${item.Process}" />
                        <input type="hidden" id="buyername_${item.$id}" value="${item.buyername}" />
                        <input type="hidden" id="BuyerID_${item.$id}" value="${item.BuyerID}" />
                        <input type="hidden" id="UOM_${item.$id}" value="${item.UOM}" />
                        <input type="hidden" id="Import_${item.$id}" value="${item.Import}" />
                        <input type="hidden" id="Import_${item.$id}" value="${Item}" />
                        <td class="materila_breakup_img_td">
                            <img
                                class="material_breakup_img"
                                    loading="lazy"
                                    src=${IMG_URL}Test/ImageHander.ashx?ImgID=${item ?.ImgID}
                                />        
                        </td>   
                        <td>${item ?.buyername}</td>
                        <td> <span style="text-decoration: underline; color: #2491c6;cursor: pointer;" onclick="handleWindowOpen('${item ?.KEY_NUMBER}')">${item ?.Style}</span></td>
                        <td>${item ?.KEY_NUMBER}</td>
                        <td>${item ?.Premises}</td>
                        <td>${item ?.RackNo} ${item ?.BinNo}</td>
                        <td>${item ?.Width}</td>
                        <td>${item ?.GSM}</td>
                        <td>${item ?.Act_LeftOver}</td>
                        <td><a href="#"  class="btn btn-sm text-white " style="background-color:#0A6081;" onclick="SetDetailsImage('${item.$id}')" ><i class="fa-solid fa-share"></i></a></td>
               </tr>`
    }).join("")

}

function handleWindowOpen(keyNumber) {
    console.log(keyNumber)
    window.open(`/BuyerOrder/StyleDetail?Key_number=${keyNumber}`, "_blank", "width=1800,height=900,top=100,left=100")
}

$("#material_breakup_close-btn").click(function () {
    materialBreakupContainer.style.display = "none";
    materialBreakupContainerTableBody.innerHTML = ""

})
 
function SetDetailsImage(id) {
    var lblfav1 = $("#Fabric_" + id).val();
    var lblprint1 = $("#print_" + id).val();
    var lblColor1 = $("#Colour_" + id).val();
    var lblQuality1 = $("#Quality_" + id).val();
    var Process = $("#Process_" + id).val();
    var Key_Number = $("#KeyNo_" + id).val();
    var STYLE = $("#Style_" + id).val();
    var StyleId = $("#StyleId_" + id).val();
    var lblRackNo = $("#RackNo_" + id).val();
    var lblBinNo = $("#BinNo_" + id).val();
    var lblWidth = $("#Width_" + id).val();
    var Act_LeftOver = $("#Act_LeftOver_" + id).val();
    var Item = $("#FabricName_" + id).val() + $("#PrintName_" + id).val() + $("#ColorName_" + id).val() + $("#QUALITYName_" + id).val();
    var BuyerName = $("#buyername_" + id).val();
    var BuyerID = $("#BuyerID_" + id).val();
    var UOM = $("#UOM_" + id).val();
    var Import = $("#Import_" + id).val();

    var pathname = "http://" + window.location.host;
    var page = pathname + "/ExportOrder/Entry/IssueChallanUpdation/IntertransferChallan.aspx" +
        "?Fabric=" + lblfav1 +
        "&Print=" + lblprint1 +
        "&Colour=" + lblColor1 +
        "&Quality=" + lblQuality1 +
        "&KeyNumber=" + Key_Number +
        "&Style=" + StyleId +
        "&Rack=" + lblRackNo +
        "&Bin=" + lblBinNo +
        "&Width=" + lblWidth +
        "&Qty=" + Act_LeftOver +
        "&Process=" + Process +
        "&Item=" + Item +
        "&StyleNO=" + STYLE +
        "&Buyername=" + BuyerName +
        "&BuyerId=" + BuyerID +
        "&UOM=" + UOM +
        "&Import=" + Import;

    var $dialog = $('<div></div>')
        .html('<iframe style="border: 0px;" src="' + page + '" width="100%" height="100%"></iframe>')
        .dialog({
            autoOpen: false,
            modal: true,
            show: 'blind',
            hide: 'scale',
            minHeight: 500,
            height: 500,
            width: "50%",
            title: "Inter Transfer"
        });

    $dialog.dialog("open")
        .prev(".ui-dialog-titlebar")
        .css({
            "background": "#1DADE6",
            "padding-left": "15px",
            "font-family": "Calibri",
            "color": "white"
        });
}
 
window.CallParent = function () {
    document.getElementById('viewCartdata').style.display = 'block';
    GetPendingChallan(); 
}

window.CloseAllDialogs = function () {
    $(".ui-dialog-content").dialog("close");
}

function GetPendingChallan() {
    var StrTable = "";
    //var id = 1;

    $("#Tbody_Tbl_CartData").empty();
    
    $.ajax(
        {
            type: "GET",
            url: "/ProductionDashboard/GetPendingChallan",
            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            async: false,
            success: function (response) {
                var Data = JSON.parse(response);
                $.each(Data, function (i, v) {

                    StrTable += '<tr id="TR' + i + '" class="Trcl">';
                    StrTable += '<td  style="border: 1px solid black;text-align:right;font-family:Calibri;Font-size:12px !important;"><label id="LblSRNo' + i + '" ">' + (i + 1) + '</label> </td>';
                    StrTable += '<td  style="border: 1px solid black;font-family:Calibri;Font-size:12px !important;"><label id="LblItem' + i + '">' + v.Item + '</label> </td>';
                    StrTable += '<td  style="border: 1px solid black;text-align:right;font-family:Calibri;"><label id="LblQty' + i + '" >' + v.Qty + '</label> </td>';
                    StrTable += '<td  style="border: 1px solid black;text-align:right;font-family:Calibri;"><a href="#" class="btn text-white btn-sm bg-danger" onclick="DeleteunwantedItem(' + v.FabricID + ',' + v.PRINTID + ',' + v.COLOURID + ',' + v.QualityID + ',\'' + v.Process + '\');" ><i class="fa fa-trash" aria-hidden="true"></i></a>';
                    StrTable += '<input type="hidden" id="HFabricID' + i + '" value=' + v.FabricID + '>';
                    StrTable += '<input type="hidden" id="HPrintID' + i + '" value=' + v.PRINTID + '>';
                    StrTable += '<input type="hidden" id="HColourID' + i + '" value=' + v.COLOURID + '>';
                    StrTable += '<input type="hidden" id="HQualityID' + i + '" value=' + v.QualityID + '>';
                    StrTable += '<input type="hidden" id="HProcess' + i + '" value=' + v.Process + '>';
                    StrTable += '</td>';
                    StrTable += '</tr>';
                   
                });
                $("#Tbody_Tbl_CartData").append(StrTable);
            }

        });

}
 
function openModal() {
    document.getElementById("modalOverlay").classList.add("active");
}

function closeModal() {
    document.getElementById("modalOverlay").classList.remove("active");
    document.getElementById("mdlAppliedFilterd").classList.remove("active");
}
 
function OpenApliedFilterdContainer() {
   $('#Filter_dvGridListRadio').toggle();
}

$('.catalogue-page-bar-items').on('click', function () {
    let selectedCategory = $(this).attr("data-category");

    if (selectedCategory === "Fabric") {
        $('#filterTab').css("margin-top", "40px");
    } else {
        $('#filterTab').css("margin-top", "");  
    }
});
 
function DeleteunwantedItem(FabId, PrintId, ColourId, QualityId, Process) {
    $.ajax({
        url: "/ProductionDashboard/DeleteCartItem",
        type: "POST", 
        data: {
            Fabric: FabId,
            PrintId: PrintId,
            ColourId: ColourId,
            QualityId: QualityId,
            Process: Process
        },
        dataType: "json",
        success: function (response) {
            if (response.status && response.status !== "error") {
                GetPendingChallan();
            } else {
                alert("An error occurred!");
            }
        },
        error: function () {
            alert("AJAX request failed!");
        }
    });
}
 
function SaveCartRequestData() {
    showSweetAlert();
}

function ManageCartRequestData() {
   
    var Process = "Process";
    $.ajax({
        url: "/ProductionDashboard/ManageCartRequestData",
        type: "POST",
        data: {
            Process: Process
        },
        dataType: "json",
        success: function (response) {
            if (response.status && response.status !== "error") {
                alert('Cart Request Send SuccessFully !!')
                GetPendingChallan();
                closeModal();
            } else {
                alert("An error occurred!");
            }
        },
        error: function () {
            alert("AJAX request failed!");
        }
    });
}

function showSweetAlert() {
    Swal.fire({
        title: 'Are you sure?',
        text: 'Making a request for the cart? !!',
        icon: 'warning',
        showCancelButton: true,
        confirmButtonText: 'OK',
        cancelButtonText: 'Cancel'
    }).then((result) => {
        if (result.isConfirmed) {
            ManageCartRequestData();
        }
    });
}

function TableView(data, height = "740px", width = "100%") {
    debugger
    let TblHeader = "Quantity"

    if (data[0].Status == 0) {
        TblHeader = "To Be Balance"
    }

    let totalQty = 0;

    let html = `
        <style>
            .production-table-container {
                background: #ffffff;
                border-radius: 8px;
                box-shadow: 0 2px 8px rgba(0,0,0,0.1);
                overflow: hidden;
            }
            
            .production-table-wrapper {
                max-height: ${height};
                overflow-y: auto;
                overflow-x: auto; 
            }
            
            .production-table-wrapper::-webkit-scrollbar {
                width: 8px;
                height: 8px;
            }
            
            .production-table-wrapper::-webkit-scrollbar-track {
                background: #f1f1f1;
            }
            
            .production-table-wrapper::-webkit-scrollbar-thumb {
                background: rgb(10, 96, 129);
                border-radius: 4px;
            }
            
            .production-table-wrapper::-webkit-scrollbar-thumb:hover {
                background: rgb(8, 77, 103);
            }
            
            .production-table {
                width: 100%;
                border-collapse: separate;
                border-spacing: 0;
                font-size: 14px;
                margin: 0;
                table-layout: fixed; 
            }
            
            .production-table thead {
                position: sticky;
                top: 0;
                z-index: 10;
                background: linear-gradient(135deg, rgb(10, 96, 129) 0%, rgb(12, 115, 154) 100%);
            }
            
            .production-table thead th {
                padding: 14px 12px;
                font-weight: 600;
                text-align: left;
                color: #ffffff;
                border: none;
               
                font-size: 13px;
                letter-spacing: 0.3px;
                text-transform: uppercase;
                overflow: hidden;
                text-overflow: ellipsis;
              
            }
            
            .production-table thead th.text-end {
                text-align: right;
            }
            
            .production-table tbody tr {
                background: #ffffff;
                transition: all 0.2s ease;
                border-bottom: 1px solid #e8eef1;
            }
            
            
            .production-table tbody tr:nth-child(even) {
                background: #f8fbfc;
            }
            
            .production-table tbody tr:nth-child(even):hover {
                background: rgba(10, 96, 129, 0.08);
            }
            
            .production-table tbody td {
                padding: 12px;
                color: #2c3e50;
                border: none;
                font-size: 13px;
                overflow: hidden;
                text-overflow: ellipsis;
              
            }
            
            .production-table tbody td.text-end {
                text-align: right;
                font-weight: 600;
                color: #1e7b8f;
            }
             
            .table-title {
                font-size: 16px;
                font-weight: 600;
                color: #2c3e50;
            }
            
            .table-total {
                font-size: 14px;
                color: #546e7a;
            }
            
            .table-total-value {
                font-weight: 700;
                color: #1e7b8f;
                font-size: 18px;
                margin-left: 8px;
            }
            
            .empty-state {
                text-align: center;
                padding: 60px 20px;
                color: #90a4ae;
            }
            
            .empty-state-icon {
                font-size: 48px;
                margin-bottom: 16px;
                opacity: 0.5;
            }
            .empty-state {
                text-align: center;
                padding: 20px;
                color: #555;
            }

            .loader {
                
                border-top: 6px solid #3498db;
                border-radius: 50%;
                width: 40px;
                height: 40px;
                margin: 0 auto 10px auto;
                animation: spin 1s linear infinite;
            }

            @keyframes spin {
                0% { transform: rotate(0deg); }
                100% { transform: rotate(360deg); }
            }
        </style>
       
        <div style="width:${width}; margin-left:20px !important" class="production-table-container mx-2">
             
            <div class="production-table-wrapper">
                <table class="production-table " id="TblProduction">
                    <thead>
                        <tr>
                            <th width="100px" class="px-1">Premises</th>
                            <th width="240px" class="px-1">Fabric</th>
                            <th width="190px" class="px-1">Print</th>
                            <th width="210px" class="px-1">Colour</th>
                            <th width="250px" class="px-1">Quality</th>
                            <th width="100px" class="px-1">Process</th>
                            <th width="140px" class="px-1">Buyer</th>
                            <th width="140px" class="px-1">Style</th>
                            <th width="100px" class="px-1">Key No</th>                     
                            <th width="180px" class="text-end" style="padding-right:30px"> ${TblHeader}</th>
                            <th width="90px" class="px-1">UOM</th>    
                        </tr>
                    </thead>
                    <tbody> `;

    if (data.length === 0) {
        html += `
            <tr>
                <td colspan="11">
                    <div id="emptyLoader" class="empty-state">
                        <div class="loader"></div>
                        <div>Loading, please wait...</div>
                    </div>
                    <div id="noDataFound" class="empty-state" style="display:none;">
                        <div class="empty-state-icon">📭</div>
                        <div>No Data Found</div>
                    </div>
                </td>
            </tr>
        `;

        setTimeout(() => {
            let loader = document.getElementById("emptyLoader");
            let nodata = document.getElementById("noDataFound");
            if (loader && nodata) {
                loader.style.display = "none";
                nodata.style.display = "block";
            }
        }, 1500);
    }
    else {
        data.forEach(item => {
            html += `
                        <tr>
                            <td style="font-weight:bold">${item.Premises || "-"}</td>
                            <td>${item.FabricName || "-"}</td>
                            <td>${item.PrintName || "-"}</td>
                            <td>${item.ColorName || "-"}</td>
                            <td>${item.QUALITYName || "-"}</td>
                            <td>${item.Process || "-"}</td>
                            <td>${item.buyername || "-"}</td>
                            <td>${item.Style || "-"}</td>
                            <td>${item.Key_number || "-"}</td>
                            <td class="text-end" style="padding-right:30px">${item.Qty ? item.Qty.toFixed(2) : "0.000"}</td>
                            <td>${item.uom || "-"}</td>
                        </tr> `;
            totalQty += item.Qty || 0;
        });
    }

    html += `
                    </tbody>
                </table>
            </div>
        </div>
    `;

    setTimeout(() => {
        const totalElement = document.getElementById('lblTotalQty');
        if (totalElement) {
            totalElement.textContent = totalQty.toFixed(3);
        }
    }, 0);


    setTimeout(() => {
        // Destroy existing instance (important for repeated loads)
        if ($.fn.DataTable.isDataTable('#TblProduction')) {
            $('#TblProduction').DataTable().destroy();
        }

        $('#TblProduction').DataTable({
            paging: false,
            searching: false,
            info: false,
            ordering: true,
            scrollX: false, // Disable horizontal scrolling in DataTables
            autoWidth: true, // Disable automatic column width calculation
        });
    }, 50);

    return html;
}
 
window.fabricDetailBreakup = fabricDetailBreakup
window.handleWindowOpen = handleWindowOpen
window.SetDetailsImage = SetDetailsImage
window.closeModal = closeModal
window.openModal = openModal
window.handleCheckboxChange = handleCheckboxChange
window.OpenApliedFilterdContainer = OpenApliedFilterdContainer
window.DeleteunwantedItem = DeleteunwantedItem
window.SaveCartRequestData = SaveCartRequestData 

 