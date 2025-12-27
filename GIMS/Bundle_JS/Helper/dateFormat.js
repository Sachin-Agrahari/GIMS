export default function dateFormat (date) {
 let options = {
    year: "numeric",
    month: "short",
    day: "numeric",
  };
  

  let formattedDate = date?.split("T")[0].split("-")?.join("/") 
  let newDate = new Date(formattedDate)
  if(newDate == "Invalid Date"){
    return
  }else{
    let newFormattedDate = new Intl.DateTimeFormat("en-GB", options).format(newDate)
    return newFormattedDate
  }
  
}