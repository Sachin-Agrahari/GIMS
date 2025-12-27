import { APIURL, IMG_URL } from "/Bundle_JS/Helper/helper.js"

export function buyerOrderLeftOver(keyNumber, matType) {
    $("#buyerOrderLeftOver-grid").jqGrid({
        datatype: "json",
        url: `${APIURL}/BuyerOrder/BuyerOrderLeftOverData?KeyNumber=${keyNumber}&MatType=${matType}`,
        colModel: [
            { label: 'Fabric/Accessory', name: 'Item', index: "Item", width: 300, resizable: false, sortable: false },
            {
                label: 'Process', name: '', index: '', width: 200, resizable: false, formatter: function (cellVal, options, rowObject) {
                    return `<span>${rowObject ?.StyleNo} <br> ${rowObject ?.Process}  </span>`
                }
            },
            { label: 'Received  ', name: 'Grn_Fresh_Qty', width: 100, index: 'Grn_Fresh_Qty', resizable: false, sortable: false, align: "end" },
            { label: 'Consumed ', name: 'Issue_Qty', width: 100, index: 'Issue_Qty', resizable: false, sortable: false, align: "end" },
            { label: 'Difference ', name: 'diff_Qty', width: 100, index: 'diff_Qty', resizable: false, sortable: false, align: "end", hidden: true, },

            {
                label: 'Leftover ', name: '', index: '', width: 100, resizable: false, sortable: false, align: "end", formatter: function (cellVal, options, rowObject) {
                    return `<span style="text-decoration:underline; cursor:pointer" onclick="handleLeftOverQtyClick(${options.rowId})">${rowObject ?.Qty_In_Stock}</span>`

                }
            },
            {
                label: 'Act. Left Over', name: '', index: '', width: 150, resizable: false, sortable: false, formatter: function (cellVal, options, rowObject) {
                    return `<input class="w-100 text-end" id="leftOver-txt-${options.rowId}" value="${rowObject.ActLeftOver}" type="text" onblur="handleActualLeftOverDifference(${options.rowId})">`
                }
            }, {
                label: 'Difference', name: '', index: '', width: 100, resizable: false, sortable: false, formatter: function (cellVal, options, rowObject) {
                    return `<span id="diff-${options.rowId}">0</span>`
                },
                align: "end",

            },
            {
                label: 'Remark', name: '', index: '', width: 150, resizable: false, sortable: false, formatter: function (cellVal, options, rowObject) {
                    return `<input class="w-100" type="text" id="remark-txt-${options.rowId}" value="${rowObject.Mat_Remarks}" oninput="handleRemarks(${options.rowId})">`
                }
            },
            {
                label: 'act_leftOver_Qty', name: 'act_leftOver_Qty', index: 'act_leftOver_Qty', resizable: false, sortable: false, hidden: true
            }, {
                label: 'Qty_In_Stock', name: 'Qty_In_Stock', index: 'Qty_In_Stock', resizable: false, sortable: false, hidden: true
            },
            {
                label: 'Remarks', name: 'remarksVal', index: 'remarksVal', resizable: false, sortable: false, hidden: true
            },
            {
                label: 'Key_Number', name: 'Key_Number', index: 'Key_Number', resizable: false, sortable: false, hidden: true
            },
            {
                label: 'Style', name: 'Style', index: 'Style', resizable: false, sortable: false, hidden: true
            }, {
                label: 'materialtype', name: 'materialtype', index: 'materialtype', resizable: false, sortable: false, hidden: true
            },
            {
                label: 'MaterialID', name: 'MaterialID', index: 'MaterialID', resizable: false, sortable: false, hidden: true
            },
            {
                label: 'ColorID', name: 'ColorID', index: 'ColorID', resizable: false, sortable: false, hidden: true
            },
            {
                label: 'PrintID', name: 'PrintID', index: 'PrintID', resizable: false, sortable: false, hidden: true
            },
            {
                label: 'Size', name: 'Size', index: 'Size', resizable: false, sortable: false, hidden: true
            },
            {
                label: 'Import', name: 'Import', index: 'Import', resizable: false, sortable: false, hidden: true
            },
            {
                label: 'AccType', name: 'AccType', index: 'AccType', resizable: false, sortable: false, hidden: true
            },
            {
                label: 'QualityID', name: 'QualityID', index: 'QualityID', resizable: false, sortable: false, hidden: true
            },
            {
                label: 'ConUOM', name: 'ConUOM', index: 'ConUOM', resizable: false, sortable: false, hidden: true
            },
            {
                label: 'ID', name: 'ID', index: 'ID', resizable: false, sortable: false, hidden: true
            },
            {
                label: 'Rate', name: 'Rate', index: 'Rate', resizable: false, sortable: false, hidden: true
            },
            {
                label: 'prcs', name: 'Process', index: 'Process', resizable: false, sortable: false, hidden: true
            },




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
        width: 1100,
        height: window.innerHeight - 150,
        rowNum: 50,
    })


}


function handleActualLeftOverDifference(rowId) {
    let leftOverTxtVal = parseInt($(`#leftOver-txt-${rowId}`).val())
    let rowData = $("#buyerOrderLeftOver-grid").jqGrid("getRowData", rowId)


    console.log(leftOverTxtVal)

    if (!leftOverTxtVal) {
        $(`#diff-${rowId}`).html(`0`)
        $(".qtyIssue-frame-container").css("display", "none")
        $("#qtyIssue-iframe").prop("src", "")
        $("#buyerOrderLeftOver-grid").jqGrid('setCell', rowId, 'diff_Qty', "");
    }
    $("#buyerOrderLeftOver-grid").jqGrid('setCell', rowId, 'act_leftOver_Qty', leftOverTxtVal);
    if (!isNaN(leftOverTxtVal)) {
        let differenceNum = 0

        if (leftOverTxtVal > 0 && leftOverTxtVal <= rowData ?.Qty_In_Stock) {
            differenceNum = Number(rowData ?.Qty_In_Stock) - leftOverTxtVal

        } else {
            if (leftOverTxtVal > rowData ?.Qty_In_Stock || leftOverTxtVal < 0) {
                alert("Please enter valid leftover")
            }
            $(`#leftOver-txt-${rowId}`).val("")

            differenceNum = 0
        }



        $(`#diff-${rowId}`).html(`${differenceNum}`)
        if (differenceNum > 0 && leftOverTxtVal <= rowData ?.Qty_In_Stock) {
            $(".qtyIssue-frame-container").css("display", "block")
            $(".qtyIssue-frame-container").css("height", "500px")
            $(".qtyIssue-frame-container").css("width", "650px")
            if (rowData ?.materialtype == "A") {
                
                $("#qtyIssue-iframe").attr("src", `/ExportOrder/Report/LeftOverMarking/DefaultPopup.aspx?Style=${rowData ?.Style}&Key_Number=${rowData ?.Key_Number}&MatId=${rowData ?.MaterialID}&Print=${0}&ColorID=${rowData ?.ColorID}&Quality=${0}&Type=${rowData ?.materialtype}&Size=${rowData ?.Size}&AccType=${rowData ?.AccType}&Filter=&Process=${rowData ?.Process}&Import=${rowData ?.Import}&Units=${rowData ?.ConUOM}&DataID=${rowData ?.ID}&rate=${rowData ?.Rate}`)
            } else {
                $("#qtyIssue-iframe").attr("src", `/ExportOrder/Report/LeftOverMarking/DefaultPopup.aspx?Style=${rowData ?.Style}&Key_Number=${rowData ?.Key_Number}&MatId=${rowData ?.MaterialID}&Print=${rowData ?.PrintID}&ColorID=${rowData ?.ColorID}&Quality=${rowData ?.QualityID}&Type=${rowData ?.materialtype}&Size=${0}&AccType=${0}&Filter=&Process=${rowData ?.Process}&Import=${rowData ?.Import}&Units=${rowData ?.ConUOM}&DataID=${rowData ?.ID}&rate=${rowData ?.Rate}`)
            }

        } else {
            // $("#buyerOrderLeftOver-grid").jqGrid('setCell', rowId, 'act_leftOver_Qty', "");
            $(".qtyIssue-frame-container").css("display", "none")
        }

        $("#buyerOrderLeftOver-grid").jqGrid('setCell', rowId, 'diff_Qty', differenceNum);
    } else {
        $(`#leftOver-txt-${rowId}`).val("")
        $("#buyerOrderLeftOver-grid").jqGrid('setCell', rowId, 'diff_Qty', "");

    }

}

function handleRemarks(rowId) {
    let remarkVal = $(`#remark-txt-${rowId}`).val()
    if (remarkVal) {
        $("#buyerOrderLeftOver-grid").jqGrid('setCell', rowId, 'remarksVal', remarkVal);
    } else {
        $("#buyerOrderLeftOver-grid").jqGrid('setCell', rowId, 'remarksVal', "");
    }

}


function handleLeftOverQtyClick(rowId) {

    let rowData = $("#buyerOrderLeftOver-grid").jqGrid("getRowData", rowId)

    //$(".qtyIssue-frame-container").css("display", "block")
    //$(".qtyIssue-frame-container").css("height", "850px")
    //$(".qtyIssue-frame-container").css("width", "1700px")
    //$("#iframe-title").html("")

    if (rowData ?.materialtype == "A") {
        window.open(`/TandAapproval/ProcessFabricLaser.aspx?Style=${rowData ?.Style}&Key_Number=${rowData ?.Key_Number}&Fab_ID=${rowData ?.MaterialID}&PrintID=${rowData ?.PrintID}&ColorID=${rowData ?.ColorID}&QualityID=0&MType=${rowData ?.materialtype}&Size=${rowData ?.Size}&AccType=${rowData ?.AccType}&Filter=&Process=&Import=${rowData ?.Import}&Units=${rowData ?.ConUOM}`, 'popup_OCRData', 'width=1200,height=800,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')
        //$("#qtyIssue-iframe").attr("src", `/TandAapproval/ProcessFabricLaser.aspx?Style=${rowData ?.Style}&Key_Number=${rowData ?.Key_Number}&Fab_ID=${rowData ?.MaterialID}&PrintID=${rowData ?.PrintID}0&ColorID=${rowData ?.ColorID}&QualityID=0&MType=${rowData ?.materialtype}&Size=0&AccType=${rowData ?.AccType}&Filter=&Process=&Import=${rowData ?.Import}&Units=${rowData?.ConUOM}`,)
    } else {
        window.open(`/TandAapproval/ProcessFabricLaser.aspx?Style=${rowData ?.Style}&Key_Number=${rowData ?.Key_Number}&Fab_ID=${rowData ?.MaterialID}&PrintID=${rowData ?.PrintID}&ColorID=${rowData ?.ColorID}&QualityID=${rowData ?.QualityID}&MType=${rowData ?.materialtype}&Size=0&AccType=0&Filter=&Process=${rowData ?.Process}&Import=${rowData ?.Import}&Units=${rowData ?.ConUOM}`, 'popup_OCRData', 'width=1200,height=800,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')
        //$("#qtyIssue-iframe").attr("src", `/TandAapproval/ProcessFabricLaser.aspx?Style=${rowData ?.Style}&Key_Number=${rowData ?.Key_Number}&Fab_ID=${rowData ?.MaterialID}&PrintID=${rowData ?.PrintID}&ColorID=${rowData ?.ColorID}&QualityID=${rowData ?.QualityID}&MType=${rowData ?.materialtype}&Size=0&AccType=0&Filter=&Process=${rowData ?.Process}&Import=${rowData ?.Import}&Units=${rowData ?.ConUOM}`)

    }

}




$("#qtyIssue-close-btn").click(function () {
    $(".qtyIssue-frame-container").css("display", "none")
    $("#qtyIssue-iframe").prop("src", "")
})


$("#save-qty").click(function () {
    let allData = $('#buyerOrderLeftOver-grid').getGridParam('data');
    let dataForPosting = []

    allData.forEach(data => {

        let { ID, Key_Number, materialtype, Process, MaterialID, PrintID, ColorID, QualityID, Size, AccType, remarksVal, act_leftOver_Qty, Style } = data
        if (act_leftOver_Qty) {
            if ((remarksVal || "") == "") {
                alert("Enter Remark");
                return;
            }

            let newDataObject = {
                BOM_id: ID,
                Key_number: Key_Number,
                MatType: materialtype,
                Process: Process,
                FabricId: MaterialID,
                ColourId: ColorID,
                PrintId: PrintID,
                QualityID: QualityID,
                AccType: AccType,
                Size: Size,
                ActLeftOver: act_leftOver_Qty,
                Mat_Remarks: remarksVal || ""

            }
            dataForPosting.push(newDataObject)
        }
    })


    fetch("/BuyerOrder/BuyerOrderLeftOverSave", {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
        },
        body: JSON.stringify({ buyerOrderDifference: dataForPosting })
    }).then(res => console.log(res.json()))
        .catch(err => console.log(err))


})

window.handleActualLeftOverDifference = handleActualLeftOverDifference
window.handleRemarks = handleRemarks
window.handleLeftOverQtyClick = handleLeftOverQtyClick

//buyerOrderLeftOver("24-0374", "F")