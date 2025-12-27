function creatingSearchBar(Ctrl) {
    let mainCtrl = document.getElementById(`${Ctrl}`)
    let maiNnode = document.getElementById(`search-container-${Ctrl}`)
    if (maiNnode !== null) {
        return
    }


    let searchContainer = document.createElement("div")
    searchContainer.setAttribute("id", `search-container-${Ctrl}`)
    searchContainer.setAttribute("class", `search-bar_container`)

    let searchSelectElement = document.createElement("select")
    searchSelectElement.setAttribute("id", `${Ctrl}-select-list`)
    searchSelectElement.setAttribute("multiple", true)
    searchSelectElement.style.display = "none"

    let searchBarBox = document.createElement("div")
    searchBarBox.setAttribute("class", "search-bar_box")

    let searchBarInputField = document.createElement("div")
    searchBarInputField.setAttribute("class", "search-bar_input-fields")

    let searchBarActions = document.createElement("div")
    searchBarActions.setAttribute("class", "search-bar_actions")

    let searchBarClear = document.createElement("button")
    searchBarClear.setAttribute("class", `search-bar_clear clear-${Ctrl}`)
    searchBarClear.setAttribute("id", `clear-val-${Ctrl}`)
    searchBarClear.setAttribute("type", `button`)
    searchBarClear.innerHTML = `<span>&times;</span>`

    let searchBarToggleList = document.createElement("button")
    searchBarToggleList.setAttribute("class", "search-bar_open-icon")
    searchBarToggleList.setAttribute("id", `dropDownBtn-${Ctrl}`)
    searchBarToggleList.setAttribute("type", `button`)
    searchBarToggleList.innerHTML = `<img src="/Bundle_JS/utils/DropDownCombo/assets/down-arrow.png" alt="">`

    let searchBarInput = document.createElement("input")
    searchBarInput.setAttribute("type", "text")
    searchBarInput.setAttribute("class", "search-bar_input")
    searchBarInput.setAttribute("id", `${Ctrl}`)
    searchBarInput.setAttribute("autocomplete", "off")

    let idHiddenInput = document.createElement("input")
    idHiddenInput.setAttribute("id", `${Ctrl}-h-id`)
    idHiddenInput.setAttribute("hidden", true)

    let valueHiddenInput = document.createElement("input")
    valueHiddenInput.setAttribute("id", `${Ctrl}-h-val`)
    valueHiddenInput.setAttribute("hidden", true)

    let idValueHiddenInput = document.createElement("input")
    idValueHiddenInput.setAttribute("id", `${Ctrl}-h-iVal`)
    idValueHiddenInput.setAttribute("hidden", true)

    let searchBarResultListMainContainer = document.createElement("div")
    searchBarResultListMainContainer.setAttribute("class", "search-bar_result-list closed-dropDown")

    searchBarResultListMainContainer.setAttribute("id", `dropDownMainContainer-${Ctrl}`)

    let searchBarResultList = document.createElement("div")
    searchBarResultList.setAttribute("class", "search-bar_result-list-container")
    searchBarResultList.setAttribute("id", `dropDownListContainer-${Ctrl}`)
    searchBarResultList.innerHTML = `<div class="no-data"><p>Sorry No Data</p></div>`


    searchContainer.insertAdjacentElement("beforeend", searchBarBox)
    searchContainer.insertAdjacentElement("beforeend", searchSelectElement)
    searchContainer.insertAdjacentElement("beforeend", searchBarResultListMainContainer)

    searchBarBox.insertAdjacentElement("beforeend", searchBarInputField)
    searchBarBox.insertAdjacentElement("beforeend", searchBarActions)

    searchBarInputField.insertAdjacentElement("beforeend", searchBarInput)
    searchBarActions.insertAdjacentElement("beforeend", searchBarClear)
    searchBarActions.insertAdjacentElement("beforeend", searchBarToggleList)
    searchBarActions.insertAdjacentElement("beforeend", idHiddenInput)
    searchBarActions.insertAdjacentElement("beforeend", valueHiddenInput)
    searchBarActions.insertAdjacentElement("beforeend", idValueHiddenInput)

    searchBarResultListMainContainer.insertAdjacentElement("beforeend", searchBarResultList)
    mainCtrl.replaceWith(searchContainer)
}




export   function dropDownCombo(Ctrl, args, callBack) {
    creatingSearchBar(Ctrl)
    $(`#${Ctrl}`).val("")

    let searchBarInput = document.getElementById(`${Ctrl}`)
    // let localSearchBarInput = document.getElementById("localSearch")
    let searchBarContainer = document.getElementById(`search-container-${Ctrl}`)
    let clearBtn = document.getElementById(`clear-val-${Ctrl}`)
    let dropdownBtn = document.getElementById(`dropDownBtn-${Ctrl}`)
    let dropDownMainContainer = document.getElementById(`dropDownMainContainer-${Ctrl}`)
    let dropDownListContainer = document.getElementById(`dropDownListContainer-${Ctrl}`)
    let highLightedElement = document.querySelector(`.active-item`)

    let selectedIDValue = []
    let selectedId = []
    let selectedValue = []
    let loadDropDownInitially = true

    let rawDataArr  = []

    args = args || {}
    args.dataType = args.dataType || "local"
    args.valueKey = args.valueKey || "DataID"
    args.textKey = args.textKey || "DataValue"
    args.dropDownHeight = args.dropDownHeight || 250
    args.dropDownWidth = args.dropDownWidth || 400
    args.localData = args.localData || []
    args.disable = args.disable || false
    args.checkboxes = args.checkboxes || false
    args.url = args.url || ""
    args.autoComplete = args.autoComplete || false
    args.displayedValue = args.displayedValue || ""
    args.displayedValueArr = args.displayedValueArr || []
    args.displayedText = args.displayedText || ""
    args.displayedTextArr = args.displayedTextArr || []
  
    args.loadInitiallyCallback = args.loadInitiallyCallback || false
    args.resultListOverFlow = args.resultListOverFlow || false
    args.resultListBgColor = args.resultListBgColor || "white"
    args.resultListFontColor = args.resultListFontColor || "black"
    args.resultListHighLightedColor = args.resultListHighLightedColor || "rgb(0,140,255)"
    args.placeholder = args.placeholder || "Select..."
    args.isTyping = false
    

    dropDownListContainer.style.height = `${args.dropDownHeight - 5}px`
    dropDownListContainer.style.width = `${args.dropDownWidth}px`
    dropDownMainContainer.style.height = `${args.dropDownHeight}px`
    dropDownMainContainer.style.width = `${args.dropDownWidth}px`
    searchBarContainer.style.width = `${args.dropDownWidth}px`

    if (args.disable) {
        searchBarInput.setAttribute("disabled", true)
        dropdownBtn.setAttribute("disabled", true)
        clearBtn.setAttribute("disabled", true)

    } else {
        searchBarInput.removeAttribute("disabled")
        dropdownBtn.removeAttribute("disabled")
        clearBtn.removeAttribute("disabled", true)
    }

    if (!args.checkboxes) {
        $(`#${Ctrl}-select-list`).removeAttr("mulitple")
    }

    args.resultListOverFlow ?
        (dropDownListContainer.style.overflowY = "scroll")
        :
        (dropDownListContainer.style.overflow = "hidden")
       
   
    dropDownListContainer.style.color = args.resultListFontColor
    dropDownListContainer.style.backgroundColor = args.resultListBgColor

    function mainController(searchedValue) {
        if (args.url) {
            fetchingDataRemote(searchedValue)
        }
        fetchingDataOneTime(searchedValue)
    }

    const debounce = (func, delay) => {
        let debounceTimer
        return function () {
            const context = this
            const args = arguments
            clearTimeout(debounceTimer)
            debounceTimer = setTimeout(() => func.apply(context, args), delay)
        }
    }

    // for autocomplete data loading
    async function fetchingDataRemote(searchValue) {


        let res = await fetch(`http://192.168.41.148//Vgems_WebApi/api/Colour/GetColours?Prefix=${searchValue}`)
        let data = await res.json()


        if (searchValue.length >= 1) {
            dropDownListContainer.scrollTop = 0
            dropDownMainContainer.classList.remove("closed-dropDown")
            dropDownMainContainer.classList.add("opened-dropDown")
            dropdownBtn.innerHTML = ` <img src="/Bundle_JS/utils/DropDownCombo/assets/up.png" alt="">`
        } else {
            $(`.clear-${Ctrl}`).hide()
            dropDownMainContainer.classList.remove("opened-dropDown")
            dropDownMainContainer.classList.add("closed-dropDown")
            dropdownBtn.innerHTML = ` <img src="/Bundle_JS/utils/DropDownCombo/assets/down-arrow.png" alt="">`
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
    async function fetchingDataOneTime(searchValue = "") {
        
        let data = []

        
        
        if (args.url && args.autoComplete) {
            let res = await fetch(args.url + searchValue)
            data = await res.json()
            rawDataArr = data

       
        }
        if (args.url && !args.autoComplete) {
            let res = await fetch(args.url)
            data = await res.json()
            rawDataArr = data
       
        }
        if (args.localData.length && !args.autoComplete) {
            data = args.localData
            rawDataArr = args.localData

        }
        if (args.displayedValue != "") {
            //if (!data.length) return
            let defaultText= data.filter((el) => {
                return el[args?.valueKey] == args.displayedValue ? el[args?.textKey] : ""
            }
            )?.[0]

            
            args.displayedText = defaultText?.[args ?.textKey]

            
        }

        if (args.checkboxes && args.displayedValueArr.length) {
            console.log(args.displayedValueArr)
            args.displayedTextArr = data.filter((el) => {
                return args.displayedValueArr.includes(el[args ?.valueKey]) ? el[args ?.textKey] : []
            })
        }

        if (!$(searchBarInput).val() && !args.isTyping && !$(searchBarInput).is(":focus")) {
            if (args.checkboxes) {
                searchBarInput.placeholder = args.placeholder
            } else {
                $(searchBarInput).val(args.displayedText != "" ? args ?.displayedText : data[0] ?.[args ?.textKey]);
                if (!args.displayedValue) {
                    gettingCheckedId(data[0] ?.[args.valueKey], data[0] ?.[args ?.textKey])
                } else {
                    let selectedData = data.filter(el => el[args.valueKey] == args.displayedValue)
                    
                    if (!selectedData.length) return
                    gettingCheckedId(selectedData[0]?.[args.valueKey], selectedData[0]?.[args ?.textKey])

                }
                //gettingCheckedId(data[0] ?.[args ?.valueKey], data[0] ?.[args ?.textKey])
            }
   
        } else {
            $(searchBarInput).val($(searchBarInput).val())
        }


        if (args.checkboxes) {
            if (args.displayedValueArr.length > 0) {
                $(`#${Ctrl}-h-id`).val(args ?.displayedValueArr.join(","))
            } else {
                $(`#${Ctrl}-h-id`).val("")
            }
        } else {
            $(`#${Ctrl}-h-id`).val(args ?.displayedValue)
        }

        let newProm = new Promise((resolve, reject) => {
            resolve(
                creatingDropdownItems(data, searchValue)
            )
        })
        newProm.then(() => {
            handleCheckedItem()
            handleClickItem()
        })
        if (!data.length) {
            selectedIDValue.push({ id: null, value: null })
            return
        }

        $(`#${Ctrl}`).css("backgroundColor", "rgb(216, 242, 255")
        $(`.clear-${Ctrl}`).show()


    }

    // this function is for localSearch
    function retrivingData(data, searchedValue) {
        rawDataArr = data
        creatingDropdownItems(data, searchedValue)
    }

    // for creating dropdown items
    function creatingDropdownItems(data, searchedValue) {
        if (data.length < 1) return
        
        dropDownListContainer.innerHTML = ""
        let getData = [...data]
        let strSearchedValue = searchedValue[0]?.toLowerCase()
        if (strSearchedValue && !args.autoComplete) {
            getData = getData.map(item => {
                
                if (item[args ?.textKey].toLowerCase().includes(strSearchedValue)) {
                    return item
                }
            }).filter(el => el !== undefined)
        }

        if (data.length < 1) {
            dropDownListContainer.innerHTML = `<div class="no-data"><p>Sorry No Data</p></div>`
            return
        }


        handleDropDownListCreation(getData, strSearchedValue)

        if (args.loadInitiallyCallback && (!args.displayedValue || !args.displayedText)) {
            callBack(getData[0]?.[args.valueKey], getData[0]?.[args.textKey])
        }
        if (!args.checkboxes && args.displayedValue || args.displayedText) {
            callBack && callBack(args.displayedValue, args.displayedText)
        }

        handleHighLightItem()
        args.checkboxes && creatingSelectAllItemOption()
     
    }

    function handleDropDownListCreation(getData, strSearchedValue) {
        dropDownListContainer.innerHTML = getData.map(item => {
            
            if ((item ?.[args ?.textKey] || item ?.[args ?.valueKey]) == (null || undefined || "" || "null")) return

            let haveId = selectedIDValue.find(selectItem => selectItem.id == item[args ?.valueKey])
            if ((item ?.[args ?.textKey] || item ?.[args ?.valueKey]) == null) return;
         
            let apiAllDataValues = item ?.[args ?.textKey].toLowerCase();
            let AllDataValues = item ?.[args ?.textKey];
            let convertedAllDataValuesToArr = AllDataValues ?.split("");
            let indexOfExistSearchValue = apiAllDataValues ?.indexOf(strSearchedValue);
            let highlightedSearchChar = convertedAllDataValuesToArr ?.splice(indexOfExistSearchValue, strSearchedValue ?.length);

            const regex = new RegExp(strSearchedValue, 'gi');
            const searchedData = AllDataValues ?.replace(regex, `<span class="hl" style="color:${args.resultListHighLightedColor} !important;">${highlightedSearchChar.join("")}</span>`);

            return `
            <div class="search-bar_result-item">
               ${args.checkboxes ?
                    `
                    <div class="search-bar_checkBox">
                    <input id="${Ctrl}-${item[args ?.valueKey]}" type="checkbox" data-id="${item[args ?.valueKey]}" data-value="${item[args ?.textKey]}" class=" ${Ctrl}-checkBox ${Ctrl}-all-select" ${haveId ? "checked" : ""}>
                    <label for="${Ctrl}-${item[args ?.valueKey]}">${strSearchedValue ? searchedData : item[args ?.textKey]}</label>
                    </div>
                `
                    : `<div  data-id="${item ?.[args ?.valueKey]}" data-value="${item ?.[args ?.textKey]}" class=" ${Ctrl}-clickable">${strSearchedValue ? searchedData : item ?.[args ?.textKey]}</div>`} 
            </div>
        `
        }).join("")
    }
    //select all option
    function creatingSelectAllItemOption() {

        let html = `
        <div class="search-bar_result-item">
            <div class="search-bar_checkBox">
                <input id="selectAll" type="checkbox" data-id="allCheck"  data-value="allCheck" class="${Ctrl}-checkBox">
                <label for="">Select All</label>
            </div>
        </div>
        `
        dropDownListContainer.insertAdjacentHTML("afterbegin", html)
    }

    // change event listener to listen check box
    function handleCheckedItem() {
        let dropDownListItems = document.querySelectorAll(`.${Ctrl}-all-select`)

        $(`.${Ctrl}-checkBox`).on("change",function () {
            
            if ($(this).data("value") == "allCheck") {
                if (this.checked) {
                    dropDownListItems.forEach(el => {
                        el.checked = true
                        gettingCheckedId($(el).data("id"), $(el).data("value"))
                    })
                } else {
                    dropDownListItems.forEach(el => {
                        el.checked = false
                        gettingCheckedId($(el).data("id"), $(el).data("value"))

                    })
                }
                callBack && callBack(selectedIDValue)

            } else {
                gettingCheckedId($(this).data("id"), $(this).data("value"))
                callBack && callBack(selectedIDValue)
                if (!selectedIDValue.length) {
                    creatingDropdownItems(rawDataArr, "")
                }
                
            }

            mainController("")

            if (args.displayedValueArr.length > 0) {
                dropDownListItems.forEach(el => {
                    if (args.displayedValueArr.find(ele => ele.id == el.getAttribute("data-id"))) {
                        el.checked = true
                        gettingCheckedId($(el).data("id"), $(el).data("value"))
                    }
                })
                //callBack && callBack(selectedIDValue)
            }

        })
    
        //if (args.displayedValueArr.length > 0) {
        //    dropDownListItems.forEach(el => {
        //        if (args.displayedValueArr.find(ele => ele.id == el.getAttribute("data-id"))) {
        //            el.checked = true
        //            gettingCheckedId($(el).data("id"), $(el).data("value"))
        //        }
        //    })
        //    //callBack && callBack(selectedIDValue)
        //}

      


    }

    function handleKeyClearVal() {
        let ctrlVal = $(`#${Ctrl}`).val().split(",")
        let allVal = selectedIDValue.map(selVal => {
            if (ctrlVal.find(el => el == selVal.value.trim())) {

                return selVal
            }
        }).filter(el => el != undefined)


        selectedId = allVal.map(el => el.id)
        selectedIDValue = allVal
        creatingOptionForHiddenSelect(selectedIDValue)
        callBack && callBack(selectedIDValue)
        handleHighLightItem()

        
        //console.log(selectedIDValue)
        //console.log(ctrlVal)
    }
    // click event listener to result list iten
    function handleClickItem() {
        $(`#dropDownListContainer-${Ctrl}`).off("click").on("click", `.${Ctrl}-clickable`, function () {
            dropDownMainContainer.classList.remove("opened-dropDown")
            dropDownMainContainer.classList.add("closed-dropDown")
            $(`#${Ctrl}-h-id`).val($(this).data("id"))
            gettingCheckedId($(this).data("id"), $(this).data("value"))
            callBack && callBack($(this).data("id"), $(this).data("value"))

        });
    }

    // highilighting the selected item
    function handleHighLightItem() {
        let allOption = (args.checkboxes ? document.querySelectorAll(`#search-container-${Ctrl} .search-bar_result-item input`) : document.querySelectorAll(`#search-container-${Ctrl} .search-bar_result-item div`))
        allOption.forEach(el => {
            el.parentElement.parentElement.classList.remove("active-item")
            if (selectedId.length == 1 && selectedId.find(itm => itm == el.getAttribute("data-id"))) {
                el.parentElement.parentElement.classList.add("active-item")
            }
            else if (selectedId.length > 1 && selectedId.find(itm => itm == el.getAttribute("data-id"))) {
                el.parentElement.parentElement.classList.add("active-item")
            }
        })
    }

    // to get checked or selected ids
    function gettingCheckedId(id = "", value = "") {
        let newSelectedData = { id, value }
        let totalValues = ""
        if (!args.checkboxes) {
            selectedIDValue = [newSelectedData]
            selectedId = [id]
            selectedValue = [value]

            $(`#${Ctrl}-h-id`).val(id)
            $(`#${Ctrl}-h-val`).val(value)
            $(`#${Ctrl}-h-iVal`).val(id + ":" + value)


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

                $(`#${Ctrl}-h-id`).val($(`#${Ctrl}-h-id`).val() + "," + id)
                $(`#${Ctrl}-h-val`).val([$(`#${Ctrl}-h-val`).val() + "," + value])
                $(`#${Ctrl}-h-iVal`).val($(`#${Ctrl}-h-iVal`).val() + " , " + [id + " : " + value])
            }
        }
        if (selectedIDValue.length >= 1) {
            $(`.clear-${Ctrl}`).show()
            selectedIDValue.forEach(el => {
                if (el.value !== null) {
                    totalValues += args?.checkboxes ? `${el.value},` : `${el.value}`
                }
            })
        }
        else {
            $(`.clear-${Ctrl}`).hide()
            totalValues = ""
        }

        totalValues = totalValues.split(",").map(el => el.trim()).join(",")
        $(searchBarInput).val(totalValues)
        creatingOptionForHiddenSelect(selectedIDValue)
        handleHighLightItem()
    }

    function creatingOptionForHiddenSelect(data) {
        let newData = Array.isArray(data) ? data : [data]
        let options = newData.map(el => {
            return `<option value="${(el["id"] || el?.[args?.valueKey])}" selected="selected">${(el?.["value"] || el?.[args?.textKey])},</option>`
        }).join("")
        $(`#${Ctrl}-select-list`).html(options)

    }

    searchBarInput.addEventListener("focus", function () {
             dropDownMainContainer.classList.remove("closed-dropDown")
            dropDownMainContainer.classList.add("opened-dropDown")
        dropdownBtn.innerHTML = ` <img src="/Bundle_JS/utils/DropDownCombo/assets/up.png" alt="">`
    })

    searchBarInput.addEventListener("keyup", function (e) {
        if (e.keyCode == 8) {
            handleKeyClearVal()
        }
    })

    searchBarInput.addEventListener("input", debounce(function () {
        let allSearchInputValue = this.value.split(",")
        if (allSearchInputValue == "") {
            selectedIDValue= []
        }
        //selectedIDValue = selectedIDValue.filter(el => allSearchInputValue.includes(el.value))
        //console.log(selectedIDValue)
        let lastValue = this.value.split(",").slice(-1)
        dropDownMainContainer.classList.add("opened-dropDown")
        dropdownBtn.innerHTML = ` <img src="/Bundle_JS/utils/DropDownCombo/assets/up.png" alt="">`
        if (lastValue.join("").length >= 1) {
        
            mainController(lastValue)
            return
        } else {
            mainController("")
        }
        handleHighLightItem()
        
        // callBack && callBack(selectedIDValue)
    }, 20))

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
            this.innerHTML = ` <img src="/Bundle_JS/utils/DropDownCombo/assets/up.png" alt="">`
        } else {
            dropDownMainContainer.classList.replace("opened-dropDown", "closed-dropDown")
            this.innerHTML = ` <img src="/Bundle_JS/utils/DropDownCombo/assets/down-arrow.png" alt="">`
        }
    })

    window.addEventListener('click', function (e) {
        e.stopPropagation()
        if (!document.getElementById(`search-container-${Ctrl}`)) {
            return
        }
        if (!document.getElementById(`search-container-${Ctrl}`).contains(e.target)) {
            dropDownMainContainer.classList.remove("opened-dropDown")
            dropDownMainContainer.classList.add("closed-dropDown")
            dropdownBtn.innerHTML = ` <img src="/Bundle_JS/utils/DropDownCombo/assets/down-arrow.png" alt="">`
        }

        
    })

    $(`.clear-${Ctrl}`).click(function (e) {
        console.log(Ctrl)
        e.stopPropagation()
        selectedIDValue = []
        selectedId = []
        selectedValue = []
        $(searchBarInput).val("")
        mainController("")
        args.displayedValueArr = []
        args.displayedTextArr = []
   
        $(`#${Ctrl}-select-list`).html("")
        callBack && callBack("", "")

    })

    $(`.clear-${Ctrl}`).hide()
    if (loadDropDownInitially) {
        mainController("")
        loadDropDownInitially = false
    }
    return { selectedIDValue, selectedId, selectedValue }
}



function dataExtractor(data, dataKey) {
    if (!data.length) return []
    let onlyData = data.reduce((acc, curr) => {
        if (acc[curr ?.[dataKey]]) {
            acc[curr ?.[dataKey]] = acc[curr ?.[dataKey]]++
        } else {
            acc[curr ?.[dataKey]] = 0
        }
        return acc
    }, {})
    let allData = Object.keys(onlyData).map((el => {
        return {
            value: el,
            label: el
        }
    }))
    return allData
}

// customs checkbox

{/* <div class="search-bar_checkBox">
<label class="checkbox_container">
<input id="${item[args?.valueKey]}" data-id="${item[args?.valueKey]}" data-value="${item[args?.textKey]}" type="checkbox"  class="checkbox ${Ctrl}-checkBox" ${haveId ? "checked" : ""} >
<div class="checkmark"></div>
</label>
<span>${strSearchedValue ? searchedData : item[args?.textKey]}</span>
</div> */}