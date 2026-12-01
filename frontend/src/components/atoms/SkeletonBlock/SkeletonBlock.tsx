import { SkeletonBlockRoot } from "./styles";

type SkeletonBlockProps = {
  className?: string;
};

export function SkeletonBlock({ className }: SkeletonBlockProps) {
  return <SkeletonBlockRoot className={className} />;
}
