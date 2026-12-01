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
          running and the database connection is configured on the backend.
        </EmptyState>
      ) : taxis.length === 0 ? (
        <EmptyState>
          No taxis yet. Apply the EF Core migrations with
          <InlineCode>dotnet ef database update</InlineCode>
          and set the connection string in <InlineCode>.env</InlineCode>.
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
                  <TableCell>{taxi.driverName ?? "Unassigned"}</TableCell>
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
