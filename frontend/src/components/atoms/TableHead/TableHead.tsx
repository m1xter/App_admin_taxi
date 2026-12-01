import type { ReactNode } from "react";
import { TableHeadRoot } from "./styles";

type TableHeadProps = {
  children: ReactNode;
};

export function TableHead({ children }: TableHeadProps) {
  return <TableHeadRoot>{children}</TableHeadRoot>;
}
