import { useEffect, useState } from "react";
import DatePicker from "react-date-picker";
import 'react-date-picker/dist/DatePicker.css';
import 'react-calendar/dist/Calendar.css';
import Select, { components } from "react-select"
import styles from "./StyleCatloguFilter.module.css"
import { useDispatch, useSelector } from "react-redux";
import { setBuyerFilters, setDescFilters, setStyleDate, setStyleType, setUnitFilters, } from "./styleSlice";
import DatePickerComp from "../../utilis/DatePickerComp";

const statusOptions = [
  { value: 0, label: "Production" },
  { value: 1, label: "Delv. Date" },
  { value: 2, label: "Notification Date" },
]


const InputOption = ({
  getStyles,
  Icon,
  isDisabled,
  isFocused,
  isSelected,
  children,
  innerProps,
  ...rest
}) => {
  const [isActive, setIsActive] = useState(false);
  const onMouseDown = () => setIsActive(true);
  const onMouseUp = () => setIsActive(false);
  const onMouseLeave = () => setIsActive(false);

  // styles
  let bg = "transparent";
  if (isFocused) bg = "#eee";
  if (isActive) bg = "#B2D4FF";

  const style = {
    alignItems: "center",
    backgroundColor: bg,
    color: "inherit",
    display: "flex "
  };

  // prop assignment
  const props = {
    ...innerProps,
    onMouseDown,
    onMouseUp,
    onMouseLeave,
    style
  };

  return (
    <components.Option
      {...rest}
      isDisabled={isDisabled}
      isFocused={isFocused}
      isSelected={isSelected}
      getStyles={getStyles}
      innerProps={props}
    >
      <input type="checkbox" checked={isSelected} className="mx-2 accent-[#086083ed] h-[13px] w-[13px]" />
      {children}
    </components.Option>
  );
};

function formatDate(str) {
  return new Intl.DateTimeFormat("in", {
    day: "numeric",
    month: "short",
    year: "numeric"

  }).format(new Date(str))
}





export default function StyleCatalogueFilter() {
  const { styleArr: styleData, styleType, descFilters } = useSelector(state => state.style)
  const [fromDate, setFormDate] = useState(new Date())
  const [toDate, setToDate] = useState(new Date())

  const dispatch = useDispatch()

  useEffect(() => {
    const newFromDate = `${new Date(fromDate).getFullYear()}-${new Date(fromDate).getMonth() + 1 < 10 ? 0 : ""}${new Date(fromDate).getMonth() + 1}-${new Date(fromDate).getDate() < 10 ? 0 : ""}${new Date(fromDate).getDate()}`
    const newToDate = `${new Date(toDate).getFullYear()}-${new Date(toDate).getMonth() + 1 < 10 ? 0 : ""}${new Date(toDate).getMonth() + 1}-${new Date(toDate).getDate() < 10 ? 0 : ""}${new Date(toDate).getDate()}`
  
      dispatch(setStyleDate(newFromDate, newToDate))
    
  }, [fromDate, toDate, dispatch, styleType])



  function handleChangeStatus(e) {
    dispatch(setStyleType(e.value))
  }
  function handleSelectedDescFilters(e) {
    dispatch(setDescFilters([...e]))
  }
  function handleSelectedUnitFilters(e) {
    dispatch(setUnitFilters([...e]))
  }
  function handleSelectedBuyerFilters(e) {

    dispatch(setBuyerFilters([...e]))
  }



  const styleDesc = styleData.reduce((acc, curr) => {
    if (!acc.map(el => el.DESCRIPTION).includes(curr.DESCRIPTION)) {
      return [...acc, { DESCRIPTION: curr.DESCRIPTION }]
    }
    return acc
  }, [])

  const styleBuyer = styleData.reduce((acc, curr) => {
    if (!acc.map(el => el.BuyerAlias).includes(curr.BuyerAlias)) {
      return [...acc, { BuyerAlias: curr.BuyerAlias }]
    }
    return acc
  }, [])

  const styleUnit = styleData.reduce((acc, curr) => {
    if (!acc.map(el => el.N_CompCode).includes(curr.N_CompCode)) {
      return [...acc, { N_CompCode: curr.N_CompCode }]
    }
    return acc
  }, [])


  const styleDescOptions = styleDesc.map(el => {
    return {
      value: el.DESCRIPTION,
      label: el.DESCRIPTION
    }
  })
  const styleBuyerOptions = styleBuyer.map(el => {
    return {
      value: el.BuyerAlias,
      label: el.BuyerAlias
    }
  })

  const styleUnitOptions = styleUnit.map(el => {
    return {
      value: el.N_CompCode,
      label: el.N_CompCode
    }
  })


  return (
    <>
      <div className="bg-white shadow-md px-2 py-1 flex flex-col justify-center gap-5 rounded-md">
        <span className="font-sans text-[16px]  mb-1 block tracking-wide rounded-md px-2 py-1 text-[#086083ed] font-semibold ">Style Filters</span>

        <div className="flex flex-col">
          <span className="text-[14px] block border-stone-300  border-[1px] border-t-0 border-l-0 border-r-0 py-[.1rem] font-semibold">Status</span>
          <Select

            styles={{
              control: (baseStyles, state) => ({
                ...baseStyles,
                fontFamily: "sans-serif",
                marginTop: "2px",
                fontSize: ".8rem",
                // fontWeight: "bold",
                backgroundColor: "transparent",
                border: `none`,
                boxShadow: "none",
                outline: "none",
                borderWidth: 0,
                ":hover": {
                  border: "none",
                  outline: 0
                },

              }),
              option: (base) => ({
                ...base,
                fontSize: ".65rem ",
                fontWeight: "700",
                fontFamily: "Segoe UI"
              }),
              placeholder: (base) => ({
                ...base,
                color: "black",
                fontFamily: "Segoe UI",
                fontSize: "13px"
              }),
              menu: (base) => ({
                ...base,
                border: 0,
                borderWidth: 0,
                transition: "all 0.3s ease-in-out",
                width: "100%",
                left: 0,
                backgroundColor: "white",
                color: "#164e63",



              }),
              indicatorSeparator: (base) => ({
                ...base,
                display: "none"
              }),
              indicatorsContainer: (base) => ({
                ...base,
                backgroundColor: "transparent",
                borderRadius: "10px",
                color: "white"
              }),
              dropdownIndicator: (base) => ({
                ...base,
                color: "#4b5563",
                ":hover": {
                  color: "#4b5563 "
                }
              })

            }}

            theme={(theme) => ({
              ...theme,
              borderRadius: 5,
              colors: {
                ...theme.colors,
                neutral30: "black",
                primary: 'black',
              },
            })} options={statusOptions} placeholder={statusOptions[0].label} onChange={handleChangeStatus}>
          </Select>
        </div>
        <div className="flex flex-col ">
          <span className="text-[14px] block  border-stone-300   border-[1px] border-t-0 border-l-0 border-r-0 py-1 font-semibold"> From Date</span>
          <DatePicker className={styles.datePicker} onChange={(e) => setFormDate(e)} value={fromDate} format="y-MM-dd" />
            {/* <DatePickerComp   /> */}
        </div>
        <div className="flex flex-col ">
          <span className="text-[14px] block  border-stone-300    border-[1px] border-t-0 border-l-0 border-r-0 py-1 font-semibold"> To Date</span>
          <DatePicker className={styles.datePicker} onChange={(e) => setToDate(e)} value={formatDate(toDate)} format="y-MM-dd" />
        </div>

        <div className="flex flex-col">
          <span className="text-[14px] block border-stone-300  border-[1px] border-t-0 border-l-0 border-r-0 py-1 font-semibold">Buyer</span>
          <Select key={1}
            styles={{
              multiValue: (base) => ({
                ...base,
                backgroundColor: "#086083ed",
                borderRadius: "5%",
                color: "black",
                padding: "2px 1px",
                fontSize: "12px"
              }),

              multiValueLabel: (base) => ({
                ...base,
                color: "white",
                fontWeight: 700
              }),
              multiValueRemove: (base) => ({
                ...base,
                background: "transparent",
                color: "white",

              }),
              control: (baseStyles, state) => ({
                ...baseStyles,
                fontFamily: "sans-serif",
                marginTop: "2px",
                fontSize: ".8rem",
                // fontWeight: "bold",
                backgroundColor: "transparent",
                border: `none`,
                boxShadow: "none",
                outline: "none",
                borderWidth: 0,
                ":hover": {
                  border: "none",
                  outline: 0
                },

              }),
              option: (base) => ({
                ...base,
                padding: "10px 20px",
                fontSize: ".65rem ",
                fontWeight: "700",
                fontFamily: "Segoe UI"
              }),
              placeholder: (base) => ({
                ...base,
                color: "#164e63",
                fontFamily: "Segoe UI",
                fontSize: "13px"
              }),
              menu: (base) => ({
                ...base,
                border: 0,
                borderWidth: 0,
                transition: "all 0.3s ease-in-out",
                width: "100%",
                left: 0,
                backgroundColor: "white",
                color: "#164e63",



              }),
              indicatorsContainer: (base) => ({
                ...base,
                backgroundColor: "transparent",
                borderRadius: "10px",
                color: "white"
              }),
              indicatorSeparator: (base) => ({
                ...base,
                display: "none"
              }),
              dropdownIndicator: (base) => ({
                ...base,
                color: "#4b5563",
                ":hover": {
                  color: "#4b5563 "
                }
              })

            }}


            theme={(theme) => ({
              ...theme,
              borderRadius: 5,
              colors: {
                ...theme.colors,
                neutral30: "black",
                primary: 'black',
              },
            })}
            closeMenuOnSelect={false}
            hideSelectedOptions={false}


            isMulti
            options={styleBuyerOptions}
            components={{
              Option: InputOption
            }}
            placeholder="Select Buyer..."

            onChange={(e) => handleSelectedBuyerFilters(e)
            }>
          </Select>
        </div>
        <div className="flex flex-col">
          <span className="text-[14px] block border-stone-300  border-[1px] border-t-0 border-l-0 border-r-0 py-1 font-semibold">Unit</span>
          <Select key={2}
            styles={{
              multiValue: (base) => ({
                ...base,
                backgroundColor: "#086083ed",
                borderRadius: "5%",
                color: "black",
                padding: "2px 1px",
                fontSize: "12px"
              }),

              multiValueLabel: (base) => ({
                ...base,
                color: "white",
                fontWeight: 700
              }),
              multiValueRemove: (base) => ({
                ...base,
                background: "transparent",
                color: "white",

              }),
              control: (baseStyles, state) => ({
                ...baseStyles,
                fontFamily: "sans-serif",
                marginTop: "2px",
                fontSize: ".8rem",
                // fontWeight: "bold",
                backgroundColor: "transparent",
                border: `none`,
                boxShadow: "none",
                outline: "none",
                borderWidth: 0,
                ":hover": {
                  border: "none",
                  outline: 0
                },

              }),
              option: (base) => ({
                ...base,
                padding: "10px 20px",
                fontSize: ".65rem ",
                fontWeight: "700",
                fontFamily: "Segoe UI"
              }),
              placeholder: (base) => ({
                ...base,
                color: "#164e63",
                fontFamily: "Segoe UI",
                fontSize: "13px"
              }),
              menu: (base) => ({
                ...base,
                border: 0,
                borderWidth: 0,
                transition: "all 0.3s ease-in-out",
                width: "100%",
                left: 0,
                backgroundColor: "white",
                color: "#164e63",

              }),
              indicatorsContainer: (base) => ({
                ...base,
                backgroundColor: "transparent",
                borderRadius: "10px",
                color: "white"
              }),
              indicatorSeparator: (base) => ({
                ...base,
                display: "none"
              }),
              dropdownIndicator: (base) => ({
                ...base,
                color: "#4b5563",
                ":hover": {
                  color: "#4b5563 "
                }
              })

            }}


            theme={(theme) => ({
              ...theme,
              borderRadius: 5,
              colors: {
                ...theme.colors,
                neutral30: "black",
                primary: 'black',
              },
            })}
            closeMenuOnSelect={false}
            hideSelectedOptions={false}


            isMulti={true}
            options={styleUnitOptions}
            components={{
              Option: InputOption
            }}
            placeholder="Select Unit..."

            onChange={(e) => handleSelectedUnitFilters(e)
            }>
          </Select>
        </div>
        <div className="flex flex-col">
          <span className="text-[14px] block border-stone-300  border-[1px] border-t-0 border-l-0 border-r-0 py-1 font-semibold">Description</span>
          <Select key={3}
            styles={{
              multiValue: (base) => ({
                ...base,
                backgroundColor: "#086083ed",
                borderRadius: "5%",
                color: "black",
                padding: "2px 1px",
                fontSize: "12px"
              }),

              multiValueLabel: (base) => ({
                ...base,
                color: "white",
                fontWeight: 700
              }),
              multiValueRemove: (base) => ({
                ...base,
                background: "transparent",
                color: "white",

              }),
              control: (baseStyles, state) => ({
                ...baseStyles,
                fontFamily: "sans-serif",
                marginTop: "2px",
                fontSize: ".8rem",
                // fontWeight: "bold",
                backgroundColor: "transparent",
                border: `none`,
                boxShadow: "none",
                outline: "none",
                borderWidth: 0,
                ":hover": {
                  border: "none",
                  outline: 0
                },

              }),
              option: (base) => ({
                ...base,
                padding: "10px 20px",
                fontSize: ".65rem ",
                fontWeight: "700",
                fontFamily: "Segoe UI"
              }),
              placeholder: (base) => ({
                ...base,
                color: "#164e63",
                fontFamily: "Segoe UI",
                fontSize: "13px"
              }),
              menu: (base) => ({
                ...base,
                border: 0,
                borderWidth: 0,
                transition: "all 0.3s ease-in-out",
                width: "100%",
                left: 0,
                backgroundColor: "white",
                color: "#164e63",



              }),
              indicatorsContainer: (base) => ({
                ...base,
                backgroundColor: "transparent",
                borderRadius: "10px",
                color: "white"
              }),
              indicatorSeparator: (base) => ({
                ...base,
                display: "none"
              }),
              dropdownIndicator: (base) => ({
                ...base,
                color: "#4b5563",
                ":hover": {
                  color: "#4b5563 "
                }
              })

            }}


            theme={(theme) => ({
              ...theme,
              borderRadius: 5,
              colors: {
                ...theme.colors,
                neutral30: "black",
                primary: 'black',
              },
            })}
            closeMenuOnSelect={false}
            hideSelectedOptions={false}

            isMulti
            options={styleDescOptions}
            components={{
              Option: InputOption
            }}
            placeholder="Select Desc..."
            defaultValue={descFilters.map(el => el.value)}

            onChange={(e) => handleSelectedDescFilters(e)
            }>
          </Select>
        </div>
      </div>
    </>
  )
}
