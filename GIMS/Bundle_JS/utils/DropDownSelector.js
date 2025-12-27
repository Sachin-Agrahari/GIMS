
export function DropDownSelector(Ctrl, Data, args, DisplayedValue = "", DisplayedText = "", eventCallback = undefined) {

  if (!Data) return

  args = args || {};
  args.persist = args.persist || true;
  args.preload = args.preload || true;
  args.maxItems = args.maxItems || null;
  args.maxOptions = args.maxOptions || 2000;
  args.scrollDuration = args.scrollDuration || 500;
  args.valueField = args.valueField || "";
  args.labelField = args.labelField || "";
  args.loadThrottle = args.loadThrottle || 300;
  args.searchEnable = args.searchEnable || true;
  args.searchField = args.searchField || [];
  args.placeholder = args.placeholder || "";
  args.create = args.create || false;
  args.tagLimit = args.tagLimit || 5;
  args.dropDownWidth = args.dropDownWidth || "";
  args.selectedClass = args.selectedClass || "";
  args.defaultClassApply = args.defaultClassApply ||true
  args.activeClass = args.activeClass || "";
  args.passedOptions = args.passedOptions || []
  // args.width = args.dropDownWidth || ""




  let select = $(Ctrl).selectize({
    plugins: ["restore_on_backspace", "clear_button",],
    plugins: {
      "tag_limit": { tagLimit: args.tagLimit }
    },

    persist: args.persist,
    preload: args.preload,
    maxItems: args.maxItems,
    maxOptions: args.maxOptions,
    scrollDuration: args.scrollDuration,
    valueField: args.valueField,
    labelField: args.labelField,
    loadThrottle: args.loadThrottle,
    searchField: args.searchEnable && args.searchField,
    mode: null,
    items: [],
    create: args.placeholder,
    placeholder: args.placeholder,
    options: args.passedOptions,




    onChange: function (value) {
      let item = this.$input[0];
      let selected_text = $(item.selectize.getItem(value)[0]).text();

         eventCallback ? eventCallback(value, selected_text) : "";
    },
  });



  select[0].selectize.renderCache = {};
  select[0].selectize.clear();
  select[0].selectize.clearOptions();
  select[0].selectize.refreshOptions(false);
  select[0].selectize.addOption(Data);
  select[0].selectize.addItem(Data);



  if (DisplayedText != "") {
    DisplayedValue = Data.filter((el) => {
      return el[args.labelField] == DisplayedText ? el[args?.valueField] : ""
    }
    )[0][args.valueField];
  }

  select[0].selectize.setValue(DisplayedValue != "" ? DisplayedValue : Data[0][args.valueField]);


  
  let selectizeDropDownInput = document.querySelector(`#${Ctrl.parentElement.id} .single .selectize-input `)
  let selectizeDropDownContainer = document.querySelector(`#${Ctrl.parentElement.id} .single .selectize-dropdown`)
  let selectizeDropDownContentSelected = document.querySelectorAll(`.selectize-dropdown-content .option`)
  // let selectizeDropDownContentActive = document.querySelectorAll(".selectize-dropdown-content .option.active")
 
 

  if (!args.dropDownWidth) return
  if (parseInt(selectizeDropDownContainer.style.width) == 100) {
   
    selectizeDropDownContainer.style.maxWidth = `${args.dropDownWidth}`
    // console.log(Ctrl.parentElement.id ,selectizeDropDownContainer)
  }

  selectizeDropDownContentSelected.forEach((el)=>{

    if (el.classList.contains("selected") ) {
      el.classList.add(`${args.selectedClass}`)
    } else {
      el.classList.remove(`${args.selectedClass}`)
    }

    el.addEventListener("mouseenter", function(){
      if(this.classList.contains("active")){
        this.classList.add(`${args.activeClass}`)
      }
    })
    el.addEventListener("mouseleave", function(){
       el.classList.remove(`${args.activeClass}`)
    })

  })
  
}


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



