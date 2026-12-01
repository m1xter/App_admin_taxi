import { MutedText } from "@/components/atoms/MutedText";
import { SectionTitle } from "@/components/atoms/SectionTitle";
import { SectionHeaderRoot } from "./styles";

type SectionHeaderProps = {
  title: string;
  meta?: string;
};

export function SectionHeader({ title, meta }: SectionHeaderProps) {
  return (
    <SectionHeaderRoot>
      <SectionTitle>{title}</SectionTitle>
      {meta ? <MutedText>{meta}</MutedText> : null}
    </SectionHeaderRoot>
  );
}
