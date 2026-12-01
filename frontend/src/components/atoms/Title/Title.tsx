import type { ReactNode } from "react";
import { TitleRoot } from "./styles";

type TitleProps = {
  children: ReactNode;
};

export function Title({ children }: TitleProps) {
  return <TitleRoot>{children}</TitleRoot>;
}
