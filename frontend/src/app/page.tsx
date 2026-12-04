import { Suspense } from "react";
import { DashboardSkeleton } from "@/components/organisms/DashboardSkeleton";
import { TaxiSection } from "@/components/organisms/TaxiSection";
import { DashboardTemplate } from "@/components/templates/DashboardTemplate";
import { fetchTaxisFromApi } from "@/lib/api";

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
  const taxiData = await loadTaxis();

  return <TaxiSection ok={taxiData.ok} taxis={taxiData.taxis} />;
}
