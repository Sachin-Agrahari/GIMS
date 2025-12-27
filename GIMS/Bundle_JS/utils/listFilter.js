export function filterationList(elemts, value) {
  let list = document.querySelectorAll(elemts)
  let allList = [...list]
  // let newRegxExP = new RegExp(`(^${value.toUpperCase()}|${value.toUpperCase()}$|${value.toUpperCase()} )`, "gi")
  let newRegxExP = new RegExp(`(${value.toUpperCase()})`,"gi")
  
  allList.map(item => {
    // let newRegxExP1 =  new RegExp(`(^${value.toUpperCase()}|${value.toUpperCase()}$)`, "gi")
    // if(item.textContent.toUpperCase().match(newRegxExP) && item.textContent.toUpperCase().indexOf(value.toUpperCase()) > -1){
    if (!item.textContent.toUpperCase().match(newRegxExP)) {
      item.style.display = "none"      
    } else {
      let newTxt = item.textContent.replace(newRegxExP, `<span class="hl">${value.toUpperCase()}</span>`)
      

      item.innerHTML = newTxt
      item.style.display = "block"

      $(item).enableSelection()

    }
  })

}



