import { env } from "@/lib/env";

const apiBase = env.apiUrl;

// Local types: they move to dto.ts after NSwag regeneration.
interface EdgeTrafficDay {
  date: string;
  total: number;
  bots: number;
  likelyHuman: number;
}

interface EdgeStatusMix {
  ok2xx: number;
  redirect3xx: number;
  clientError4xx: number;
  serverError5xx: number;
}

interface EdgeTrafficPath {
  path: string;
  requests: number;
}

interface EdgeTrafficAgent {
  userAgent: string;
  requests: number;
  refused: number;
}

interface EdgeProbing {
  requests: number;
  share: number;
  distinctPaths: number;
  topPaths: EdgeTrafficPath[];
}

export interface EdgeTrafficInsights {
  days: EdgeTrafficDay[];
  statusMix: EdgeStatusMix;
  topPaths: EdgeTrafficPath[];
  topHumanAgents: EdgeTrafficAgent[];
  probing: EdgeProbing;
  totalRequests: number;
  botRequests: number;
}

interface BotInsightsRow {
  name: string;
  category: string;
  requests: number;
  previousRequests: number;
  served: number;
  refused: number;
  errors: number;
  verdict: string;
}

interface BotInsightsCategory {
  category: string;
  requests: number;
}

export interface BotInsights {
  bots: BotInsightsRow[];
  categories: BotInsightsCategory[];
  humanRequests: number;
  botRequests: number;
}

interface SignupInsightsDay {
  date: string;
  signups: number;
  logins: number;
  failedLogins: number;
}

export interface SignupInsights {
  days: SignupInsightsDay[];
  totalSignups: number;
  totalLogins: number;
  totalFailedLogins: number;
}

interface ActivityInsightsDay {
  date: string;
  activeUsers: number;
  requests: number;
  anonymousRequests: number;
}

interface ActivityInsightsEndpoint {
  endpointName: string;
  requests: number;
  p95Ms: number;
  serverErrors: number;
}

interface ActivityInsightsEvent {
  eventType: string;
  total: number;
}

export interface ActivityInsights {
  days: ActivityInsightsDay[];
  topEndpoints: ActivityInsightsEndpoint[];
  topEvents: ActivityInsightsEvent[];
}

// One failing source (for example Cloudflare not configured) must not blank the whole page.
export type InsightResult<T> = { data: T } | { error: string };

function authHeaders(accessToken: string | undefined): HeadersInit {
  return accessToken ? { Authorization: `Bearer ${accessToken}` } : {};
}

async function getInsight<T>(
  name: string,
  accessToken: string | undefined,
  days?: number,
): Promise<InsightResult<T>> {
  try {
    const url = new URL(`${apiBase}/audit/insights/${name}`);
    if (days) url.searchParams.set("days", String(days));

    const response = await fetch(url.toString(), {
      headers: authHeaders(accessToken),
      cache: "no-store",
    });

    if (!response.ok) {
      let detail = "";
      try {
        const problem = (await response.json()) as { detail?: string; title?: string };
        detail = problem.detail ?? problem.title ?? "";
      } catch {
        // Body was not JSON; the status code alone has to do.
      }
      console.error(`[fetchInsights:${name}] ${response.status} ${detail}`);
      return { error: detail ? `${detail} (${response.status})` : `Request failed (${response.status})` };
    }

    return { data: (await response.json()) as T };
  } catch (err) {
    console.error(`[fetchInsights:${name}] error:`, err);
    return { error: "The API could not be reached." };
  }
}

export const fetchTrafficInsights = (token: string | undefined, days: number) =>
  getInsight<EdgeTrafficInsights>("traffic", token, days);

export const fetchBotInsights = (token: string | undefined) =>
  getInsight<BotInsights>("bots", token);

export const fetchSignupInsights = (token: string | undefined, days: number) =>
  getInsight<SignupInsights>("signups", token, days);

export const fetchActivityInsights = (token: string | undefined, days: number) =>
  getInsight<ActivityInsights>("activity", token, days);
