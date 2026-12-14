// app/admin/insights/signups-panel.tsx
import type { InsightResult, SignupInsights } from "@/services/admin/fetch-insights";
import { Card, Cell, DailyBars, SectionError, StatTile, Table, formatDay, formatNumber } from "./insights-ui";

export default function SignupsPanel({ signups }: { signups: InsightResult<SignupInsights> }) {
  if ("error" in signups) {
    return <Card title="Sign-ups"><SectionError message={`Sign-up data unavailable: ${signups.error}`} /></Card>;
  }

  const { data } = signups;

  return (
    <div className="flex flex-col gap-6">
      <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
        <StatTile label="Sign-ups" value={formatNumber(data.totalSignups)} />
        <StatTile label="Logins" value={formatNumber(data.totalLogins)} />
        <StatTile label="Failed logins" value={formatNumber(data.totalFailedLogins)} />
      </div>

      <Card
        title="Sign-ups and logins"
        note="Sign-ups count registration events, once per user. Logins come from Keycloak events. Neither goes back before the audit trail began."
      >
        <div className="grid grid-cols-1 lg:grid-cols-2 gap-8">
          <DailyBars
            title="Sign-ups per day"
            columns={data.days.map((d) => ({
              label: formatDay(d.date),
              segments: [{ value: d.signups, className: "bg-sd-red", name: "sign-ups" }],
            }))}
            legend={[{ className: "bg-sd-red", name: "Sign-ups" }]}
          />
          <DailyBars
            title="Logins per day"
            columns={data.days.map((d) => ({
              label: formatDay(d.date),
              segments: [
                { value: d.logins, className: "bg-sd-ink", name: "logins" },
                { value: d.failedLogins, className: "bg-sd-red", name: "failed" },
              ],
            }))}
            legend={[
              { className: "bg-sd-ink", name: "Logins" },
              { className: "bg-sd-red", name: "Failed" },
            ]}
          />
        </div>
      </Card>

      <Card title="Daily detail">
        <Table head={["Day", "Sign-ups", "Logins", "Failed"]}>
          {[...data.days].reverse().map((d) => (
            <tr key={d.date}>
              <Cell first>{formatDay(d.date)}</Cell>
              <Cell>{formatNumber(d.signups)}</Cell>
              <Cell>{formatNumber(d.logins)}</Cell>
              <Cell>{formatNumber(d.failedLogins)}</Cell>
            </tr>
          ))}
        </Table>
      </Card>
    </div>
  );
}
