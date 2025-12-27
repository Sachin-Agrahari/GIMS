import { APIURL, IMG_URL } from "/Bundle_JS/Helper/helper.js"
import { GetFabricReport } from "/Bundle_JS/GlobalApi/Style_Catalogue_Api/CATALOGUE_SRC/Get_Fabric_Report.js"

//let materialCatalogueIframeCloseBtn = document.querySelector(".material-iframe-close-btn")

let mainCatalogueContainer = document.querySelector(".main-catalogue-container")
let materialCatalogueCloseBtn = document.getElementById("material-catalogu-close-btn")
let materialCatalogueContainer = document.querySelector(".material-catalogue-container")


let allKeys = []
let allQty = []

let cummulativeQty = 0
export function MaterialMainGrid(username) {
    $("#material-main-grid").jqGrid({
        datatype: "json",
        url: `${APIURL}/Requisition_Data/RequisitionStock_Resuable?UserName=`,
        colModel: [

            {
                label: '', name: '', index: "", resizable: false, sortable: false, formatter: function (cellValue, options, rowObject) {
                    return `<input type="checkbox" disabled id="material-chk-${options.rowId}" />`
                }, align: "center", width: 45
            },
            { label: 'Req. No.', name: 'Req_no', index: "Req_no", width: 200, resizable: false, sortable: false },
            { label: 'Req. Date', name: 'Req_date', index: 'Req_date', width: 200, resizable: false, formatter: 'date', formatoptions: { srcformat: 'd M Y', newformat: 'd-M-Y' }, sortable: false },
            { label: 'Buyer', name: 'Buyer', index: 'Buyer', resizable: false, sortable: false },
            {
                label: 'Style#<br/> Key#', name: '', sortable: false, index: "", resizable: false, width: 300, formatter: function (cellvalue, options, rowObject) {
       
                    return `<div>${rowObject.Styleno} \n\n ${rowObject.Key_number}</div>`
                }
            },
            { label: 'Item', name: 'Item', index: 'Item', resizable: false, width: 400, sortable: false },
            { label: 'Process', name: 'Process', index: 'Process', resizable: false, sortable: false },
            { label: 'Order<br/>Qty', name: 'Edp_Qty', index: 'Edp_Qty', resizable: false, align: "end", sortable: false },
            { label: 'Avg.', name: 'Cut_Avg', index: 'Cut_Avg', resizable: false, align: "end", sortable: false },
            { label: "Required<br/> Qty", name: "Consumption", index: "Consumption", resizable: false, align: "end", sortable: false },
            { label: "UOM", name: "Cons_Unit", index: "Cons_Unit", resizable: false, sortable: false },
            { label: "Already<br/> Made", name: "QtyApproval", index: "QtyApproval", resizable: false, align: "end", sortable: false },
            { label: "Current", name: "Ordered_Qty", index: "Ordered_Qty", resizable: false, align: "end", sortable: false },
            { label: "Total", name: "Ordered_Qty", index: "Ordered_Qty", resizable: false, align: "end", sortable: false },
            {
                label: "", name: "", index: "", resizable: false, sortable: false, align: "center", width: 200, formatter: function (cellVal, options, rowObject) {

                    var ctr = "<select id='ddlChange-" + options.rowId + "' onchange=handleChangeEvent(" + options.rowId + ") ><option></option><option value='View Stock'>View Stock</option><option value='No Mail'>No Mail</option></select>"
                    ctr += `<br/><span style="cursor:pointer" id="chk-stock-btn-${options.rowId}" ></span>`
                    return ctr
                    //  return `<span style="cursor:pointer" id="chk-stock-btn-${options.rowId}" >View Stock </span>`
                }
            },
            { label: "Stock <br> Available", name: "AvQty", index: "AvQty", resizable: false, align: "end", sortable: false },
            { label: "Remark", name: "Remark", index: "Remark", resizable: false, align: "center", sortable: false },
            { label: "Fab_ID", name: "Fab_ID", index: "Fab_ID", resizable: false, hidden: true },
            { label: "Prn_ID", name: "Prn_ID", index: "Prn_ID", resizable: false, hidden: true },
            { label: "Clr_ID", name: "Clr_ID", index: "Clr_ID", resizable: false, hidden: true },
            { label: "Qul_ID", name: "Qul_ID", index: "Qul_ID", resizable: false, hidden: true },
            { label: "AvailableQty", name: "AvailableQty", index: "AvailableQty", resizable: false, hidden: true },
            { label: "KeyNum", name: "KeyNum", index: "KeyNum", resizable: false, hidden: true },
            { label: "sumQty", name: "sumQty", index: "sumQty", resizable: false, hidden: true },
            { label: "CompCode", name: "CompCode", index: "CompCode", resizable: false, hidden: true },
            ,


        ],
        onCellSelect: function (rowId, iCol, content, event) {
            //let { Fab_ID, Prn_ID, Clr_ID, Qul_ID } = jQuery(this).jqGrid('getRowData', rowId);

            //console.log(rowId);
            //if (iCol == 14) {
            //    mainCatalogueContainer.style.display = "block"
            //    allKeys = []
            //    allQty = []
            //    cummulativeQty = 0
            //    handleSelectedRow("", Fab_ID, Prn_ID, Clr_ID, Qul_ID, rowId)

            //}
        },
        loadonce: true,
        width: '1200px',
        height: window.innerHeight - 150,
        rowNum: 50,


        //    pager: "#fabric_reuse-main-pager",

    }).setGridWidth(Math.round($(window).width() - 50, true)).jqGrid("setGroupHeaders", {
        useColSpanStyle: true,
        groupHeaders: [
            { startColumnName: "QtyApproval", numberOfColumns: 3, titleText: "Requistion Qty" }
        ]
    });

    handleCatalogue();
}

function handleChangeEvent(rowId) {
    var Change = $("#ddlChange-" + rowId).find("option:selected").val();
    let remarkCol = $("#material-main-grid").jqGrid('getCell', rowId, 'Remark');
    $("#material-main-grid").setCell(rowId, "Remark", "", { background: 'transparent' });

    if (Change == "View Stock") {
        $("#ddlChange-" + rowId).val("").find("option:selected")
        //  $(`#ddlChange-` + rowId + ` option[value=""]`).attr("selected", true);

        let { Fab_ID, Prn_ID, Clr_ID, Qul_ID } = jQuery("#material-main-grid").jqGrid('getRowData', rowId);
        mainCatalogueContainer.style.display = "block"
        allKeys = []
        allQty = []
        cummulativeQty = 0
        handleSelectedRow("", Fab_ID, Prn_ID, Clr_ID, Qul_ID, rowId)

    }
    else if (Change == "No Mail") {
        $("#material-main-grid").jqGrid('setCell', rowId, 'AvailableQty', '');
        $("#material-main-grid").jqGrid('setCell', rowId, 'KeyNum', '');
        $("#material-main-grid").jqGrid('setCell', rowId, 'sumQty', '');
       
        $("#material-main-grid").setCell(rowId, "Remark", remarkCol, { background: "#ffd777"});

        
        $(`#chk-stock-btn-${rowId}`).html(``)
        $(`#material-chk-${rowId}`).prop("checked", true)

    }
    else {
     

        $(`#material-chk-${rowId}`).prop("checked", false);
        $(`#chk-stock-btn-${rowId}`).html(``)
    }

}

function handleSelectedRow(UserName, FabricID, PrintID, ColourID, QualityID, rowId) {
    let { AvailableQty, KeyNum, sumQty } = jQuery("#material-main-grid").jqGrid('getRowData', rowId);

    console.log(AvailableQty, KeyNum)
    if (AvailableQty.length > 0) {
        allQty = AvailableQty.split(",")
    }
    if (KeyNum.length > 0) {
        allKeys = KeyNum.split(",")
    }
    cummulativeQty = Number(sumQty)



    GetFabricReport(7, "", "", "", UserName, FabricID, PrintID, ColourID, QualityID, "N")
        .then(data => {
    
            materialCatalogueContainer.innerHTML = data.map(item => {

             
                return `

             <div class="catalogue-item">
                            <div class="d-flex justify-content-between px-1">
                                ${item ?.Premises ? `<span class="catalogue_item-styleNo">${item ?.Premises}</span>` : ""}
                                 <span class="catalogue_item-styleNo">${item ?.Process}</span>
                                 <span class="catalogue_item-styleNo">${item ?.FileIndex}</span>
                                 <input  class="style-catalogue-item-checkbox material-catalogue-checkbox"  name="style-item-checkbox"  type="checkbox" data-row-id="${item ?.RowID} " data-key="${item ?.KEY_NUMBER}"  data-qty="${item ?.Act_LeftOver}" ${(allKeys.includes(item ?.KEY_NUMBER) == true ? 'checked' : "")}>
                            </div>
                            <div class="catalogue_item-img-container fabric-img-container" >
                                <img
                                class="catalogue_item-img"
                                    loading="lazy"
                                    src=${IMG_URL}Test/ImageHander.ashx?ImgID=${item ?.ImgID}
                                />
                           </div>
                           <div class="catalogue-fabric-info">
                                 <div class="catalogue-item-material">
                                        ${item ?.Material}
                                </div>
                                <div class="catalogue-key-num">${item ?.KEY_NUMBER}  </div>
                                <div class="catalogue-fabric-qty">
                                        ${(item ?.buyername || item ?.Style) ? `<div class="catalogue-fabric-sub-qty1">
                                        ${item ?.buyername ? `<div><span>Buyer :</span> <span>${item ?.buyername }</span> </div>` : ""}
                                        ${item ?.Style ? `<div><span>Style :</span> <span>${item ?.Style}</span> </div>` : ""}                 
                                   </div>` : ""}
                                    ${(item ?.Width || item ?.GSM || item ?.Act_LeftOver) ? `<div class="catalogue-fabric-sub-qty1">
                                        ${parseInt(item ?.Width) > 0 ? `<div><span>Width:</span> <span>${item ?.Width}</span> </div>` : ""}               
                                        ${parseInt(item ?.GSM) > 0 ? `<div><span>GSM:</span> <span>${item ?.GSM}</span> </div>` : ""}                 
                                        ${parseInt(item ?.Act_LeftOver) > 0 ? `<div><span>Qty Available:</span> <span>${item ?.Act_LeftOver}</span> </div>` : ""}                 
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
                                       ${item ?.LastShippedDt ? `<div><span>Last Shipped Date:</span> <span>${item ?.LastShippedDt || ""}</span> </div>` : ""}
                                   </div>` : ""}
                                </div>
                           </div>
                     </div>
`
            }).join("")
        }).then(() => {

            handleCheckBoxInput(rowId)
        })
}


function handleCheckBoxInput(rowId) {
    let allMaterialChkBox = document.querySelectorAll(".material-catalogue-checkbox")



    allMaterialChkBox.forEach(ele => {
        ele.addEventListener("change", function () {


            if (this.checked) {
                allKeys.push(this.getAttribute("data-key"))
                allQty.push(this.getAttribute("data-qty"))
                cummulativeQty += Number(this.getAttribute("data-qty"))

                $("#material-main-grid").jqGrid('setCell', rowId, 'AvailableQty', allQty.join(","));
                $("#material-main-grid").jqGrid('setCell', rowId, 'KeyNum', allKeys.join(","));
                $("#material-main-grid").jqGrid('setCell', rowId, 'sumQty', cummulativeQty);

                $(`#chk-stock-btn-${rowId}`).html(` Stock \n  ${cummulativeQty ? cummulativeQty : ""}`)

                if (allKeys.length > 0) {
                    $(`#material-chk-${rowId}`).prop("checked", true)
                } else {
                    $(`#material-chk-${rowId}`).prop("checked", false)

                }



            } else {

                if (allKeys.includes(this.getAttribute("data-key"))) {
                    allKeys = allKeys.filter(key => key != this.getAttribute("data-key"))
                }
                if (allQty.includes(this.getAttribute("data-qty"))) {
                    allQty = allQty.filter(qty => qty != this.getAttribute("data-qty"))
                }
                cummulativeQty -= Number(this.getAttribute("data-qty"))

                $(`#chk-stock-btn-${rowId}`).html(`\n  ${cummulativeQty ? cummulativeQty : ""}`)

                if (allKeys.length > 0) {
                    $(`#material-chk-${rowId}`).prop("checked", true)
                } else {
                    $(`#material-chk-${rowId}`).prop("checked", false)

                }


                $("#material-main-grid").jqGrid('setCell', rowId, 'AvailableQty', allQty.length > 0 ? allQty.join(",") : []);
                $("#material-main-grid").jqGrid('setCell', rowId, 'KeyNum', allKeys.length > 0 ? allKeys.join(",") : []);


                $("#material-main-grid").jqGrid('setCell', rowId, 'sumQty', cummulativeQty);


            }


        })
    })

}



function handleCatalogue() {
    materialCatalogueCloseBtn.addEventListener("click", function () {



        mainCatalogueContainer.style.display = "none"
        materialCatalogueContainer.innerHTML = ""
    })
}


//function handleCheckBoxInput(event) {




//    let rowId = Number(event.target.getAttribute("data-row-id"))

//    if (event.target.checked) {
//        allKeys.push(event.target.getAttribute("data-key"))
//        allQty.push(event.target.getAttribute("data-qty"))
//        cummulativeQty += Number(event.target.getAttribute("data-qty"))

//        $("#material-main-grid").jqGrid('setCell', rowId, 'AvailableQty', allQty.join(","));
//        $("#material-main-grid").jqGrid('setCell', rowId, 'KeyNum', allKeys.join(","));
//        $("#material-main-grid").jqGrid('setCell', rowId, 'sumQty', cummulativeQty);

//        $(`#chk-stock-btn-${rowId}`).html(`View Stock \n  ${cummulativeQty ? cummulativeQty : ""}`)


//    } else {

//        if (allKeys.includes(event.target.getAttribute("data-key"))) {
//            allKeys = allKeys.filter(key => key != event.target.getAttribute("data-key"))
//        }
//        if (allQty.includes(event.target.getAttribute("data-qty"))) {
//            allQty = allQty.filter(qty => qty != event.target.getAttribute("data-qty"))
//        }
//        cummulativeQty -= Number(event.target.getAttribute("data-qty"))

//        $(`#chk-stock-btn-${rowId}`).html(`View Stock \n  ${cummulativeQty ? cummulativeQty : ""}`)
//        $("#material-main-grid").jqGrid('setCell', rowId, 'AvailableQty', allQty.length > 0 ? allQty.join(",") : []);
//        $("#material-main-grid").jqGrid('setCell', rowId, 'KeyNum', allKeys.length > 0 ? allKeys.join(",") : []);
//        $("#material-main-grid").jqGrid('setCell', rowId, 'sumQty', cummulativeQty);
//    }

//    if (allKeys.length > 0) {
//        $(`#material-chk-${rowId}`).prop("checked", true)
//    } else {
//        $(`#material-chk-${rowId}`).prop("checked", false)

//    }


//}

MaterialMainGrid()

window.handleChangeEvent = handleChangeEvent
//window.handleCheckboxInput = handleCheckBoxInput

$("#btnSave").click(function () {
    var idDetails = jQuery("#material-main-grid").getDataIDs();
    var Matstr = "";
    var ArrCount = 0;
    var GridJdata = new Array();
    var MainReq_no = "";
    var matData = "";
    var MainCompCode = "";
    for (var j = 0; j < idDetails.length; j++) {
        var rowId = idDetails[j];

        if ($(`#material-chk-${rowId}`).prop("checked")) {

            var Req_no = $('#material-main-grid').jqGrid('getCell', rowId, 'Req_no')
            var CompCode = $('#material-main-grid').jqGrid('getCell', rowId, 'CompCode')
            var Fab_ID = $('#material-main-grid').jqGrid('getCell', rowId, 'Fab_ID')
            var Prn_ID = $('#material-main-grid').jqGrid('getCell', rowId, 'Prn_ID')
            var Clr_ID = $('#material-main-grid').jqGrid('getCell', rowId, 'Clr_ID')
            var Qul_ID = $('#material-main-grid').jqGrid('getCell', rowId, 'Qul_ID')
            var KeyNum = $('#material-main-grid').jqGrid('getCell', rowId, 'KeyNum')
            var Change = $("#ddlChange-" + rowId).find("option:selected").val();
            if (MainReq_no == "") {
                MainReq_no = Req_no;
                MainCompCode = CompCode;
            }

            if (MainReq_no != Req_no ) {
                GridJdata[ArrCount] = {
                    "Req_no": MainReq_no
                    , "CompCode": MainCompCode
                    , "matData": Matstr
                }
                ArrCount += 1;
                Matstr = "";
                MainReq_no = Req_no
            }
            
            Matstr += Fab_ID + "~" + Prn_ID + "~" + Clr_ID + "~" + Qul_ID + "~" + KeyNum + "~" + Change + "@";

            //Matstr += "Req_no=" + Req_no + "~Fab_ID=" + Fab_ID + "~Prn_ID=" + Prn_ID + "~Clr_ID=" + Clr_ID + "~Qul_ID=" + Qul_ID + "~KeyNum=" + KeyNum + "@";
            // Matstr += Req_no+ "~"+  Fab_ID + "~" + Prn_ID + "~" + Clr_ID + "~" + Qul_ID + "~" + KeyNum + "@";
        }

    } 
    if (MainReq_no != "") {
        GridJdata[ArrCount] = {
            "req_no": MainReq_no
            , "CompCode": MainCompCode
            , "matData": Matstr
        } 
    }

    fetch("/Requsition/RequisitionDataResuableMailSave",
        {
            method: "POST",
            headers: {
                'Accept': 'application/json',
                'Content-Type': 'application/json'
            },
            body: `{ReqData:${JSON.stringify(GridJdata)}}`
        }).then(function (res) {
            res.json().then(parsedValue => {
                MaterialMainGrid();
               // alert(parsedValue.responseText);
            })

        })

    //alert(Matstr);
});