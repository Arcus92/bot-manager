import type { InputHTMLAttributes } from "react";
import { classNames } from "../../utils/class-names.ts";

type Props = InputHTMLAttributes<HTMLInputElement>;

export function Toggle({ className, ...rest }: Props) {
  return (
    <input
      type="checkbox"
      className={classNames("toggle-root", className)}
      {...rest}
    />
  );
}
