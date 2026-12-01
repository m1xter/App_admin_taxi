import type { ReactNode } from "react";
import { SubtitleRoot } from "./styles";

type SubtitleProps = {
  children: ReactNode;
};

export function Subtitle({ children }: SubtitleProps) {
  return <SubtitleRoot>{children}</SubtitleRoot>;
}
