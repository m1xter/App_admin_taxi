import type { ReactNode } from "react";
import { MutedTextRoot } from "./styles";

type MutedTextProps = {
  children: ReactNode;
};

export function MutedText({ children }: MutedTextProps) {
  return <MutedTextRoot>{children}</MutedTextRoot>;
}
