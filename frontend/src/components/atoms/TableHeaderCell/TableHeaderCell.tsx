import type { ReactNode } from "react";
import { TableHeaderCellRoot } from "./styles";

type TableHeaderCellProps = {
  children: ReactNode;
};

export function TableHeaderCell({ children }: TableHeaderCellProps) {
  return <TableHeaderCellRoot>{children}</TableHeaderCellRoot>;
}
