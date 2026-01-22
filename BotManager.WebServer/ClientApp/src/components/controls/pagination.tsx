import { type HTMLAttributes, useMemo } from "react";
import { classNames } from "../../utils/class-names";
import { Button } from "./button.tsx";
import { ChevronLeft, ChevronRight } from "lucide-react";

type Props = HTMLAttributes<HTMLDivElement> & {
  current: number;
  total: number;
  onPageChange?: (current: number) => void;
};

export function Pagination({
  className,
  current,
  total,
  onPageChange,
  ...rest
}: Props) {
  const neighborPages = 3;

  // Build the visible page numbers
  const pages = useMemo(() => {
    const first = Math.max(0, current - neighborPages);
    const last = Math.min(total - 1, current + neighborPages);
    const numbers: number[] = [];

    for (let i = first; i <= last; i++) {
      numbers.push(i);
    }

    return numbers;
  }, [total, current]);

  // Handles the internal page change and calls the event.
  const handlePageChange = (page: number) => {
    if (!onPageChange) return;
    if (page < 0 || page >= total || page == current) return;
    onPageChange(page);
  };

  return (
    <div className={classNames(className, "pagination-root")} {...rest}>
      <Button onClick={() => handlePageChange(current - 1)}>
        <ChevronLeft />
      </Button>

      {pages.map((p) => (
        <Button
          key={p}
          variant={p === current ? "primary" : "neutral"}
          onClick={() => handlePageChange(p)}
        >
          {p + 1}
        </Button>
      ))}

      <Button onClick={() => handlePageChange(current + 1)}>
        <ChevronRight />
      </Button>
    </div>
  );
}
