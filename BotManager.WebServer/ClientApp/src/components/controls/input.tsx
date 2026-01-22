import type { InputHTMLAttributes } from "react";
import { classNames } from "../../utils/class-names.ts";

type Props = InputHTMLAttributes<HTMLInputElement>;

export function Input({ className, ...rest }: Props) {
  return <input className={classNames("input-root", className)} {...rest} />;
}
