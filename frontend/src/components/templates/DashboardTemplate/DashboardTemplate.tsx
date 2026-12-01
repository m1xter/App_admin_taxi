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
      <PageHeader
        eyebrow="Taxi Admin App"
        title="Admin dashboard"
        subtitle="Next.js talks only to the .NET 10 API. The API owns the Supabase connection."
      />
      <DashboardTemplateContent>{children}</DashboardTemplateContent>
    </PageContainer>
  );
}
