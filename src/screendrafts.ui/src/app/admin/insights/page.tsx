// app/admin/insights/page.tsx
import Link from "next/link";
import { auth } from "@/auth";
import {
  fetchActivityInsights, fetchBotInsights, fetchSignupInsights, fetchTrafficInsights,
} from "@/services/admin/fetch-insights";
import { Metadata } from "next";
import InsightsTabs from "./insights-tabs";
import OverviewPanel from "./overview-panel";
import TrafficPanel from "./traffic-panel";
import SignupsPanel from "./signups-panel";
import ActivityPanel from "./activity-panel";

export const metadata: Metadata = { title: "Insights — ScreenDrafts Admin" };
export const dynamic = "force-dynamic";

const RANGES = [7, 14, 30];
const DEFAULT_RANGE = 14;

type Props = { searchParams: Promise<{ days?: string }> };

export default async function InsightsPage({ searchParams }: Props) {
  const { days: rawDays } = await searchParams;
  const requested = Number(rawDays);
  const days = RANGES.includes(requested) ? requested : DEFAULT_RANGE;

  const session = await auth();
  const token = session?.accessToken;

  const [traffic, bots, signups, activity] = await Promise.all([
    fetchTrafficInsights(token, days),
    fetchBotInsights(token),
    fetchSignupInsights(token, days),
    fetchActivityInsights(token, days),
  ]);

  return (
    <div className="min-h-screen bg-light-blue">
      <div className="page-x py-8 lg:py-10 max-w-[1200px] mx-auto">
        <p className="font-mono text-[11px] tracking-widest text-sd-ink/50 mb-6">/ ADMIN / INSIGHTS</p>
        <h1 className="font-oswald font-bold text-[36px] sm:text-[48px] lg:text-[56px] leading-none text-sd-ink mb-4">
          INSIGHTS
        </h1>
        <p className="font-serif italic text-[16px] text-sd-ink/70 max-w-2xl mb-6">
          Who visits the site, who signs up, what members do, and whether bots are still crawling.
          Page traffic comes from Cloudflare, so it includes crawlers that never run a script.
        </p>

        <nav aria-label="Date range" className="flex gap-2 mb-8">
          {RANGES.map((range) => (
            <Link
              key={range}
              href={`/admin/insights?days=${range}`}
              aria-current={range === days ? "page" : undefined}
              className={`font-mono text-[12px] tracking-widest px-3 py-2 border transition-colors ${
                range === days
                  ? "bg-sd-ink text-white border-sd-ink"
                  : "bg-white text-sd-ink border-sd-ink/20 hover:border-sd-ink"
              }`}
            >
              {range} DAYS
            </Link>
          ))}
        </nav>

        <InsightsTabs
          overviewPanel={<OverviewPanel days={days} traffic={traffic} bots={bots} signups={signups} activity={activity} />}
          trafficPanel={<TrafficPanel traffic={traffic} bots={bots} />}
          signupsPanel={<SignupsPanel signups={signups} />}
          activityPanel={<ActivityPanel activity={activity} />}
        />
      </div>
    </div>
  );
}
