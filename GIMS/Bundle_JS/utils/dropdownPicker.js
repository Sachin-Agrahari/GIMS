export  function dropdownPicker(elem, selectedelem, input = undefined){

    console.log(elem, selectedelem, input)
  
  if(!elem || !selectedelem ) return  
  
  let allSelectedElem = [...selectedelem]
  allSelectedElem.forEach((el)=>{
    el.addEventListener("click",function(){
      elem.innerText  = this.innerText
     input ?  input.value = this.innerText : null
        })
  })
  
}