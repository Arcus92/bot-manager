import {
  type ActionDispatch,
  createContext,
  type ReactNode,
  useEffect,
  useReducer,
} from "react";

export type TitleState = {
  position: number;
  title: string;
};

type Props = {
  children: ReactNode;
  titles?: TitleState[];
};

type TitleContextState = TitleState[];

type TitleActionSet = {
  type: "set";
  title: string;
  position: number;
};
type TitleActionRemove = { type: "remove"; position: number };
type TitleActions = TitleActionSet | TitleActionRemove;
type TitleDispatch = ActionDispatch<[TitleActions]>;

export const TitleStateContext = createContext<TitleContextState | null>(null);
export const TitleDispatchContext = createContext<TitleDispatch | null>(null);
export function TitleContext({ children, titles }: Props) {
  const reducer = (state: TitleContextState, action: TitleActions) => {
    let titles = state;

    switch (action.type) {
      // Adding a new title
      case "set": {
        titles = [
          ...titles.filter((t) => t.position !== action.position),
          {
            title: action.title,
            position: action.position,
          },
        ];
        titles.sort((a, b) => a.position - b.position);
        break;
      }

      // Removing a title by id
      case "remove": {
        titles = titles.filter((t) => t.position !== action.position);
        break;
      }
    }

    return titles;
  };

  const [state, dispatch] = useReducer(reducer, titles ?? []);

  // Update the title
  useEffect(() => {
    document.title = state?.map((t) => t.title).join(" - ");
  }, [state]);

  return (
    <TitleStateContext.Provider value={state}>
      <TitleDispatchContext value={dispatch}>{children}</TitleDispatchContext>
    </TitleStateContext.Provider>
  );
}
