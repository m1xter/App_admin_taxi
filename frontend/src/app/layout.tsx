import type { Metadata } from "next";
import { Geist, Geist_Mono } from "next/font/google";
import { AppShell } from "@/components/atoms/AppShell";
import "./globals.css";

const geistSans = Geist({
  variable: "--font-geist-sans",
  subsets: ["latin"],
});

const geistMono = Geist_Mono({
  variable: "--font-geist-mono",
  subsets: ["latin"],
});

export const metadata: Metadata = {
  title: "Taxi Admin",
  description: "Taxi fleet administration dashboard",
};

export default function RootLayout({ children }: LayoutProps<"/">) {
  return (
    <AppShell
      lang="en"
      className={`${geistSans.variable} ${geistMono.variable}`}
    >
      {children}
    </AppShell>
  );
}
