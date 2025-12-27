import { configureStore } from "@reduxjs/toolkit";
import styleReducer from "./Components/Style/styleSlice"

const store = configureStore({
  reducer:{
    style: styleReducer

  }
})


export {store}