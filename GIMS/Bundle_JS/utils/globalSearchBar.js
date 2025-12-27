 
const dateNow = Date.now(); 

//const { GetViewData } = await import(`../pages/style_catalogue/catalogue-0.3.js?v=${dateNow}`)

//const { GetViewData } = import(`../Pages/Style_Catalogue/Catalogue-0.3?v=${dateNow}`);
import { APIURL } from "../Helper/helper.js"
import { globalModal } from "./modalFunction.js"

 

export let searchValue = []

// new changes - Add global variables to preserve style data
let preservedStyleId = null;
let preservedKeyNumber = null;
let preservedStyleNo = null;

export function globalSearchBar(ele, type, fn, userSession) {

    let searchbar = ''
    type === "style" ? searchbar += `<button
  class="btn dropdown-toggle search-btn"
  type="button"
  data-bs-toggle="dropdown"
  aria-expanded="false"
  id="style-search-btn"
>
  Style
</button>
<input type="text" value="Style" id="styleSearchSelector" hidden/>
` : ""
    searchbar += `
 <ul class="dropdown-menu slide-in-fwd-center style-search-drop w-25">
   <li class="dropdown-item">Style</li>
  <li class="dropdown-item">PO</li>
 </ul>
<div style="display:flex;align-items: center;justiy-content: center">
 <input
style="font-size: .9rem"
   type="text"
  class="form-control style-search"
  aria-label="Text input with dropdown button"
  placeholder="Search Style"
  id="searchInput"
/>
<span style="cursor: pointer;font-size: 1.5rem; display:block;color:red; font-weight: 600" id="global-search-bar-clear-btn">&times;</span>
</div>
<input id="global-style-search-keyNum" type="text" hidden />

`

    ele.insertAdjacentHTML("beforeend", searchbar)

    let searchInput = document.getElementById("searchInput")
    let dialogForm1 = document.getElementById("dialog-form1")

    searchInput.addEventListener("keydown", function (e) {
        debugger
        if (e.key !== "Enter") return

        if (!this.value) {
            alert("Please enter valid style number or key number")
            return
        } else {
            let styleTableLoader = document.getElementById("style-table-loader")
            styleTableLoader.style.display = "flex"
            globalModal(dialogForm1, 1300, 570, "Search Style...", searchTableGenerate())
            renderDataTable(this.value, fn, userSession)
            this.value = ""
        }
    })
}

function searchTableGenerate() {
    debugger
    let tableHtml = ""
    tableHtml = ` <div class="d-flex justify-content-end">
<button id="viewStyle" type="button"> View</button>
</div>
<table
id="globalStyleSearchTbl"
class="table mt-1  table-bordered  nowrap cell-border "
style="font-size: 0.8rem; width: 100% !important;"
>

</table>
`
    return tableHtml
}

function renderDataTable(inputValue, fn, userSession) {
    debugger
    let searchSelectedValue = document.getElementById("styleSearchSelector")

    $("#globalStyleSearchTbl").dataTable({
        bRetrieve: true,
        searching: true,
        serverSide: true,
        bProcessing: true,
        ajax: {
            url: `${APIURL}/BuyerOrder/SearchStyle?Style=${inputValue}&CustomStyle=&Fabric=&SearchType=${searchSelectedValue ? searchSelectedValue.value : ''}&UserName=${userSession}`,
            type: 'POST'
        },
        bPaginate: true,
        info: false,
        bFilter: true,
        pagingType: 'full_numbers',
        scrollCollapse: true,
        select: true,
        ordering: true,
        destroy: true,
        processing: true,
        columnDefs: [
            { targets: [0], className: "text-center" },
            { targets: [8, 9], className: "text-right" },
        ],
        language: {
            sSearch: "Style Search: ",
            loadingRecords: "&nbsp;",
            processing: "Loading...",
        },
        scrollY: "50vh",
        sScrollX: "100%",
        sScrollXInner: "100%",
        fixedHeader: true,
        select: {
            style: 'os',
            selector: 'td:first-child'
        },
        columns: [
            {
                title: "",
                data: null,
                defaultContent: "<input type='checkbox' class='form-controls' />"
            },
            {
                title: "Premises",
                data: "Premises",
            },
            {
                title: "#",
                data: "Key_NUmber",
            },
            {
                title: "Style",
                data: "StyleNO",
            },
            {
                title: "Buyer/Merchant",
                data: "BuyerName",
            },
            {
                title: "Brand",
                data: "BrandName",
            },
            {
                title: "Description",
                data: "DESCRIPTION",
            },
            {
                title: "Order Date",
                data: "ORDER_DATE",
            },
            {
                title: "Order Qty",
                data: "OrderQty",
            },
            {
                title: "Shipped Qty",
                data: "ShippedQty",
            },
            {
                title: "Shipped Date",
                data: "Final_Ship_Date",
            },
            {
                title: "Status",
                data: "ShippedStatus",
            },
            {
                title: "Fabric",
                data: "Item",
            },
        ],
    });

    $("#global-search-bar-clear-btn").on("click", function () {
        debugger
        $("#searchInput").val("")
        $("#global-style-search-keyNum").val("")
        // new changes - Clear preserved values
        preservedStyleId = null;
        preservedKeyNumber = null;
        fn("")
        window.location.reload()
    })
 // changed function 
    $('#viewStyle').on("click", function () {
        debugger
        let table = $("#globalStyleSearchTbl").DataTable();
        let tblData = table.rows('.selected').data();
        let arrD = []
        tblData.each(function (value, index) {
            arrD.push(value)
        });

        if (arrD.length > 0) { 
            preservedStyleId = arrD[0].StyleID;
            preservedKeyNumber = arrD[0].Key_NUmber;
            preservedStyleNo = arrD[0].StyleNO;

            $("#hdnKyNumber").val(arrD[0].Key_NUmber);
            $("#hdnStyleid").val(arrD[0].StyleID);
            $("#searchInput").val(arrD[0].StyleNO)
            $("#global-style-search-keyNum").val(arrD[0].Key_NUmber)
             
            fn(arrD[0].Key_NUmber, arrD[0].StyleID)

            fetch(`${APIURL}/BuyerOrder/SetDefaultStyle?Key_Number=${arrD[0].Key_NUmber}&LoginName=${userSession}`)
                .then(res => res.json())
                .then(reslt => console.log(reslt))

            $("#dialog-form1").dialog('close')
        }
    });

    $("#globalStyleSearchTbl").DataTable().columns.adjust().draw();
}

export function globaldataTransfer(data) {
    debugger
    return data
}
 
export function getPreservedStyleId() {
    return preservedStyleId;
}

export function getPreservedKeyNumber() {
    return preservedKeyNumber;
}

export function getpreservedStyleNo() {
    return preservedStyleNo
}
// new changes - Function to clear preserved values
export function clearPreservedValues() {
    preservedStyleId = null;
    preservedKeyNumber = null;
}

