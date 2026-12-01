import type { ReactNode } from "react";
import { TableRowRoot } from "./styles";

type TableRowProps = {
  children: ReactNode;
};

export function TableRow({ children }: TableRowProps) {
  return <TableRowRoot>{children}</TableRowRoot>;
}
