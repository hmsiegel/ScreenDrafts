// app/admin/insights/activity-panel.tsx
import type { ActivityInsights, InsightResult } from "@/services/admin/fetch-insights";
import { BarRow, Card, Cell, DailyBars, Empty, SectionError, Table, formatDay, formatNumber } from "./insights-ui";

export default function ActivityPanel({ activity }: { activity: InsightResult<ActivityInsights> }) {
  if ("error" in activity) {
    return <Card title="Activity"><SectionError message={`Activity data unavailable: ${activity.error}`} /></Card>;
  }

  const { data } = activity;
  const eventMax = Math.max(1, ...data.topEvents.map((e) => e.total));

  return (
    <div className="flex flex-col gap-6">
      <Card
        title="Signed-in activity"
        note="API calls recorded by the audit trail. Anonymous calls come from server-rendered pages, crawlers and public lookups, so they say more about bots than about members."
      >
        <div className="grid grid-cols-1 lg:grid-cols-2 gap-8">
          <DailyBars
            title="Active users per day"
            columns={data.days.map((d) => ({
              label: formatDay(d.date),
              segments: [{ value: d.activeUsers, className: "bg-sd-ink", name: "active users" }],
            }))}
            legend={[{ className: "bg-sd-ink", name: "Distinct signed-in users" }]}
          />
          <DailyBars
            title="API calls per day"
            columns={data.days.map((d) => ({
              label: formatDay(d.date),
              segments: [
                { value: d.requests, className: "bg-sd-ink", name: "signed-in" },
                { value: d.anonymousRequests, className: "bg-sd-red", name: "anonymous" },
              ],
            }))}
            legend={[
              { className: "bg-sd-ink", name: "Signed-in" },
              { className: "bg-sd-red", name: "Anonymous" },
            ]}
          />
        </div>
      </Card>

      <Card title="Most used endpoints" note="Signed-in calls only. p95 is the response time that 95% of calls beat.">
        {data.topEndpoints.length === 0 ? (
          <Empty>No signed-in calls in this window.</Empty>
        ) : (
          <Table head={["Endpoint", "Calls", "p95", "5xx"]}>
            {data.topEndpoints.map((e) => (
              <tr key={e.endpointName}>
                <Cell first title={e.endpointName}>{e.endpointName}</Cell>
                <Cell>{formatNumber(e.requests)}</Cell>
                <Cell>{formatNumber(e.p95Ms)} ms</Cell>
                <Cell>{formatNumber(e.serverErrors)}</Cell>
              </tr>
            ))}
          </Table>
        )}
      </Card>

      <Card title="What people did" note="Domain events recorded in the window, such as drafts completed or votes cast.">
        {data.topEvents.length === 0 ? (
          <Empty>No events in this window.</Empty>
        ) : (
          <div className="max-w-xl">
            {data.topEvents.map((e) => (
              <BarRow key={e.eventType} label={e.eventType} value={e.total} max={eventMax} />
            ))}
          </div>
        )}
      </Card>
    </div>
  );
}
