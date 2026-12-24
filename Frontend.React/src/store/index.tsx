import { combineReducers, configureStore } from "@reduxjs/toolkit";
// Or from '@reduxjs/toolkit/query/react'
import { setupListeners } from "@reduxjs/toolkit/query";
import { authServices } from "../services/authServices";
import { rootReducers } from "./reducers";
import { persistStore, persistReducer } from "redux-persist";
import storageModule from 'redux-persist/lib/storage';

import { todoServices } from "../services/todoServices";

const storage = (storageModule as any).default || storageModule;                 

console.log('Redux storage:', storage);
console.log('getItem:', typeof storage?.getItem);
console.log('setItem:', typeof storage?.setItem);
console.log('removeItem:', typeof storage?.removeItem);

const persistConfig = {
  key: "demo-root",
  storage,
  blacklist: [authServices.reducerPath, todoServices.reducerPath],
};
const persistedReducer = persistReducer(persistConfig, rootReducers);

export const store = configureStore({
  reducer: persistedReducer,
  middleware: (getDefaultMiddleware) =>
    getDefaultMiddleware({
      serializableCheck: {
        ignoredActions: [
          "persist/PERSIST",
          "persist/REHYDRATE",
          "persist/PAUSE",
          "persist/PURGE",
          "persist/FLUSH",
          "persist/REGISTER",
        ],
      },
    }).concat(authServices.middleware, todoServices.middleware),
});
export const persist = persistStore(store);
setupListeners(store.dispatch);

export * from "./ReduxProvider";
