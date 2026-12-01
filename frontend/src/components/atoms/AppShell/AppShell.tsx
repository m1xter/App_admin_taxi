import type { ReactNode } from "react";
import { BodyRoot, HtmlRoot } from "./styles";

type AppShellProps = {
  lang?: string;
  className?: string;
  children: ReactNode;
};

export function AppShell({ lang = "en", className, children }: AppShellProps) {
  return (
    <HtmlRoot lang={lang} className={className}>
      <BodyRoot>{children}</BodyRoot>
    </HtmlRoot>
  );
}
