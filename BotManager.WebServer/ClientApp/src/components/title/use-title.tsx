import { useContext, useMemo } from "react";
import { TitleDispatchContext, TitleStateContext } from "./title-context.tsx";

export const TitlePositionApp = 10;
export const TitlePositionPage = 1;
export const TitlePositionTimer = 0;

export function useTitle() {
  const state = useContext(TitleStateContext);
  const dispatch = useContext(TitleDispatchContext);

  /**
   * A list of all titles.
   */
  const titles = useMemo(() => state ?? [], [state]);

  /**
   * Set the title. Updates existing titles with the same position.
   * @param position The title position id.
   * @param title The title to set.
   */
  const setTitle = (position: number, title: string) => {
    if (!dispatch) return -1;
    dispatch({ type: "set", position, title });
  };

  /**
   * Removes a title with the given position.
   * @param position The title position.
   */
  const removeTitle = (position: number) => {
    if (!dispatch) return;
    dispatch({ type: "remove", position });
  };

  return {
    titles,
    setTitle,
    removeTitle,
  };
}
