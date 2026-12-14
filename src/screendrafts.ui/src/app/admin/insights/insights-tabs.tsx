'use client';
// app/admin/insights/insights-tabs.tsx

import { useState } from "react";

type Tab = "OVERVIEW" | "TRAFFIC & BOTS" | "SIGN-UPS" | "ACTIVITY";

const TABS: Tab[] = ["OVERVIEW", "TRAFFIC & BOTS", "SIGN-UPS", "ACTIVITY"];

interface Props {
  overviewPanel: React.ReactNode;
  trafficPanel: React.ReactNode;
  signupsPanel: React.ReactNode;
  activityPanel: React.ReactNode;
}

export default function InsightsTabs({ overviewPanel, trafficPanel, signupsPanel, activityPanel }: Props) {
  const [active, setActive] = useState<Tab>("OVERVIEW");

  return (
    <div>
      <div className="flex gap-0 border-b border-sd-ink/10 mb-6 overflow-x-auto overscroll-x-contain scrollbar-none -mx-4 px-4 sm:mx-0 sm:px-0">
        {TABS.map((tab) => (
          <button
            key={tab}
            onClick={() => setActive(tab)}
            className={`shrink-0 whitespace-nowrap font-oswald font-semibold text-sm tracking-widest uppercase px-4 sm:px-5 py-3 transition-colors ${
              active === tab
                ? "text-sd-ink border-b-[3px] border-sd-red"
                : "text-sd-ink/50 hover:text-sd-ink"
            }`}
          >
            {tab}
          </button>
        ))}
      </div>

      {active === "OVERVIEW" && overviewPanel}
      {active === "TRAFFIC & BOTS" && trafficPanel}
      {active === "SIGN-UPS" && signupsPanel}
      {active === "ACTIVITY" && activityPanel}
    </div>
  );
}
