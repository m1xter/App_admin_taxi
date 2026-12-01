import { InlineCode } from "@/components/atoms/InlineCode";
import { Table } from "@/components/atoms/Table";
import {
  TableCell,
  TableCellCapitalize,
  TableCellStrong,
} from "@/components/atoms/TableCell";
import { TableHead } from "@/components/atoms/TableHead";
import { TableHeaderCell } from "@/components/atoms/TableHeaderCell";
import { TableRow } from "@/components/atoms/TableRow";
import { TableShell } from "@/components/atoms/TableShell";
import { EmptyState } from "@/components/molecules/EmptyState";
import { SectionHeader } from "@/components/molecules/SectionHeader";
import type { Taxi } from "@/lib/api";
import { TaxiSectionRoot } from "./styles";

type TaxiSectionProps = {
  taxis: Taxi[];
  ok: boolean;
};

export function TaxiSection({ taxis, ok }: TaxiSectionProps) {
  return (
    <TaxiSectionRoot>
      <SectionHeader title="Taxis" meta={`${taxis.length} record(s)`} />

      {!ok ? (
        <EmptyState>
          Could not load taxis from the API. Check that the .NET service is
          running and Supabase is configured on the backend.
        </EmptyState>
      ) : taxis.length === 0 ? (
        <EmptyState>
          No taxis yet. Create the table in Supabase with
          <InlineCode>supabase/schema.sql</InlineCode>
          and set backend credentials in <InlineCode>.env</InlineCode>.
        </EmptyState>
      ) : (
        <TableShell>
          <Table>
            <TableHead>
              <tr>
                <TableHeaderCell>Plate</TableHeaderCell>
                <TableHeaderCell>Driver</TableHeaderCell>
                <TableHeaderCell>Status</TableHeaderCell>
              </tr>
            </TableHead>
            <tbody>
              {taxis.map((taxi) => (
                <TableRow key={taxi.id}>
                  <TableCellStrong>{taxi.plate}</TableCellStrong>
                  <TableCell>{taxi.driverName}</TableCell>
                  <TableCellCapitalize>{taxi.status}</TableCellCapitalize>
                </TableRow>
              ))}
            </tbody>
          </Table>
        </TableShell>
      )}
    </TaxiSectionRoot>
  );
}
