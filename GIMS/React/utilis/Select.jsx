import React from 'react'

export default function Select({options,placeholder,onChange}) {
  return (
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
            })} options={options} placeholder={placeholder} onChange={onChange}>
          </Select>
  )
}
