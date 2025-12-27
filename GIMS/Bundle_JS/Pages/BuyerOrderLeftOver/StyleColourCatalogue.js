 
const dateNow = Date.now() 

const { GetStyleColourWiseList } = await import(`/Bundle_JS/GlobalApi/buyerorderapi/allbuyerorderapi.js?v=${dateNow}`)
const { IMG_URL } = await import(`/Bundle_JS//Helper/helper.js?v=${dateNow}`)

//node selection
let catalogueItemsSection = document.getElementById("catalogue-items-box")

//zoomedImage
let zoomedImgContainer = document.getElementById("zoomed-img-container")
let zoomedImg = document.getElementById("zoomed-img")
let zoomedImgCloseBtn = document.getElementById("close-zoomed-image")
let zoomedStyleDetailContainer = document.getElementById("zoomed-style-detail-container")

let selectedStylePreviewContainer = document.getElementById("selectedPreviewContainer")
let selectedStylePrevCloseBtn = document.getElementById("selectedPrevCloseBtn")
let selectedStyleIframe = document.getElementById("selectedStylePreview")


 

//let filteredArr = []
let fetchedData = []
let statusType = 0



export function creatingStyleCatalogueItems(Key_number) {

    GetStyleColourWiseList(Key_number)
        .then(data => {

            fetchedData = [...data];
             let itemHtml = `<div class="catalogue-rows">`
            console.log(fetchedData);
            fetchedData.forEach(item => {
            
                itemHtml += `
              
                    <div class="catalogue_item-img-container" data-key="${item ?.Key_Number}" data-style="${item ?.StyleID}" data-Colour="${item ?.ColourId}" data-Print="${item ?.PrintId}"  >
                    <img
                    class="catalogue_item-img"
                        loading="lazy"
                        src="${IMG_URL}ImageGenerator/getBOMimg2.aspx?Key_number=${item.Key_Number}&Style=${item.StyleID}&Colour=${item.ColourId}&Print=${item.PrintId}&Default=1"
                    />
                    </div>
                   `
             
            })
            itemHtml += `</div >`

            catalogueItemsSection.innerHTML = itemHtml
        })

     

    setTimeout(() => {
        handleZoomImg() 
    }, 200)

    initialLoad()
}







function handleZoomImg() {
    $(zoomedImgCloseBtn).click(function () {
        zoomedImgContainer.classList.add("d-none")
    })
    $(".catalogue_item-img-container").on("click", function () {
        let url = `/StyleDetail/GarmentImageLarge?StyleId=${this.getAttribute('data-style')}&KeyNumber=${this.getAttribute('data-key')}&ColourId=${this.getAttribute('data-Colour')}&PrintId=${this.getAttribute('data-Print')}`
            selectedStylePreviewContainer.style.display = "flex"
            selectedStyleIframe.src = url
            selectedStyleIframe.style.width = `100%`
            selectedStyleIframe.style.maxWidth  = `800px`
            selectedStyleIframe.style.height = `95%`

            $(selectedStylePrevCloseBtn).on("click", function () {
                selectedStylePreviewContainer.style.display = "none"
                selectedStyleIframe.src = ""
            })
        //if (statusType == 0) {
        //} else {
        //    let clickedImg = this.querySelector(".catalogue_item-img")
        //    zoomedImg.src = clickedImg.src
        //    zoomedImgContainer.classList.remove("d-none")
        //    zoomedStyleDetailContainer.innerHTML = `
        //        <div><span>Buyer:</span> ${this.getAttribute('data-buyer')} </div>
        //        <div><span>Style:</span> ${this.getAttribute('data-style')} </div>
        //        <div><span>Quantity:</span> ${this.getAttribute('data-qty') > 0 ? this.getAttribute('data-qty') : 0 } </div>
        //        <div><span>ExFact. Date:</span> 31-May-2024</div>    
        //    `
        //}
    })


}
 

function initialLoad() {
    //$(".date-range").show()
    //$("#printable-iframe").hide()
    //$("#previewSelectedItem").hide()
    //$("#exportExcelBtn").hide()
    //$(".style-filter").show()
    //$(".fabric-filter").hide()
    //$(".fab-types").hide()
    //$(".select-all-fabric").hide()
    //$("#material_breakup_container").hide()

}
  

function handleWindowOpen(keyNumber) {
    console.log(keyNumber)
    window.open(`/BuyerOrder/StyleDetail?Key_number=${keyNumber}`, "_blank", "width=1800,height=900,top=100,left=100")

}


 
window.handleWindowOpen = handleWindowOpen

