import type { ReactNode } from "react";
import { TableShellRoot } from "./styles";

type TableShellProps = {
  children: ReactNode;
};

export function TableShell({ children }: TableShellProps) {
  return <TableShellRoot>{children}</TableShellRoot>;
}
