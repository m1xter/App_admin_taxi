import type { ReactNode } from "react";
import {
  TableCellCapitalizeRoot,
  TableCellRoot,
  TableCellStrongRoot,
} from "./styles";

type TableCellProps = {
  children: ReactNode;
};

export function TableCell({ children }: TableCellProps) {
  return <TableCellRoot>{children}</TableCellRoot>;
}

export function TableCellStrong({ children }: TableCellProps) {
  return <TableCellStrongRoot>{children}</TableCellStrongRoot>;
}

export function TableCellCapitalize({ children }: TableCellProps) {
  return <TableCellCapitalizeRoot>{children}</TableCellCapitalizeRoot>;
}
