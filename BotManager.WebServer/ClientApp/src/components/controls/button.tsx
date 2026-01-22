import type { ButtonHTMLAttributes } from "react";
import { classNames } from "../../utils/class-names.ts";

type Variant = "neutral" | "primary" | "alert";

type Props = ButtonHTMLAttributes<HTMLButtonElement> & {
  variant?: Variant;
};

export function Button({
  children,
  className,
  variant = "neutral",
  ...rest
}: Props) {
  return (
    <button className={classNames("btn-root", variant, className)} {...rest}>
      {children}
    </button>
  );
}
