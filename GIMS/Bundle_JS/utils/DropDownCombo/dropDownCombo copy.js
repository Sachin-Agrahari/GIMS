function creatingSearchBar(Ctrl) {
    let mainCtrl = document.getElementById(`${Ctrl}`)
   

    let searchContainer = document.createElement("div")
    searchContainer.setAttribute("id", `search-container-${Ctrl}`)
    searchContainer.setAttribute("class", `search-bar_container`)

    

    let searchBarBox = document.createElement("div")
    searchBarBox.setAttribute("class", "search-bar_box")

    let searchBarInputField = document.createElement("div")
    searchBarInputField.setAttribute("class", "search-bar_input-fields")

    let searchBarActions = document.createElement("div")
    searchBarActions.setAttribute("class", "search-bar_actions")

    let searchBarClear = document.createElement("div")
    searchBarClear.setAttribute("class", `search-bar_clear clear-${Ctrl}`)
    searchBarClear.innerHTML = `<span>&times;</span>`

    let searchBarToggleList = document.createElement("div")
    searchBarToggleList.setAttribute("class", "search-bar_open-icon")
    searchBarToggleList.setAttribute("id", `dropDownBtn-${Ctrl}`)
    searchBarToggleList.innerHTML = `<img src="../../utils/DropDownCombo/assets/down-arrow.png" alt="">`

    let searchBarInput = document.createElement("input")
    searchBarInput.setAttribute("type", "text")
    searchBarInput.setAttribute("class", "search-bar_input")
    searchBarInput.setAttribute("id", `${Ctrl}`)
    searchBarInput.setAttribute("autocomplete", "off")

    let idHiddenInput = document.createElement("input")
    idHiddenInput.setAttribute("id",`${Ctrl}-h-id`)
    idHiddenInput.setAttribute("hidden", true)

    let valueHiddenInput = document.createElement("input")
    valueHiddenInput.setAttribute("id", `${Ctrl}-h-val`)
    valueHiddenInput.setAttribute("hidden", true)

    let idValueHiddenInput = document.createElement("input")
    idValueHiddenInput.setAttribute("id", `${Ctrl}-h-iVal`)
    idValueHiddenInput.setAttribute("hidden", true)

    let searchBarResultListMainContainer = document.createElement("div")
    searchBarResultListMainContainer.setAttribute("class", "search-bar_result-list")
    searchBarResultListMainContainer.setAttribute("id", `dropDownMainContainer-${Ctrl}`)

    let searchBarResultList = document.createElement("div")
    searchBarResultList.setAttribute("class", "search-bar_result-list-container")
    searchBarResultList.setAttribute("id", `dropDownListContainer-${Ctrl}`)

    searchBarResultList.innerHTML = `<div class="no-data"><p>Sorry No Data</p></div>`

    searchContainer.appendChild(searchBarBox)
    searchContainer.appendChild(searchBarResultListMainContainer)

    searchBarBox.appendChild(searchBarInputField)
    searchBarBox.appendChild(searchBarActions)

    searchBarInputField.appendChild(searchBarInput)

    searchBarActions.appendChild(searchBarClear)
    searchBarActions.appendChild(searchBarToggleList)
    searchBarActions.appendChild(idHiddenInput)
    searchBarActions.appendChild(valueHiddenInput)
    searchBarActions.appendChild(idValueHiddenInput)

    searchBarResultListMainContainer.appendChild(searchBarResultList)
    
    mainCtrl.replaceWith(searchContainer)
}

export default function dropDownCombo(Ctrl, args) {
    creatingSearchBar(Ctrl)

    let searchBarInput = document.getElementById(`${Ctrl}`)
    // let localSearchBarInput = document.getElementById("localSearch")
    let searchBarContainer = document.getElementById(`search-container-${Ctrl}`)
    let dropdownBtn = document.getElementById(`dropDownBtn-${Ctrl}`)
    let dropDownMainContainer = document.getElementById(`dropDownMainContainer-${Ctrl}`)
    let dropDownListContainer = document.getElementById(`dropDownListContainer-${Ctrl}`)


    let selectedIDValue = []
    let selectedId = []
    let selectedValue = []


    let fetchedData = []


    args = args || {}
    args.dataType = args.dataType || "local"
    args.valueKey = args.valueKey || "DataID"
    args.textKey = args.textKey || "DataValue"
    args.dropDownHeight = args.dropDownHeight || 250
    args.dropDownWidth = args.dropDownWidth || 400
    args.localData = args.localData || []
    args.checkboxes = args.checkboxes || false
    args.url = args.url || ""
    args.autoComplete = args.autoComplete || false
    args.onChangeCallback = args.onChangeCallback || null


    dropDownListContainer.style.height = `${args.dropDownHeight-5}px`
    dropDownListContainer.style.width = `${args.dropDownWidth}px`
    dropDownMainContainer.style.height = `${args.dropDownHeight}px`
    dropDownMainContainer.style.width = `${args.dropDownWidth}px`
    searchBarContainer.style.width = `${args.dropDownWidth}px`


    if (!args.autoComplete) {
        fetchingDataOneTime("")

    }


    function mainController(searchedValue) {

        if (args.autoComplete) {
            fetchingDataAutoComplete(searchedValue)
        }

        if (!args.autoComplete) {
            fetchingDataOneTime(searchedValue)
        }

        // if (args.dataType == "local") {
        //     let droplistPrep = new Promise((resolve, reject) => {
        //         resolve(
        //             creatingDropdownItems(args.localData, searchedValue)
        //         )
        //     })

        //     droplistPrep.then(() => {
        //         handleCheckedItem()
        //         handleClickItem()
        //     })
        // }
    }

    const debounce = (func, delay) => {
        let debounceTimer
        return function () {
            const context = this
            const args = arguments
            clearTimeout(debounceTimer)
            debounceTimer
                = setTimeout(() => func.apply(context, args), delay)
        }
    }

    // for autocomplete data loading
    async function fetchingDataAutoComplete(searchValue) {


        let res = await fetch(`http://192.168.41.148//Vgems_WebApi/api/Colour/GetColours?Prefix=${searchValue}`)
        let data = await res.json()

        let fetchedData = []
        fetchedData.push(...data)

        if (searchValue.length >= 1) {
            dropDownListContainer.scrollTop = 0
            dropDownMainContainer.classList.remove("closed-dropDown")
            dropDownMainContainer.classList.add("opened-dropDown")
            dropdownBtn.innerHTML = ` <img src="../../utils/DropDownCombo/assets/up.png" alt="">`
        } else {
            $(`.clear-${Ctrl}`).hide()
            dropDownMainContainer.classList.remove("opened-dropDown")
            dropDownMainContainer.classList.add("closed-dropDown")
            dropdownBtn.innerHTML = ` <img src="../../utils/DropDownCombo/assets/down-arrow.png" alt="">`
        }

        let newProm = new Promise((resolve, reject) => {
            resolve(
                retrivingData(data, searchValue)
            )
        })
        newProm.then(() => {
            handleCheckedItem()
            handleClickItem()
        })
        if (searchValue == "") {
            return
        }
        if (!data.length) {
            selectedIDValue.push({ id: null, value: null })
            return
        }
    }

    //for one time data binding

    async function fetchingDataOneTime(searchValue) {

        let res = await fetch(args.url)
        let data = await res.json()


        let fetchedData = []
        fetchedData.push(...data)

        if (searchValue.length >= 1) {
            dropDownListContainer.scrollTop = 0
            dropDownMainContainer.classList.remove("closed-dropDown")
            dropDownMainContainer.classList.add("opened-dropDown")
            dropdownBtn.innerHTML = ` <img src="../../utils/DropDownCombo/assets/up.png" alt="">`
        } else {
            $(`.clear-${Ctrl}`).hide()
            dropDownMainContainer.classList.remove("opened-dropDown")
            dropDownMainContainer.classList.add("closed-dropDown")
            dropdownBtn.innerHTML = ` <img src="../../utils/DropDownCombo/assets/down-arrow.png" alt="">`
        }

        let newProm = new Promise((resolve, reject) => {
            resolve(
                retrivingData(data, searchValue)
            )
        })
        newProm.then(() => {
            handleCheckedItem()
            handleClickItem()
        })

        // console.log(data[0][args?.textKey])
        
        if (searchValue == "") {
            $(`#${Ctrl}`).val(data[0]?.[args?.textKey])
            return
        }

        if (!data.length) {
            selectedIDValue.push({ id: null, value: null })
            return
        }
    }


    // this function is for localSearch
    function retrivingData(data, searchedValue) {
        fetchedData = []
        fetchedData.push(...data)
        
        creatingDropdownItems(data, searchedValue)
    }

    // for creating dropdown items
    function creatingDropdownItems(data, searchedValue) {
        let getData = [...data]
        let searchedGetData = []
        let strSearchedValue = searchedValue[0]?.toLowerCase()


        if (getData.length < 1) {
            dropDownListContainer.innerHTML = `<div class="no-data"><p>Sorry No Data</p></div>`
            return
        }

        if (!args.autoComplete) {
            if (searchedValue) {
                searchedGetData = getData.map(item => {
                    if (item[args?.textKey].toLowerCase().startsWith(strSearchedValue)) {
                        return item
                    }
                }).filter(el => el !== undefined)
            } else {
                searchedGetData = getData
            }
        } else {
            searchedGetData = getData
        }

        dropDownListContainer.innerHTML = searchedGetData.map(item => {
            let haveId = selectedIDValue.find(selectItem => selectItem.id == item[args?.valueKey])
            let apiAllDataValues = item?.[args?.textKey].toLowerCase()
            let AllDataValues = item?.[args?.textKey]
            let convertedAllDataValuesToArr = AllDataValues?.split("")
            let indexOfExistSearchValue = apiAllDataValues?.indexOf(strSearchedValue)
            let highlightedSearchChar = convertedAllDataValuesToArr?.splice(indexOfExistSearchValue, strSearchedValue?.length)

            const regex = new RegExp(strSearchedValue, 'gi');
            const searchedData = AllDataValues?.replace(regex, `<span class="hl">${highlightedSearchChar.join("")}</span>`);

            return `
            <div class="search-bar_result-item">
               ${args.checkboxes ?
                    `<input id="${item[args?.valueKey]}" type="checkbox" data-id="${item[args?.valueKey]}" data-value="${item[args?.textKey]}" class="search-bar_checkBox ${Ctrl}-checkBox" ${haveId ? "checked" : ""}>
                <label for="${item[args?.valueKey]}">${searchedValue ? searchedData : item[args?.textKey]}</label>
                `
                    : `<div  data-id="${item?.[args?.valueKey]}" data-value="${item?.[args?.textKey]}" class="search-bar_checkBox ${Ctrl}-clickable">${searchedValue ? searchedData : item?.[args?.textKey]}</div>`} 
            </div>
        `
        }).join("")

    }
    // change event listener to listen check box
    function handleCheckedItem() {
        $(`.${Ctrl}-checkBox`).change(function () {
            gettingCheckedId($(this).data("id"), $(this).data("value"))
        })

    }
    // click event listener to result list iten
    function handleClickItem() {
        $(`.${Ctrl}-clickable`).click(function () {
            gettingCheckedId($(this).data("id"), $(this).data("value"))
        })

   
    }


    // to get checked or selected ids
    function gettingCheckedId(id = "", value = "") {

       

        searchBarInput.focus()
        let newSelectedData = { id, value }
        let totalValues = ""
        if (!args.checkboxes) {
            
            selectedIDValue = [newSelectedData]
            selectedId = [id]
            selectedValue = [value]

            $(`#${Ctrl}-h-id`).val(id)
            $(`#${Ctrl}-h-val`).val(value)
            $(`#${Ctrl}-h-iVal`).val(id+ ":" +value)
            

        } else {
            if ((selectedIDValue.find(selectId => selectId.id == id))) {
                let filteredArr = selectedIDValue.filter(selectId => {
                    return selectId.id !== id;
                })
                selectedIDValue = []
                selectedId = []
                selectedValue = []
                selectedIDValue = filteredArr
                selectedId = filteredArr.map(el => el.id)
                selectedValue = filteredArr.map(el => el.value)
                $(`#${Ctrl}-h-id`).val(selectedId)
                $(`#${Ctrl}-h-val`).val(selectedValue)
                $(`#${Ctrl}-h-iVal`).val([...filteredArr])
            }
            else if (!(selectedIDValue.find(selectId => selectId.id == id))) {
                selectedIDValue.push(newSelectedData)
                selectedId.push(id)
                selectedValue.push(value)

                $(`#${Ctrl}-h-id`).val( $(`#${Ctrl}-h-id`).val() + "," +id)
                $(`#${Ctrl}-h-val`).val([$(`#${Ctrl}-h-val`).val() + "," +value])
                $(`#${Ctrl}-h-iVal`).val(   $(`#${Ctrl}-h-iVal`).val() + " , " +[id +" : "+value])

                
            }
        }


        if (selectedIDValue.length >= 1) {
            selectedIDValue.forEach(el => {
                if (el.value !== null) {
                    totalValues += `${el.value},`
                }
            })
        }
        else {
            totalValues = ""
        }

        if (selectedIDValue.length >= 1) {
            $(`.clear-${Ctrl}`).show()
        } else {
            $(`.clear-${Ctrl}`).hide()
        }

     
        $(`#${Ctrl}`).val(totalValues)
        

        args.onChangeCallback(selectedId,selectedValue)


    }

    searchBarInput.addEventListener("input", debounce(function () {

        let allSearchInputValue = this.value.split(",")
        selectedIDValue = selectedIDValue.filter(el => allSearchInputValue.includes(el.value))
        let lastValue = this.value.split(",").slice(-1)

        dropDownMainContainer.classList.add("opened-dropDown")
        dropdownBtn.innerHTML = ` <img src="../../utils/DropDownCombo/assets/up.png" alt="">`
        if (lastValue.join("").length >= 1) {

            mainController(lastValue)
            // mainController("local", lastValue, localData, false, "id", "name")
            return
        } else {
            mainController("")
        }
    }, 500))



    // localSearchBarInput.addEventListener("input", function () {
    //     let localSearchValue = `${this.value}`
    //     let filteredArr = fetchedData.map(el => {
    //         let elValue = `${el.DataValue}`
    //         if (elValue.toLowerCase().match(localSearchValue.toLowerCase())) {
    //             return el
    //         }
    //     }).filter((el) => el !== undefined)
    //     creatingDropdownItems(filteredArr, this.value, "DataID", "DataValue")
    //     handleCheckedItem()
    // })

    dropdownBtn.addEventListener("click", function (e) {
        e.stopPropagation()

        if (!dropDownMainContainer.classList.contains("opened-dropDown")) {
            dropDownMainContainer.classList.remove("closed-dropDown")
            dropDownMainContainer.classList.add("opened-dropDown")
            this.innerHTML = ` <img src="../../utils/DropDownCombo/assets/up.png" alt="">`
        } else {
            dropDownMainContainer.classList.replace("opened-dropDown", "closed-dropDown")
            this.innerHTML = ` <img src="../../utils/DropDownCombo/assets/down-arrow.png" alt="">`
        }
    })

    window.addEventListener('click', function (e) {
        e.stopPropagation()
        if (document.getElementById(`search-container-${Ctrl}`).contains(e.target)) {
            dropDownMainContainer.classList.remove("closed-dropDown")
            dropDownMainContainer.classList.add("opened-dropDown")
            dropdownBtn.innerHTML = ` <img src="../../utils/DropDownCombo/assets/up.png" alt="">`
        } else {
            dropDownMainContainer.classList.remove("opened-dropDown")
            dropDownMainContainer.classList.add("closed-dropDown")
            dropdownBtn.innerHTML = ` <img src="../../utils/DropDownCombo/assets/down-arrow.png" alt="">`
        }
    })

    $(`.clear-${Ctrl}`).click(function (e) {
        e.stopPropagation()
        selectedIDValue = []
        selectedId = []
        selectedValue = []
        $(searchBarInput).val("")
        mainController("")
        $(this).hide()

    })
    $(`.clear-${Ctrl}`).hide()
    // $(localSearchBarInput).hide()

    return { selectedIDValue, selectedId, selectedValue }

}




// <input type="text" value="${item?.[args?.valueKey]}" hidden>