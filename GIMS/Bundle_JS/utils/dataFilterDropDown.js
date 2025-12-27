

let idARR = []
export  function dataFilter(elem, data, values, ids, selection, searchEnable = true, selectedValue = "", selectedText = "", fn) {



  if (!data) return
  let allData = data

  //console.log(allData)


  let select = $(elem).selectize({
    plugins: ["restore_on_backspace", "clear_button",],
    plugins: {
      "tag_limit": { tagLimit: 2 }
    },

    persist: true,
    preload: true,
    maxItems: selection,
    maxOptions: 2000,
    scrollDuration: 500,
    valueField: ids,
    labelField: values,
    loadThrottle: 300,
    searchField: searchEnable && [values],
    mode: null,
    items: [],
    create: false,
    // placeholder:type,
    options: [

      // { dataText: "someone@gmail.com", value: "red black" },
      // { dataText: "someone-else@yahoo.com", value: "matt black" },
      // { dataText: "someondfse-else@yahoo.com", value: "black white" },
      // { dataText: "selectize@risadams.com", value: "black" },
      // { dataText: "someonfse-else@yahoo.com", value: "black 5025white" },
    ],


    render: values === "size_type" ? {

      option: function (item, escape) {
        let allS = ``
        var label = item.size_type;

        item.S1 ? allS += item.S1 + " , " : ""
        item.S2 ? allS += item.S2 + " , " : ""
        item.S3 ? allS += item.S3 + " , " : ""
        item.S4 ? allS += item.S4 + " , " : ""
        item.S5 ? allS += item.S5 + " , " : ""
        item.S6 ? allS += item.S6 + " , " : ""
        item.S7 ? allS += item.S7 + " , " : ""
        item.S8 ? allS += item.S8 + " , " : ""
        item.S9 ? allS += item.S9 + " , " : ""
        item.S10 ? allS += item.S10 + " , " : ""
        item.S11 ? allS += item.S11 + " , " : ""
        item.S12 ? allS += item.S12 + " , " : ""
        item.S13 ? allS += item.S13 + " , " : ""
        item.S14 ? allS += item.S14 + " , " : ""
        item.S15 ? allS += item.S15 + " , " : ""
        var caption = allS;




        return (
          `
            <div>
                <span class="label sizeTypeHead">
                  <span>Size Type <span class="sizeTypeArrow">&#10148;</span> </span>
                  <span class="sizeLabel">${escape(label)}</span>
                 </span> 
                ${(caption ? `<div class="sizeTypeCaption"> 
                ${escape(caption)}
            </div>
            ` : " "
          )}
            </div>`
        );
      },
    } : "",
    onBlur: values === "size_type" ? function () {
      idARR.push(this.items[0])
      passingQunatityId()

      // console.log(this.items[0])
    } : " ",

    onChange: function (value) {
      let item = this.$input[0];
      let selected_text = $(item.selectize.getItem(value)[0]).text();

      if (!value && !selected_text) return
      fn(value, selected_text);


      //if(value !== "") fn(value)
    },




    // create:true
  });



  // select[0].selectize.load(function(callback) {
  //   callback(data);
  // });
  let newD = allData.map((el) => {
    return elem.id !== "unit-ul" || elem.id !== "line-ul" ? el[ids] : el[values]
  })
  
  select[0].selectize.renderCache = {};

  select[0].selectize.clear();
  select[0].selectize.clearOptions();
  select[0].selectize.refreshOptions(false);
  select[0].selectize.addOption(data);
  select[0].selectize.addItem(data);


  if(selectedText != ""){
    selectedValue = allData.filter((el)=>{      
      return el[values] == selectedText  ?  el[ids] : ""      } 
    )[0][values];

    console.log(selectedValue)

  }


  // console.log(allData.filter((el)=>{      
  //   return el[values] == selectedText  ?  el[values] : ""      } 
  // )[0][ids]);


  // if (selectedText != "") {

  //   let newVal = allData.find((el) => {
  //     return el[values] == selectedText ? el[id] : ""
  //   }
  //   );

  //   selectedValue = newVal[id]

  // }

  select[0].selectize.setValue(selectedValue != "" ? selectedValue : newD[0]);


};

Selectize.define('tag_limit', function (options) {
  const self = this
  options.tagLimit = options.tagLimit
  this.onBlur = (function (e) {
    const original = self.onBlur

    return function (e) {
      original.apply(this, e);
      if (!e)
        return
      const $control = this.$control
      const $items = $control.find('.item')
      const limit = options.tagLimit
      if (limit === undefined || $items.length <= limit)
        return

      $items.toArray().forEach((item, index) => {
        if (index < limit)
          return
        $(item).hide()
      });

      $control.append(`<span><b>+${$items.length - limit}</b></span>`)
    };
  })()

  this.onFocus = (function (e) {
    const original = self.onFocus

    return function (e) {
      original.apply(this, e);
      if (!e)
        return
      const $control = this.$control
      const $items = $control.find('.item')
      $items.show()
      $control.find('span').remove()
    };
  })()
});

export function passingQunatityId() {
  return idARR
}
