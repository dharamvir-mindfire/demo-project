import { createApi, fetchBaseQuery } from "@reduxjs/toolkit/query/react";
import { baseQueryWithInterceptor } from "./rtkInterceptor";

const controller = "account";
export const authServices = createApi({
  reducerPath: "authServices",
  baseQuery: baseQueryWithInterceptor,
  endpoints: (builder) => ({
    register: builder.mutation<any, void>({
      query: (payload: any) => ({
        url: `${controller}/Register`,
        method: "POST",
        headers: { "content-type": "application/json" },
        body: JSON.stringify(payload),
      }),
    }),
    login: builder.mutation<any, void>({
      query: (payload: any) => ({
        url: `${controller}/Login`,
        method: "POST",
        headers: { "content-type": "application/json" },
        body: JSON.stringify(payload),
      }),
    }),
  }),
});

export const { useRegisterMutation, useLoginMutation } = authServices;
