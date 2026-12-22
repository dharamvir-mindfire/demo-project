import { createApi, fetchBaseQuery } from "@reduxjs/toolkit/query/react";
import { store } from "../store";
import { baseQueryWithInterceptor } from "./rtkInterceptor";

const controller = "Persons";

export const empServices = createApi({
  reducerPath: "empServices",
  baseQuery: baseQueryWithInterceptor,
  endpoints: (builder) => ({
    getPersons: builder.query<any[], any>({
      query: (page = 0) => `${controller}/GetAll?page=${page}`,
    }),
    getPerson: builder.query<any, any>({
      query: (id) => `${controller}/Get?id=${id}`,
    }),
    addPerson: builder.mutation<any, any>({
      query: (payload) => ({
        url: `${controller}/Add`,
        method: "POST",
        body: JSON.stringify(payload),
      }),
      async onQueryStarted(payload, { dispatch, queryFulfilled }) {
        try {
          const { data } = await queryFulfilled;
          console.log(data);
          const patchResult = dispatch(
            empServices.util.updateQueryData(
              "getPersons",
              undefined,
              (draft) => {
                draft.push(data);
              },
            ),
          );
        } catch {}
      },
    }),
    updatePerson: builder.mutation<any, any>({
      query: (payload) => ({
        url: `${controller}/Update`,
        method: "PUT",
        body: JSON.stringify(payload),
      }),
      async onQueryStarted(payload, { dispatch, queryFulfilled }) {
        try {
          const { data } = await queryFulfilled;
          const patchResult = dispatch(
            empServices.util.updateQueryData(
              "getPersons",
              undefined,
              (draft) => {},
            ),
          );
        } catch {}
      },
    }),
  }),
});

export const {
  useGetPersonsQuery,
  useGetPersonQuery,
  useAddPersonMutation,
  useUpdatePersonMutation,
} = empServices;
