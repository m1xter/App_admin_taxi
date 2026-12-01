import { SkeletonCard } from "@/components/molecules/SkeletonCard";
import { SkeletonPanel } from "@/components/molecules/SkeletonPanel";
import {
  DashboardSkeletonGrid,
  DashboardSkeletonRoot,
} from "./styles";

export function DashboardSkeleton() {
  return (
    <DashboardSkeletonRoot>
      <DashboardSkeletonGrid>
        <SkeletonCard />
        <SkeletonCard />
      </DashboardSkeletonGrid>
      <SkeletonPanel />
    </DashboardSkeletonRoot>
  );
}
