import type { ReactNode } from "react";
import { PageContainer } from "@/components/atoms/PageContainer";
import { PageHeader } from "@/components/organisms/PageHeader";
import { DashboardTemplateContent } from "./styles";

type DashboardTemplateProps = {
  children: ReactNode;
};

export function DashboardTemplate({ children }: DashboardTemplateProps) {
  return (
    <PageContainer>
      <PageHeader eyebrow="Taxi Admin App" title="Admin dashboard" />
      <DashboardTemplateContent>{children}</DashboardTemplateContent>
    </PageContainer>
  );
}
