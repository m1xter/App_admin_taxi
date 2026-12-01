import { StatusCard } from "@/components/molecules/StatusCard";
import type { HealthResponse } from "@/lib/api";
import { StatusOverviewRoot } from "./styles";

type StatusOverviewProps = {
  health: HealthResponse | null;
};

export function StatusOverview({ health }: StatusOverviewProps) {
  return (
    <StatusOverviewRoot>
      <StatusCard
        label="API .NET 10"
        value={health?.status === "ok" ? "Online" : "Offline"}
        detail={health?.framework ?? "No response"}
      />
      <StatusCard
        label="Supabase via API"
        value={health?.supabase ?? "unknown"}
        detail={health?.service ?? "TaxiAdmin.Api"}
      />
    </StatusOverviewRoot>
  );
}
