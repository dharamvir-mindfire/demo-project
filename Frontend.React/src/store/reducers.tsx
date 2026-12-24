import { combineReducers } from "@reduxjs/toolkit";
import { authServices } from "../services/authServices";
import { authSlice } from "../pages/Login/Redux";
import { todoServices } from "../services/todoServices";

export const rootReducers = combineReducers({
    [authServices.reducerPath]: authServices.reducer,
    [todoServices.reducerPath]: todoServices.reducer,
    [authSlice.name]: authSlice.reducer
})

export * from '../pages/Login/Redux'