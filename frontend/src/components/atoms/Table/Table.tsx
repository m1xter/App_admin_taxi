import type { ReactNode } from "react";
import { TableRoot } from "./styles";

type TableProps = {
  children: ReactNode;
};

export function Table({ children }: TableProps) {
  return <TableRoot>{children}</TableRoot>;
}
