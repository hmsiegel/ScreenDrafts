'use client';
// components/analytics.tsx

import { Analytics, type BeforeSendEvent } from "@vercel/analytics/next";

// Admin pages are private. Drop their events so they never reach the dashboard or the event quota.
function skipAdminPages(event: BeforeSendEvent): BeforeSendEvent | null {
  return new URL(event.url, "https://screen-drafts.com").pathname.startsWith("/admin") ? null : event;
}

export default function SiteAnalytics() {
  return <Analytics beforeSend={skipAdminPages} />;
}
