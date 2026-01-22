import type { SelectHTMLAttributes } from "react";
import { classNames } from "../../utils/class-names.ts";

type Props = SelectHTMLAttributes<HTMLSelectElement>;

export function Select({ className, ...rest }: Props) {
  return <select className={classNames("select-root", className)} {...rest} />;
}
