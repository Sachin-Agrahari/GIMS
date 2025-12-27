import React from 'react'
import DatePicker from "react-date-picker";


export default function DatePickerComp({onChange , value}) {
  return (

    <DatePicker  onChange={onChange} value={value} format="y-MM-dd" />
    ) 

}
