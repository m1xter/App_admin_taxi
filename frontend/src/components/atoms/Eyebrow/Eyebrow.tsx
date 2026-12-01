import type { ReactNode } from "react";
import { EyebrowRoot } from "./styles";

type EyebrowProps = {
  children: ReactNode;
};

export function Eyebrow({ children }: EyebrowProps) {
  return <EyebrowRoot>{children}</EyebrowRoot>;
}
