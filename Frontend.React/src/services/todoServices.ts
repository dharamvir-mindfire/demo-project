import { createApi, fetchBaseQuery } from "@reduxjs/toolkit/query/react";
import { store } from "../store";
import { baseQueryWithInterceptor } from "./rtkInterceptor";

const controller = "Todos";

export const todoServices = createApi({
  reducerPath: "todoServices",
  baseQuery: baseQueryWithInterceptor,
  endpoints: (builder) => ({
    getTodos: builder.query<any[], any>({
      query: (page = 0) => `${controller}/GetAll?page=${page}`,
    }),
    getTodo: builder.query<any, any>({
      query: (id) => `${controller}/Get?id=${id}`,
    }),
    addTodo: builder.mutation<any, any>({
      query: (payload) => ({
        url: `${controller}/Add`,
        method: "POST",
        body: payload,
      }),
      async onQueryStarted(payload, { dispatch, queryFulfilled }) {
        try {
          const { data } = await queryFulfilled;
          const patchResult = dispatch(
            todoServices.util.updateQueryData(
              "getTodos",
              undefined,
              (draft) => {
                draft.push(data);
              },
            ),
          );
        } catch {}
      },
    }),
    updateTodo: builder.mutation<any, any>({
      query: (payload) => ({
        url: `${controller}/Update`,
        method: "PUT",
        body: payload,
      }),
      async onQueryStarted(payload, { dispatch, queryFulfilled }) {
        try {
          const { data } = await queryFulfilled;
          const patchResult = dispatch(
            todoServices.util.updateQueryData(
              "getTodos",
              undefined,
              (draft) => {
                draft.push(data);
              },
            ),
          );
        } catch {}
      },
    }),
    deleteTodo: builder.mutation<any, any>({
      query: (id) => ({
        url: `${controller}/Delete?id=${id}`,
        method: "DELETE",
      }),
    }),
  }),
});

export const {
  useGetTodosQuery,
  useLazyGetTodosQuery,
  useGetTodoQuery,
  useAddTodoMutation,
  useUpdateTodoMutation,
  useDeleteTodoMutation,
} = todoServices;
