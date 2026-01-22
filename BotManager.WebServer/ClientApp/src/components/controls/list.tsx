import type { HtmlHTMLAttributes } from "react";
import { classNames } from "../../utils/class-names.ts";

type Props = HtmlHTMLAttributes<HTMLDivElement>;

export function List({ children, className, ...rest }: Props) {
  return (
    <div className={classNames("list-root", className)} {...rest}>
      {children}
    </div>
  );
}

export function ListItem({ children, className, ...rest }: Props) {
  return (
    <div className={classNames("list-item-root", className)} {...rest}>
      {children}
    </div>
  );
}
