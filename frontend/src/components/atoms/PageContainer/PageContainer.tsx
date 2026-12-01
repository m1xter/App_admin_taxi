import type { ReactNode } from "react";
import { PageContainerRoot } from "./styles";

type PageContainerProps = {
  children: ReactNode;
};

export function PageContainer({ children }: PageContainerProps) {
  return <PageContainerRoot>{children}</PageContainerRoot>;
}
