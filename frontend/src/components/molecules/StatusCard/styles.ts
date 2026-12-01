"use client";

import tw from "tailwind-styled-components";

export const StatusCardRoot = tw.article`
  rounded-xl
  border
  border-zinc-200
  p-4
  dark:border-zinc-800
`;

export const StatusCardLabel = tw.p`
  text-xs
  uppercase
  tracking-wide
  text-zinc-500
`;

export const StatusCardValue = tw.p`
  mt-2
  text-xl
  font-semibold
  capitalize
`;

export const StatusCardDetail = tw.p`
  mt-1
  text-sm
  text-zinc-500
`;
