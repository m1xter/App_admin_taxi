import type { ReactNode } from "react";
import { InlineCodeRoot } from "./styles";

type InlineCodeProps = {
  children: ReactNode;
};

export function InlineCode({ children }: InlineCodeProps) {
  return <InlineCodeRoot>{children}</InlineCodeRoot>;
}
