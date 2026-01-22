import type { InputHTMLAttributes } from "react";
import { classNames } from "../../utils/class-names.ts";

type Props = InputHTMLAttributes<HTMLInputElement>;

export function Checkbox({ className, ...rest }: Props) {
  return (
    <input
      type="checkbox"
      className={classNames("checkbox-root", className)}
      {...rest}
    />
  );
}
