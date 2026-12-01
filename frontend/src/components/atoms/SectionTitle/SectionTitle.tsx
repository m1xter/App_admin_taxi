import type { ReactNode } from "react";
import { SectionTitleRoot } from "./styles";

type SectionTitleProps = {
  children: ReactNode;
};

export function SectionTitle({ children }: SectionTitleProps) {
  return <SectionTitleRoot>{children}</SectionTitleRoot>;
}
