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
        label="Database via API"
        value={health?.database ?? "unknown"}
        detail={health?.service ?? "TaxiAdmin.Api"}
      />
    </StatusOverviewRoot>
  );
}
