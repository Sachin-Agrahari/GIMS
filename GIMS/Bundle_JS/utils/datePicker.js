
export const datePicker = function (elements) {
  let dates = $(elements).datepicker({
    dateFormat: "dd-M-yy",
    changeMonth: true,
    
    showAnim: "scale",
    monthNamesShort: ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"],
    navigationAsDateFormat: false
  })
  
  let monthNamesShort = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"]
  let currDate = new Date()
  let curDay = currDate.getDate()
  let curMonth = currDate.getMonth()
  let curYear = currDate.getFullYear()

  $(elements).val(`${curDay}-${monthNamesShort[curMonth]}-${curYear}`)





  return dates
}
