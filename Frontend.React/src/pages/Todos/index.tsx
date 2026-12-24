import React, { FormEvent, FormEventHandler, useEffect, useState } from "react";
import Modal from "../../base-components/Modal";
import {
  useAddTodoMutation,
  useDeleteTodoMutation,
  useLazyGetTodosQuery,
  useUpdateTodoMutation,
} from "../../services/todoServices";
import {
  EyeIcon,
  PencilSquareIcon,
  TrashIcon,
} from "@heroicons/react/24/outline";
import { removeAuthUser } from "../Login/Redux";
import { useAppDispatch } from "../../store";

const Component = () => {
  const dispatch = useAppDispatch();
  const [page, setPage] = useState(1);
  const [triggerFetch, { data, error, isError, status }] =
    useLazyGetTodosQuery();
  const [add] = useAddTodoMutation();
  const [update] = useUpdateTodoMutation();
  const [deleteTodo] = useDeleteTodoMutation();
  const [modal, setModal] = useState<boolean>(false);
  const [model, setModel] = useState<any>();

  useEffect(() => {
    if ((error as any)?.status == 401) {
      dispatch(removeAuthUser());
    } else {
      triggerFetch(page);
    }
  }, [(error as any)?.status]);

  const addUpdateItem = (item = undefined) => {
    setModel(item);
    setModal(true);
  };

  const onSubmit = async (event: React.FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    try {
      const formData = new FormData(event?.currentTarget);
      if (model?.id) {
        formData.append("id", model.id);
        await update(formData);
      } else {
        await add(formData);
      }
      setModal(false);
      setModel(undefined);
    } catch {
    } finally {
      triggerFetch(page);
    }
  };
  const deleteItem = (id) => {
    const confirmDelete = window.confirm(
      "Are you sure you want to delete this item?",
    );
    if (confirmDelete) {
      deleteTodo(id).finally(() => triggerFetch(page));
    }
  };
  return (
    <div>
      <h1>Todos</h1>
      <button onClick={() => addUpdateItem()}>Add Item</button>
      {data?.length == 0 && <div className="p-2">No item</div>}
      <ul>
        {data?.map((item) => (
          <li className="flex items-center" key={item?.id}>
            {item?.name || "NA"}{" "}
            <EyeIcon
              onClick={() => open(item.fileUrl)}
              className="ml-2 cursor-pointer size-5"
            />
            <PencilSquareIcon
              onClick={() => {
                addUpdateItem(item);
              }}
              className="ml-2 cursor-pointer size-5"
            />
            <TrashIcon
              onClick={() => {
                deleteItem(item?.id);
              }}
              className="ml-2 cursor-pointer size-5"
            />
          </li>
        ))}
      </ul>
      <Modal open={modal} onRequestClose={setModal}>
        <div>Add/Update Todo</div>
        <form id="form-element" onSubmit={onSubmit}>
          <input
            name="name"
            placeholder="Name"
            className="w-full border border-gray-500 p-1.5 rounded-sm mb-1"
            required
            defaultValue={model?.name}
          />
          <input
            name="file"
            type="file"
            placeholder="File"
            className="w-full border border-gray-500 p-1.5 rounded-sm mb-1"
            value={model?.file?.name}
            defaultValue={model?.file?.name}
          />
          <input
            type="submit"
            value="Submit"
            className=" cursor-pointer mt-2 border border-gray-800 text-gray-800 p-1 rounded"
          />
        </form>
      </Modal>
    </div>
  );
};

export default Component;
