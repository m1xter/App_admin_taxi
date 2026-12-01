import { Suspense } from "react";
import { DashboardSkeleton } from "@/components/organisms/DashboardSkeleton";
import { StatusOverview } from "@/components/organisms/StatusOverview";
import { TaxiSection } from "@/components/organisms/TaxiSection";
import { DashboardTemplate } from "@/components/templates/DashboardTemplate";
import { fetchHealth, fetchTaxisFromApi } from "@/lib/api";

async function loadStatus() {
  try {
    return await fetchHealth();
  } catch {
    return null;
  }
}

async function loadTaxis() {
  try {
    const taxis = await fetchTaxisFromApi();
    return { ok: true as const, taxis };
  } catch {
    return { ok: false as const, taxis: [] };
  }
}

export default function HomePage() {
  return (
    <DashboardTemplate>
      <Suspense fallback={<DashboardSkeleton />}>
        <DashboardContent />
      </Suspense>
    </DashboardTemplate>
  );
}

async function DashboardContent() {
  const [health, taxiData] = await Promise.all([loadStatus(), loadTaxis()]);

  return (
    <>
      <StatusOverview health={health} />
      <TaxiSection ok={taxiData.ok} taxis={taxiData.taxis} />
    </>
  );
}
