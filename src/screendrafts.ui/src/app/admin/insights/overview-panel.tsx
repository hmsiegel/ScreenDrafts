// app/admin/insights/overview-panel.tsx
import type {
  ActivityInsights, BotInsights, EdgeTrafficInsights, InsightResult, SignupInsights,
} from "@/services/admin/fetch-insights";
import { Card, DailyBars, SectionError, StatTile, formatDay, formatNumber } from "./insights-ui";

interface Props {
  days: number;
  traffic: InsightResult<EdgeTrafficInsights>;
  bots: InsightResult<BotInsights>;
  signups: InsightResult<SignupInsights>;
  activity: InsightResult<ActivityInsights>;
}

export default function OverviewPanel({ days, traffic, bots, signups, activity }: Props) {
  const errors = [
    "error" in traffic ? `Traffic: ${traffic.error}` : null,
    "error" in bots ? `Bots: ${bots.error}` : null,
    "error" in signups ? `Sign-ups: ${signups.error}` : null,
    "error" in activity ? `Activity: ${activity.error}` : null,
  ].filter((e): e is string => e !== null);

  const humanViews = "data" in traffic ? traffic.data.totalRequests - traffic.data.botRequests : null;
  const botViews = "data" in traffic ? traffic.data.botRequests : null;
  const probing = "data" in traffic ? traffic.data.probing.requests : null;
  const gettingThrough = "data" in bots ? bots.data.bots.filter((b) => b.verdict === "Getting through").length : null;
  const peakActive = "data" in activity ? Math.max(0, ...activity.data.days.map((d) => d.activeUsers)) : null;

  const show = (value: number | null) => (value === null ? "–" : formatNumber(value));

  return (
    <div className="flex flex-col gap-6">
      {errors.map((message) => <SectionError key={message} message={message} />)}

      <div className="grid grid-cols-2 lg:grid-cols-3 gap-4">
        <StatTile label="Page views" value={show(humanViews)} hint={`likely human, ${days} days`} />
        <StatTile label="Bot requests" value={show(botViews)} hint={`${days} days`} />
        <StatTile label="Probing" value={show(probing)} hint="scanner requests for secret files" />
        <StatTile label="Sign-ups" value={"data" in signups ? formatNumber(signups.data.totalSignups) : "–"} hint={`${days} days`} />
        <StatTile label="Peak active users" value={show(peakActive)} hint="busiest day, signed in" />
        <StatTile label="Bots getting through" value={show(gettingThrough)} hint="most requests served, last 7 days" />
      </div>

      {"data" in traffic && (
        <Card title="Page traffic">
          <DailyBars
            title="Page requests per day"
            columns={traffic.data.days.map((d) => ({
              label: formatDay(d.date),
              segments: [
                { value: d.likelyHuman, className: "bg-sd-ink", name: "likely human" },
                { value: d.bots, className: "bg-sd-red", name: "bots" },
              ],
            }))}
            legend={[
              { className: "bg-sd-ink", name: "Likely human" },
              { className: "bg-sd-red", name: "Bots" },
            ]}
          />
        </Card>
      )}
    </div>
  );
}
