// app/admin/insights/traffic-panel.tsx
import type { BotInsights, EdgeTrafficInsights, InsightResult } from "@/services/admin/fetch-insights";
import {
  BarRow, Card, Cell, DailyBars, Empty, SectionError, Table,
  categoryLabel, formatDay, formatNumber,
} from "./insights-ui";

const HUMAN = "bg-sd-ink";
const BOT = "bg-sd-red";

function Verdict({ verdict }: { verdict: string }) {
  const style =
    verdict === "Getting through"
      ? "bg-sd-red/10 text-sd-red"
      : verdict === "Blocked"
        ? "bg-sd-ink/10 text-sd-ink"
        : "border border-sd-ink/30 text-sd-ink";
  return <span className={`inline-block px-2 py-0.5 font-mono text-[11px] ${style}`}>{verdict}</span>;
}

function change(current: number, previous: number): string {
  if (previous === 0) return current === 0 ? "–" : "new";
  const pct = Math.round(((current - previous) / previous) * 100);
  return `${pct > 0 ? "+" : ""}${pct}%`;
}

function BotsCard({ bots }: { bots: InsightResult<BotInsights> }) {
  if ("error" in bots) {
    return <Card title="Bots"><SectionError message={`Bot data unavailable: ${bots.error}`} /></Card>;
  }

  const { data } = bots;
  const botRows = data.bots;
  const gettingThrough = botRows.filter((b) => b.verdict === "Getting through").length;
  const blocked = botRows.filter((b) => b.verdict === "Blocked").length;
  const maxCategory = Math.max(1, ...data.categories.map((c) => c.requests));

  return (
    <Card
      title="Bots, last 7 days"
      note="Page requests at the Cloudflare edge, compared with the 7 days before. “Getting through” means most requests got a page; “Blocked” means most were refused with a 4xx."
    >
      {botRows.length === 0 ? (
        <Empty>No bot traffic in this window.</Empty>
      ) : (
        <>
          <p className="font-mono text-[13px] text-sd-ink mb-4">
            {botRows.length} bots seen · {gettingThrough} getting through · {blocked} blocked
          </p>
          <Table head={["Bot", "Type", "Requests", "Previous", "Change", "Served", "Refused", "Errors", "Verdict"]}>
            {botRows.map((bot) => (
              <tr key={`${bot.category}-${bot.name}`}>
                <Cell first title={bot.name}>{bot.name}</Cell>
                <Cell>{categoryLabel(bot.category)}</Cell>
                <Cell>{formatNumber(bot.requests)}</Cell>
                <Cell>{formatNumber(bot.previousRequests)}</Cell>
                <Cell>{change(bot.requests, bot.previousRequests)}</Cell>
                <Cell>{formatNumber(bot.served)}</Cell>
                <Cell>{formatNumber(bot.refused)}</Cell>
                <Cell>{formatNumber(bot.errors)}</Cell>
                <Cell><Verdict verdict={bot.verdict} /></Cell>
              </tr>
            ))}
          </Table>
          <div className="mt-6 max-w-xl">
            <p className="font-mono text-[11px] tracking-widest uppercase text-sd-ink/50 mb-2">By type</p>
            {data.categories.map((c) => (
              <BarRow key={c.category} label={categoryLabel(c.category)} value={c.requests} max={maxCategory} />
            ))}
          </div>
        </>
      )}
    </Card>
  );
}

export default function TrafficPanel({ traffic, bots }: {
  traffic: InsightResult<EdgeTrafficInsights>;
  bots: InsightResult<BotInsights>;
}) {
  return (
    <div className="flex flex-col gap-6">
      {"error" in traffic ? (
        <Card title="Page traffic"><SectionError message={`Traffic data unavailable: ${traffic.error}`} /></Card>
      ) : (
        <TrafficCards traffic={traffic.data} />
      )}
      <BotsCard bots={bots} />
    </div>
  );
}

function TrafficCards({ traffic }: { traffic: EdgeTrafficInsights }) {
  const mix = traffic.statusMix;
  const mixMax = Math.max(1, mix.ok2xx, mix.redirect3xx, mix.clientError4xx, mix.serverError5xx);
  const pathMax = Math.max(1, ...traffic.topPaths.map((p) => p.requests));

  return (
    <>
      <Card
        title="Page traffic"
        note="HTML page loads counted at the Cloudflare edge, so crawlers and cached pages are included. Cloudflare samples this data, so treat the numbers as estimates."
      >
        <DailyBars
          title="Page requests per day"
          columns={traffic.days.map((d) => ({
            label: formatDay(d.date),
            segments: [
              { value: d.likelyHuman, className: HUMAN, name: "likely human" },
              { value: d.bots, className: BOT, name: "bots" },
            ],
          }))}
          legend={[
            { className: HUMAN, name: "Likely human" },
            { className: BOT, name: "Bots" },
          ]}
        />
        <div className="mt-6 max-w-xl">
          <p className="font-mono text-[11px] tracking-widest uppercase text-sd-ink/50 mb-2">Responses</p>
          <BarRow label="2xx served" value={mix.ok2xx} max={mixMax} />
          <BarRow label="3xx redirects" value={mix.redirect3xx} max={mixMax} />
          <BarRow label="4xx refused" value={mix.clientError4xx} max={mixMax} />
          <BarRow label="5xx errors" value={mix.serverError5xx} max={mixMax} />
        </div>
      </Card>

      <Card
        title="Probing"
        note="Requests for files only a scanner asks for, such as .env files, database dumps and credential backups. None exist on this site. This counts the busiest paths, so the true figure is at least this high."
      >
        {traffic.probing.requests === 0 ? (
          <Empty>No probing seen in this window.</Empty>
        ) : (
          <>
            <p className="font-mono text-[13px] text-sd-ink mb-4">
              {formatNumber(traffic.probing.requests)} requests ({(traffic.probing.share * 100).toFixed(1)}% of page requests)
              across {formatNumber(traffic.probing.distinctPaths)} paths
            </p>
            <Table head={["Probed path", "Requests"]}>
              {traffic.probing.topPaths.map((p) => (
                <tr key={p.path}>
                  <Cell first title={p.path}>{p.path}</Cell>
                  <Cell>{formatNumber(p.requests)}</Cell>
                </tr>
              ))}
            </Table>
          </>
        )}
      </Card>

      <Card title="Top pages">
        {traffic.topPaths.length === 0 ? (
          <Empty>No page requests in this window.</Empty>
        ) : (
          <Table head={["Path", "Requests"]}>
            {traffic.topPaths.map((p) => (
              <tr key={p.path}>
                <Cell first title={p.path}>{p.path}</Cell>
                <Cell>
                  <span className="inline-block w-24 h-1.5 bg-sd-ink/10 mr-3 align-middle">
                    <span className="block h-full bg-sd-ink" style={{ width: `${(p.requests / pathMax) * 100}%` }} />
                  </span>
                  {formatNumber(p.requests)}
                </Cell>
              </tr>
            ))}
          </Table>
        )}
      </Card>

      <Card
        title="Top “human” user agents"
        note="Visitors the classifier did not flag as bots. A busy agent with many refused requests is probably a scraper that copies a browser name."
      >
        {traffic.topHumanAgents.length === 0 ? (
          <Empty>No traffic in this window.</Empty>
        ) : (
          <Table head={["User agent", "Requests", "Refused"]}>
            {traffic.topHumanAgents.map((a) => (
              <tr key={a.userAgent}>
                <Cell first title={a.userAgent}>{a.userAgent}</Cell>
                <Cell>{formatNumber(a.requests)}</Cell>
                <Cell>{formatNumber(a.refused)}</Cell>
              </tr>
            ))}
          </Table>
        )}
      </Card>
    </>
  );
}
