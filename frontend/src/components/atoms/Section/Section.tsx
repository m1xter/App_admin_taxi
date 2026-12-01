import type { ReactNode } from "react";
import { SectionRoot } from "./styles";

type SectionProps = {
  children: ReactNode;
};

export function Section({ children }: SectionProps) {
  return <SectionRoot>{children}</SectionRoot>;
}
