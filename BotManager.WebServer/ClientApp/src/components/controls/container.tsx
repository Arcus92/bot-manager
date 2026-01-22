import type { HTMLAttributes } from "react";
import { classNames } from "../../utils/class-names.ts";

export type ContainerBackground = "default" | "dark" | "light" | "alert";
export type ContainerSize = "medium" | "slim";

type Props = HTMLAttributes<HTMLDivElement> & {
  background?: ContainerBackground;
  size?: ContainerSize;
};

export function Container({
  children,
  className,
  background,
  size = "medium",
  ...rest
}: Props) {
  return (
    <div className={classNames("container-root", background, size)} {...rest}>
      <div className={classNames("container", className)}>{children}</div>
    </div>
  );
}
