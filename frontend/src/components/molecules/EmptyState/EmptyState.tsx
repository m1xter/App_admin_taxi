import type { ReactNode } from "react";
import { EmptyStateRoot } from "./styles";

type EmptyStateProps = {
  children: ReactNode;
};

export function EmptyState({ children }: EmptyStateProps) {
  return <EmptyStateRoot>{children}</EmptyStateRoot>;
}
