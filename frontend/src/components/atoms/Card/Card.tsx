import type { ReactNode } from "react";
import {
  CardDetailRoot,
  CardLabelRoot,
  CardRoot,
  CardValueRoot,
} from "./styles";

type CardProps = {
  children: ReactNode;
};

export function Card({ children }: CardProps) {
  return <CardRoot>{children}</CardRoot>;
}

export function CardLabel({ children }: CardProps) {
  return <CardLabelRoot>{children}</CardLabelRoot>;
}

export function CardValue({ children }: CardProps) {
  return <CardValueRoot>{children}</CardValueRoot>;
}

export function CardDetail({ children }: CardProps) {
  return <CardDetailRoot>{children}</CardDetailRoot>;
}
