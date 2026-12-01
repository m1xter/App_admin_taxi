import {
  StatusCardDetail,
  StatusCardLabel,
  StatusCardRoot,
  StatusCardValue,
} from "./styles";

type StatusCardProps = {
  label: string;
  value: string;
  detail: string;
};

export function StatusCard({ label, value, detail }: StatusCardProps) {
  return (
    <StatusCardRoot>
      <StatusCardLabel>{label}</StatusCardLabel>
      <StatusCardValue>{value}</StatusCardValue>
      <StatusCardDetail>{detail}</StatusCardDetail>
    </StatusCardRoot>
  );
}
