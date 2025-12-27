const FormatDate = (date)=>{
  let newDate =  new Date(date)
  return new Intl.DateTimeFormat("en-GB", {
    year: "numeric",
    month:"short",
    day:"numeric",
  }).format(newDate)
}


export {FormatDate}