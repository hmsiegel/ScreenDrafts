import { env } from "@/lib/env";
import {
  CampaignResponse,
  CategoryResponse,
  CreatedResponse,
  GetDraftCategoryResponse,
  GetDrafterTeamMemberResponse,
  GetMediaByTmdbIdsResponse,
  ListPredictionSeasonsResponse,
  SearchDraftsResponse,
  SearchHostResponse,
  SeriesResponse,
  SmartEnumResponse,
} from "@/lib/dto";
import { PositionConfig } from "@/app/admin/drafts/new/positions-editor";
import { PREDICTION_MODE_VALUES, PredictionConfig } from "@/app/admin/drafts/new/prediction-rules-section";

export type AdminDraftListItem = SearchDraftsResponse;

export interface AdminSeriesOption {
  publicId: string;
  name: string;
  allowedDraftTypes: SmartEnumResponse[];
  defaultDraftType?: SmartEnumResponse;
  kindValue: number;
}

export interface AdminHostOption {
  publicId: string;
  personPublicId: string;
  displayName: string;
}

export interface AdminDrafterOption {
  publicId: string;
  personPublicId: string;
  displayName: string;
  isRetired: boolean;
}

export interface AdminDrafterTeamOption {
  publicId: string;
  name: string;
  numberOfDrafters: number;
}

export interface DraftPartParticipant {
  participantIdValue: string; // Guid as string
  participantKindValue: SmartEnumResponse;
  participantPublicId: string | null;
  displayName: string | null;
  personPublicId: string | null;
  isPhantom?: boolean | null;
}

export interface DraftPartHost {
  hostPublicId: string;
  displayName: string;
  personPublicId: string | null;
}

export interface DraftPartCommunityFilmRule {
  publicId: string;
  ruleKind: SmartEnumResponse;
  targetSlot: number | null;
  tmdbId: number | null;
  title: string | null;
}

export interface DraftPart {
  publicId: string;
  partIndex: number;
  draftType: SmartEnumResponse;
  status: SmartEnumResponse;
  primaryHost: DraftPartHost | null;
  coHosts: DraftPartHost[];
  participants: DraftPartParticipant[];
  maxCommunityPicks: number;
  maxCommunityVetoes: number;
  communityFilmRules: DraftPartCommunityFilmRule[];
  boostersChampionAssignments: AdminBoostersChampionAssignment[];
  minPosition: number | null;
  maxPosition: number | null;
  scheduledForUtc: string | null;
}

export interface AdminDraftDetail {
  publicId: string;
  title: string;
  description: string | null;
  draftType: SmartEnumResponse;
  draftStatus: SmartEnumResponse;
  seriesPublicId: string | null;
  seriesName: string | null;
  episodeNumber: number | null;
  campaignPublicId: string | null;
  campaignName: string | null;
  imagePath: string | null;
  // Bug fix: edit-draft-form.tsx already reads draft.fungibleTokenName — this was never
  // actually added to the interface, which is a compile error, not a runtime one.
  fungibleTokenName: string | null;
  isHostless: boolean;
  restrictedTvSeriesTmdbId?: number | null;
  restrictedTvSeriesTitle?: string | null;
  categories: GetDraftCategoryResponse[];
  parts: DraftPart[];
}

export interface UnreleasedDraftPart {
  draftPartPublicId: string;
  draftPublicId: string;
  draftTitle: string;
  partIndex: number;
  draftType: number;
  seriesPublicId: string;
  seriesName: string;
}

export interface CreateDraftPositionBody {
  name: string;
  picks: number[];
  hasBonusVeto: boolean;
  hasBonusVetoOverride: boolean;
  hasBonusFungibleToken: boolean;
}

export interface CreateDraftCommunityBody {
  maxCommunityPicks: number;
  maxCommunityVetoes: number;
  filmRules: Array<{
    ruleKind: number;
    targetSlot: number | null;
    tmdbId: number | null;
  }>;
}

export interface CreateDraftPartBody {
  partIndex: number;
  minimumPosition: number;
  maximumPosition: number;
  community: CreateDraftCommunityBody | null;
  positions: CreateDraftPositionBody[];
}

export interface CreateDraftBody {
  title: string;
  draftType: number;
  seriesId: string;
  parts: CreateDraftPartBody[];
  hosts: Array<{ hostPublicId: string; hostRole: number }>;
  drafterIds: string[];
  teamIds: string[];
  categoryIds: string[];
  campaignId: string | null;
  releaseChannel: number; // 0 = MainFeed, 1 = Patreon
}

export interface DraftPartPredictionRulesDto {
  predictionMode: number;
  requiredCount: number;
  topN: number | null;
  deadlineUtc: string | null;
}

export interface DraftPartPredictorDto {
  contestantPublicId: string;
  contestantDisplayName: string;
  allowedSubmitterPersonPublicId: string | null;
  allowedSubmitterDisplayName: string | null;
}

export interface ImdbPersonSearchResult {
  imdbId: string;
  name: string;
  description?: string | null;
  photoUrl?: string | null;
}

const apiBase = env.apiUrl;

function authHeaders(accessToken: string | undefined): HeadersInit {
  return accessToken ? { Authorization: `Bearer ${accessToken}` } : {};
}

function toUtcIso(deadlineUtc: string | null): string | null {
  if (!deadlineUtc) return null;
  const parsed = new Date(deadlineUtc);
  return isNaN(parsed.getTime()) ? null : parsed.toISOString();
}

export async function listAdminDrafts(
  accessToken: string | undefined,
  draftStatus?: number,
  page = 1,
  pageSize = 50,
  includeDeleted = false
): Promise<AdminDraftListItem[]> {
  try {
    const headers = authHeaders(accessToken);
    const url = new URL(`${apiBase}/drafts/search`);
    url.searchParams.set("page", String(page));
    url.searchParams.set("pageSize", String(pageSize));
    if (draftStatus !== undefined) {
      url.searchParams.set("status", String(draftStatus));
    }
    if (includeDeleted) {
      url.searchParams.set("includeDeleted", "true");
    }

    let response = await fetch(url.toString(), { headers, cache: "no-store" });

    if (response.status === 403 && includeDeleted) {
      url.searchParams.delete("includeDeleted");
      response = await fetch(url.toString(), { headers, cache: "no-store" });
    }

    if (!response.ok) return [];
    const data = await response.json() as { items?: AdminDraftListItem[] };
    return data.items ?? [];
  } catch (err) {
    console.error("[listAdminDrafts]", err);
    return [];
  }
}

export async function listAdminActiveDrafts(
  accessToken: string | undefined,
  includeDeleted = false
) {
  const [created, inProgress, paused] = await Promise.all([
    listAdminDrafts(accessToken, 0, 1, 50, includeDeleted),
    listAdminDrafts(accessToken, 2, 1, 50, includeDeleted),
    listAdminDrafts(accessToken, 3, 1, 50, includeDeleted),
  ]);
  return [...created, ...inProgress, ...paused];
}

export async function listUnreleasedDraftParts(
  accessToken: string | undefined,
  draftPublicId?: string,
  page = 1,
  pageSize = 100
): Promise<UnreleasedDraftPart[]> {
  try {
    const url = new URL(`${apiBase}/draft-parts/unreleased`);
    url.searchParams.set("page", String(page));
    url.searchParams.set("pageSize", String(pageSize));
    if (draftPublicId) url.searchParams.set("draftPublicId", draftPublicId);

    const response = await fetch(url.toString(), {
      headers: authHeaders(accessToken),
      cache: "no-store",
    });
    if (!response.ok) return [];
    const data = (await response.json()) as { items?: UnreleasedDraftPart[] };
    return data.items ?? [];
  } catch (err) {
    console.error("[listUnreleasedDraftParts]", err);
    return [];
  }
}

export async function listAllSeries(
  accessToken: string | undefined
): Promise<AdminSeriesOption[]> {
  try {
    const response = await fetch(`${apiBase}/series`, {
      headers: authHeaders(accessToken),
      cache: "no-store",
    });
    if (!response.ok) return [];
    const data = await response.json() as { items?: SeriesResponse[] };
    return (data.items ?? []).map((s) => {
      return {
        publicId: s.publicId ?? "",
        name: s.name ?? "",
        allowedDraftTypes: s.allowedDraftTypes ?? [],
        defaultDraftType: s.defaultDraftType,
        kindValue: (s.kind as SmartEnumResponse)?.value ?? 0,
      };
    });
  } catch (err) {
    console.error("[listAllSeries]", err);
    return [];
  }
}

export async function searchAllHosts(
  accessToken: string | undefined,
  name?: string
): Promise<AdminHostOption[]> {
  try {
    const url = new URL(`${apiBase}/hosts/search`);
    url.searchParams.set("page", "1");
    url.searchParams.set("pageSize", "200");
    if (name) url.searchParams.set("name", name);

    const response = await fetch(url.toString(), {
      headers: authHeaders(accessToken),
      cache: "no-store",
    });
    if (!response.ok) return [];

    const data = await response.json() as { items?: SearchHostResponse[] };
    return (data.items ?? []).map((h) => ({
      publicId: h.publicId,
      personPublicId: h.personPublicId,
      displayName: h.displayName ?? `${h.firstName} ${h.lastName}`.trim(),
    }));
  } catch (err) {
    console.error("[searchAllHosts]", err);
    return [];
  }
}

export async function searchDrafters(
  accessToken: string | undefined,
  name?: string,
  retired = false,
  page = 1,
  pageSize = 500
): Promise<AdminDrafterOption[]> {
  try {
    const url = new URL(`${apiBase}/drafters/search`);
    url.searchParams.set("page", String(page));
    url.searchParams.set("pageSize", String(pageSize));
    url.searchParams.set("retired", String(retired));
    if (name) url.searchParams.set("name", name);
    const response = await fetch(url.toString(), {
      headers: authHeaders(accessToken),
      cache: "no-store",
    });
    if (!response.ok) return [];
    const data = (await response.json()) as {
      items?: {
        publicId: string;
        personPublicId: string;
        displayName: string;
        isRetired: boolean;
      }[];
    };
    return data.items ?? [];
  } catch (err) {
    console.error("[searchDrafters]", err);
    return [];
  }
}

export async function searchDrafterTeams(
  accessToken: string | undefined,
  name?: string,
  page = 1,
  pageSize = 200
): Promise<AdminDrafterTeamOption[]> {
  try {
    const url = new URL(`${apiBase}/drafter-teams/search`);
    url.searchParams.set("page", String(page));
    url.searchParams.set("pageSize", String(pageSize));
    if (name) url.searchParams.set("name", name);
    const response = await fetch(url.toString(), {
      headers: authHeaders(accessToken),
      cache: "no-store",
    });
    if (!response.ok) return [];
    const data = (await response.json()) as {
      items?: AdminDrafterTeamOption[];
    };
    return data.items ?? [];
  } catch (err) {
    console.error("[searchDrafterTeams]", err);
    return [];
  }
}

export interface DrafterTeamDetail {
  publicId: string;
  name: string;
  numberOfDrafters: number;
  members: GetDrafterTeamMemberResponse[];
}

export async function getDrafterTeam(
  accessToken: string | undefined,
  publicId: string
): Promise<DrafterTeamDetail | null> {
  try {
    const response = await fetch(`${apiBase}/drafter-teams/${encodeURIComponent(publicId)}`, {
      headers: authHeaders(accessToken),
      cache: "no-store",
    });
    if (!response.ok) return null;
    const data = (await response.json()) as {
      publicId?: string;
      name?: string;
      numberOfDrafters?: number;
      members?: GetDrafterTeamMemberResponse[];
    };
    if (!data.publicId || !data.name) return null;
    return {
      publicId: data.publicId,
      name: data.name,
      numberOfDrafters: data.numberOfDrafters ?? 0,
      members: data.members ?? [],
    };
  } catch (err) {
    console.error("[getDrafterTeam]", err);
    return null;
  }
}

// Returns the new team's publicId, mirroring CreateDrafterTeamCommand's response shape
// (CreatedResponse { publicId }) — see the Create feature's Endpoint.cs.
export async function createDrafterTeam(
  accessToken: string,
  name: string
): Promise<string> {
  const response = await fetch(`${apiBase}/drafter-teams`, {
    method: "POST",
    headers: { ...authHeaders(accessToken), "Content-Type": "application/json" },
    body: JSON.stringify({ name }),
  });
  if (!response.ok) {
    throw new Error(await response.text().catch(() => "Failed to create drafter team."));
  }
  const data = (await response.json()) as { publicId: string };
  return data.publicId;
}

// NOTE: route shape (drafterTeamId in the path, drafterId in the body for add; both in
// the path for remove) is inferred from AddDrafterToTeamCommand/RemoveDrafterFromTeamCommand
// and the DrafterTeamRoutes.Membership / MembershipWithDrafterId naming — I don't have
// AddDrafterToTeamRequest.cs/RemoveDrafterFromTeamRequest.cs to confirm the exact
// [FromRoute] vs body split. Verify against those before relying on this.
export async function addDrafterToTeam(
  accessToken: string,
  drafterTeamId: string,
  drafterId: string
): Promise<void> {
  const response = await fetch(
    `${apiBase}/drafter-teams/${encodeURIComponent(drafterTeamId)}/members`,
    {
      method: "POST",
      headers: { ...authHeaders(accessToken), "Content-Type": "application/json" },
      body: JSON.stringify({ drafterTeamId, drafterId }),
    }
  );
  if (!response.ok) {
    throw new Error(await response.text().catch(() => "Failed to add drafter to team."));
  }
}

export async function removeDrafterFromTeam(
  accessToken: string,
  drafterTeamId: string,
  drafterId: string
): Promise<void> {
  const response = await fetch(
    `${apiBase}/drafter-teams/${encodeURIComponent(drafterTeamId)}/members/${encodeURIComponent(drafterId)}`,
    {
      method: "DELETE",
      headers: authHeaders(accessToken),
    }
  );
  if (!response.ok) {
    throw new Error(await response.text().catch(() => "Failed to remove drafter from team."));
  }
}

export async function updateDrafterTeamName(
  accessToken: string,
  drafterTeamId: string,
  name: string
): Promise<void> {
  const response = await fetch(`${apiBase}/drafter-teams/${encodeURIComponent(drafterTeamId)}`, {
    method: "PUT",
    headers: { ...authHeaders(accessToken), "Content-Type": "application/json" },
    body: JSON.stringify({ drafterTeamId, name }),
  });
  if (!response.ok) {
    throw new Error(await response.text().catch(() => "Failed to rename drafter team."));
  }
}

// ── Booster's Champion assignments (Legends Mega) ────────────────────────────
// A specific film reserved for a specific drafter to play on the Legends community's
// behalf — the drafter can play it at any board slot, but nobody else can play THAT film.
// Unrelated to CommunityFilmRule's slot-based BoostersPick rule kind; see
// BoostersChampionAssignment.cs's remarks on the backend for why these are separate.

export interface AdminBoostersChampionAssignment {
  publicId: string;
  assignedDrafterPublicId: string;
  assignedDrafterDisplayName: string;
  tmdbId: number | null;
  title: string | null;
}

export async function addBoostersChampionAssignment(
  accessToken: string,
  draftPartId: string,
  assignedDrafterPublicId: string,
  tmdbId: number | null
): Promise<string> {
  const response = await fetch(
    `${apiBase}/draft-parts/${encodeURIComponent(draftPartId)}/boosters-champion-assignments`,
    {
      method: "POST",
      headers: { ...authHeaders(accessToken), "Content-Type": "application/json" },
      body: JSON.stringify({ draftPartId, assignedDrafterPublicId, tmdbId }),
    }
  );
  if (!response.ok) {
    throw new Error(
      await response.text().catch(() => "Failed to add Booster's Champion assignment.")
    );
  }
  const data = (await response.json()) as { publicId: string };
  return data.publicId;
}

export async function assignFilmToBoostersChampionAssignment(
  accessToken: string,
  draftPartId: string,
  assignmentPublicId: string,
  tmdbId: number
): Promise<void> {
  const response = await fetch(
    `${apiBase}/draft-parts/${encodeURIComponent(draftPartId)}/boosters-champion-assignments/${encodeURIComponent(assignmentPublicId)}/film`,
    {
      method: "PUT",
      headers: { ...authHeaders(accessToken), "Content-Type": "application/json" },
      body: JSON.stringify({ draftPartId, assignmentPublicId, tmdbId }),
    }
  );
  if (!response.ok) {
    throw new Error(
      await response.text().catch(() => "Failed to assign the film.")
    );
  }
}

export async function removeBoostersChampionAssignment(
  accessToken: string,
  draftPartId: string,
  assignmentPublicId: string
): Promise<void> {
  const response = await fetch(
    `${apiBase}/draft-parts/${encodeURIComponent(draftPartId)}/boosters-champion-assignments/${encodeURIComponent(assignmentPublicId)}`,
    {
      method: "DELETE",
      headers: authHeaders(accessToken),
    }
  );
  if (!response.ok) {
    throw new Error(
      await response.text().catch(() => "Failed to remove the assignment.")
    );
  }
}

export async function listAllCategories(
  accessToken: string | undefined
): Promise<CategoryResponse[]> {
  try {
    const response = await fetch(`${apiBase}/categories`, {
      headers: authHeaders(accessToken),
      cache: "no-store",
    });
    if (!response.ok) return [];
    const data = await response.json() as { items?: CategoryResponse[] };
    return (data.items ?? []).filter((c) => !c.isDeleted);
  } catch (err) {
    console.error("[listAllCategories]", err);
    return [];
  }
}

export async function listAllCampaigns(
  accessToken: string | undefined
): Promise<CampaignResponse[]> {
  try {
    const response = await fetch(`${apiBase}/campaigns`, {
      headers: authHeaders(accessToken),
      cache: "no-store",
    });
    if (!response.ok) return [];
    const data = await response.json() as { items?: CampaignResponse[] };
    return (data.items ?? []).filter((c) => !c.isDeleted);
  } catch (err) {
    console.error("[listAllCampaigns]", err);
    return [];
  }
}

export async function getDraft(
  accessToken: string | undefined,
  draftPublicId: string
): Promise<AdminDraftDetail | null> {
  try {
    const response = await fetch(
      `${apiBase}/drafts/${encodeURIComponent(draftPublicId)}`,
      {
        headers: authHeaders(accessToken),
        cache: "no-store",
      }
    );
    if (!response.ok) return null;
    return (await response.json()) as AdminDraftDetail;
  } catch (err) {
    console.error("[getDraft]", err);
    return null;
  }
}

// ── Mutation helpers (used in 'use client' form via server action or direct fetch) ──

export async function createDraft(
  accessToken: string,
  body: CreateDraftBody
): Promise<CreatedResponse> {
  const response = await fetch(`${apiBase}/drafts`, {
    method: "POST",
    headers: {
      Authorization: `Bearer ${accessToken}`,
      "Content-Type": "application/json",
    },
    body: JSON.stringify(body),
  });
  if (!response.ok) {
    const text = await response.text().catch(() => response.statusText);
    throw new Error(`POST /drafts failed (${response.status}): ${text}`);
  }
  return response.json() as Promise<CreatedResponse>;
}

export async function createDraftPart(
  accessToken: string,
  draftPublicId: string,
  body: { publicId: string; partIndex: number; minimumPosition: number; maximumPosition: number }
): Promise<string> {
  const response = await fetch(`${apiBase}/drafts/${encodeURIComponent(draftPublicId)}/parts`, {
    method: "POST",
    headers: {
      Authorization: `Bearer ${accessToken}`,
      "Content-Type": "application/json",
    },
    body: JSON.stringify(body),
  });
  if (!response.ok) {
    const text = await response.text().catch(() => response.statusText);
    throw new Error(`POST /drafts/${draftPublicId}/parts failed (${response.status}): ${text}`);
  }
  // Returns the new part publicId as a JSON string
  const data = (await response.json()) as { publicId: string };
  return data.publicId;
}

export async function addHostToDraftPart(
  accessToken: string,
  draftPartId: string,
  body: { draftPartId: string; hostPublicId: string; hostRole: number }
): Promise<void> {
  const response = await fetch(
    `${apiBase}/draft-parts/${encodeURIComponent(draftPartId)}/hosts`,
    {
      method: "POST",
      headers: {
        Authorization: `Bearer ${accessToken}`,
        "Content-Type": "application/json",
      },
      body: JSON.stringify(body),
    }
  );
  if (!response.ok) {
    const text = await response.text().catch(() => response.statusText);
    throw new Error(`POST /draft-parts/${draftPartId}/hosts failed (${response.status}): ${text}`);
  }
}

export async function addParticipantToDraftPart(
  accessToken: string,
  draftPartId: string,
  body: { draftPartId: string; participantPublicId: string; participantKind: number }
): Promise<void> {
  const response = await fetch(
    `${apiBase}/draft-parts/${encodeURIComponent(draftPartId)}/participants`,
    {
      method: "POST",
      headers: {
        Authorization: `Bearer ${accessToken}`,
        "Content-Type": "application/json",
      },
      body: JSON.stringify(body),
    }
  );
  if (!response.ok) {
    const text = await response.text().catch(() => response.statusText);
    throw new Error(
      `POST /draft-parts/${draftPartId}/participants failed (${response.status}): ${text}`
    );
  }
}

export async function setDraftCategories(
  accessToken: string,
  draftPublicId: string,
  categoryIds: string[]
): Promise<void> {
  const response = await fetch(
    `${apiBase}/drafts/${encodeURIComponent(draftPublicId)}/categories`,
    {
      method: "PUT",
      headers: {
        Authorization: `Bearer ${accessToken}`,
        "Content-Type": "application/json",
      },
      body: JSON.stringify({ publicId: draftPublicId, categoryIds }),
    }
  );
  if (!response.ok) {
    const text = await response.text().catch(() => response.statusText);
    throw new Error(
      `PUT /drafts/${draftPublicId}/categories failed (${response.status}): ${text}`
    );
  }
}

export async function setDraftCampaign(
  accessToken: string,
  draftPublicId: string,
  campaignId: string
): Promise<void> {
  const response = await fetch(
    `${apiBase}/drafts/${encodeURIComponent(draftPublicId)}/campaign`,
    {
      method: "PUT",
      headers: {
        Authorization: `Bearer ${accessToken}`,
        "Content-Type": "application/json",
      },
      body: JSON.stringify({ publicId: draftPublicId, campaignId }),
    }
  );
  if (!response.ok) {
    const text = await response.text().catch(() => response.statusText);
    throw new Error(
      `PUT /drafts/${draftPublicId}/campaign failed (${response.status}): ${text}`
    );
  }
}

/**
 * Calls PUT /drafts/{publicId}/tv-series-restriction. Pass both arguments as
 * null to clear an existing restriction. The backend independently rejects
 * this once the draft's status isn't Created (DraftErrors.
 * CannotChangeTvSeriesRestrictionAfterStart) — this function doesn't
 * pre-check that itself, callers (create-draft-form.tsx, edit-draft-form.tsx)
 * already gate the UI on anyPartStarted before calling it.
 */
export async function setDraftTvSeriesRestriction(
  accessToken: string,
  draftPublicId: string,
  tvSeriesTmdbId: number | null,
  tvSeriesTitle: string | null
): Promise<void> {
  const res = await fetch(
    `${apiBase}/drafts/${encodeURIComponent(draftPublicId)}/tv-series-restriction`,
    {
      method: "PUT",
      headers: { Authorization: `Bearer ${accessToken}`, "Content-Type": "application/json" },
      body: JSON.stringify({ tvSeriesTmdbId, tvSeriesTitle }),
    }
  );
  if (!res.ok) {
    const text = await res.text().catch(() => res.statusText);
    throw new Error(
      `PUT /drafts/${draftPublicId}/tv-series-restriction failed (${res.status}): ${text}`
    );
  }
}

export async function updateDraft(
  accessToken: string,
  draftPublicId: string,
  body: {
    title?: string;
    description?: string;
    seriesPublicId?: string;
    campaignPublicId?: string;
    publicCategoryIds?: string[];
    draftTypeValue: number;
    fungibleTokenName?: string;
    isHostless?: boolean;
  }
): Promise<void> {
  const response = await fetch(
    `${apiBase}/drafts/${encodeURIComponent(draftPublicId)}`,
    {
      method: "PUT",
      headers: {
        Authorization: `Bearer ${accessToken}`,
        "Content-Type": "application/json",
      },
      body: JSON.stringify(body),
    }
  );
  if (!response.ok) {
    const text = await response.text().catch(() => response.statusText);
    throw new Error(`PUT /drafts/${draftPublicId} failed (${response.status}): ${text}`);
  }
}

export async function removeHostFromDraftPart(
  accessToken: string,
  draftPartId: string,
  hostPublicId: string
): Promise<void> {
  const response = await fetch(
    `${apiBase}/draft-parts/${encodeURIComponent(draftPartId)}/hosts/${encodeURIComponent(hostPublicId)}`,
    {
      method: "DELETE",
      headers: { Authorization: `Bearer ${accessToken}` },
    }
  );
  if (!response.ok) {
    const text = await response.text().catch(() => response.statusText);
    throw new Error(
      `DELETE /draft-parts/${draftPartId}/hosts/${hostPublicId} failed (${response.status}): ${text}`
    );
  }
}

export async function removeParticipantFromDraftPart(
  accessToken: string,
  draftPartId: string,
  body: { participantPublicId: string; participantKind: number }
): Promise<void> {
  const response = await fetch(
    `${apiBase}/draft-parts/${encodeURIComponent(draftPartId)}/participants`,
    {
      method: "DELETE",
      headers: {
        Authorization: `Bearer ${accessToken}`,
        "Content-Type": "application/json",
      },
      body: JSON.stringify({ draftPartId, ...body }),
    }
  );
  if (!response.ok) {
    const text = await response.text().catch(() => response.statusText);
    throw new Error(
      `DELETE /draft-parts/${draftPartId}/participants failed (${response.status}): ${text}`
    );
  }
}

export async function setParticipantPhantom(
  accessToken: string,
  draftPartId: string,
  body: { participantPublicId: string; isPhantom: boolean }
): Promise<void> {
  const response = await fetch(
    `${apiBase}/draft-parts/${encodeURIComponent(draftPartId)}/participants/phantom`,
    {
      method: "PUT",
      headers: {
        Authorization: `Bearer ${accessToken}`,
        "Content-Type": "application/json",
      },
      body: JSON.stringify({ draftPartId, ...body }),
    }
  );
  if (!response.ok) {
    const text = await response.text().catch(() => response.statusText);
    throw new Error(
      `PUT /draft-parts/${draftPartId}/participants/phantom failed (${response.status}): ${text}`
    );
  }
}

export async function clearDraftCampaign(
  accessToken: string,
  draftPublicId: string
): Promise<void> {
  const response = await fetch(
    `${apiBase}/drafts/${encodeURIComponent(draftPublicId)}/campaign`,
    {
      method: "DELETE",
      headers: { Authorization: `Bearer ${accessToken}` },
    }
  );
  if (!response.ok) {
    const text = await response.text().catch(() => response.statusText);
    throw new Error(
      `DELETE /drafts/${draftPublicId}/campaign failed (${response.status}): ${text}`
    );
  }
}

export async function setDraftPartCommunityParticipant(
  accessToken: string,
  draftPartId: string
): Promise<void> {
  const res = await fetch(
    `${apiBase}/draft-parts/${encodeURIComponent(draftPartId)}/participants`,
    {
      method: "POST",
      headers: { Authorization: `Bearer ${accessToken}`, "Content-Type": "application/json" },
      body: JSON.stringify({
        participantPublicId: null,
        participantKind: 2, // Community
      }),
    }
  );
  if (!res.ok) {
    const text = await res.text().catch(() => res.statusText);
    throw new Error(`POST /draft-parts/${draftPartId}/participants (community) failed (${res.status}): ${text}`);
  }
}

export async function removeDraftPartCommunityParticipant(
  accessToken: string,
  draftPartId: string
): Promise<void> {
  const res = await fetch(
    `${apiBase}/draft-parts/${encodeURIComponent(draftPartId)}/participants/community/aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee`,
    {
      method: "DELETE",
      headers: { Authorization: `Bearer ${accessToken}` },
    }
  );
  if (!res.ok) {
    const text = await res.text().catch(() => res.statusText);
    throw new Error(`DELETE /draft-parts/${draftPartId}/participants/community failed (${res.status}): ${text}`);
  }
}

export async function setDraftPartCommunityLimits(
  accessToken: string,
  draftPartId: string,
  body: { maxCommunityPicks: number; maxCommunityVetoes: number }
): Promise<void> {
  const res = await fetch(
    `${apiBase}/draft-parts/${encodeURIComponent(draftPartId)}/community-limits`,
    {
      method: "PUT",
      headers: { Authorization: `Bearer ${accessToken}`, "Content-Type": "application/json" },
      body: JSON.stringify(body),
    }
  );
  if (!res.ok) {
    const text = await res.text().catch(() => res.statusText);
    throw new Error(`PUT /draft-parts/${draftPartId}/community-limits failed (${res.status}): ${text}`);
  }
}

export async function addCommunityFilmRule(
  accessToken: string,
  draftPartId: string,
  body: { ruleKind: number; targetSlot: number | null }
): Promise<string> {
  const res = await fetch(
    `${apiBase}/draft-parts/${encodeURIComponent(draftPartId)}/community-film-rules`,
    {
      method: "POST",
      headers: { Authorization: `Bearer ${accessToken}`, "Content-Type": "application/json" },
      body: JSON.stringify(body),
    }
  );
  if (!res.ok) {
    const text = await res.text().catch(() => res.statusText);
    throw new Error(`POST /draft-parts/${draftPartId}/community-film-rules failed (${res.status}): ${text}`);
  }
  const data = (await res.json()) as { publicId: string };
  return data.publicId;
}

export async function updateCommunityFilmRule(
  accessToken: string,
  draftPartId: string,
  ruleId: string,
  body: { ruleKind: number; targetSlot: number | null }
): Promise<void> {
  const res = await fetch(
    `${apiBase}/draft-parts/${encodeURIComponent(draftPartId)}/community-film-rules/${encodeURIComponent(ruleId)}`,
    {
      method: "PUT",
      headers: { Authorization: `Bearer ${accessToken}`, "Content-Type": "application/json" },
      body: JSON.stringify(body),
    }
  );
  if (!res.ok) {
    const text = await res.text().catch(() => res.statusText);
    throw new Error(`PUT /draft-parts/${draftPartId}/community-film-rules/${ruleId} failed (${res.status}): ${text}`);
  }
}

export async function assignFilmToCommunityFilmRule(
  accessToken: string,
  draftPartId: string,
  ruleId: string,
  tmdbId: number
): Promise<void> {
  const res = await fetch(
    `${apiBase}/draft-parts/${encodeURIComponent(draftPartId)}/community-film-rules/${encodeURIComponent(ruleId)}/film`,
    {
      method: "PUT",
      headers: { Authorization: `Bearer ${accessToken}`, "Content-Type": "application/json" },
      body: JSON.stringify({ tmdbId }),
    }
  );
  if (!res.ok) {
    const text = await res.text().catch(() => res.statusText);
    throw new Error(`PUT /draft-parts/${draftPartId}/community-film-rules/${ruleId}/film failed (${res.status}): ${text}`);
  }
}

export async function removeCommunityFilmRule(
  accessToken: string,
  draftPartId: string,
  ruleId: string
): Promise<void> {
  const res = await fetch(
    `${apiBase}/draft-parts/${encodeURIComponent(draftPartId)}/community-film-rules/${encodeURIComponent(ruleId)}`,
    {
      method: "DELETE",
      headers: { Authorization: `Bearer ${accessToken}` },
    }
  );
  if (!res.ok) {
    const text = await res.text().catch(() => res.statusText);
    throw new Error(`DELETE /draft-parts/${draftPartId}/community-film-rules/${ruleId} failed (${res.status}): ${text}`);
  }
}

export async function setDraftPositions(
  accessToken: string | undefined,
  draftPartId: string,
  positions: PositionConfig[]
): Promise<void> {
  const res = await fetch(`${apiBase}/draft-parts/${draftPartId}/positions`, {
    method: "PUT",
    headers: { "Content-Type": "application/json", ...authHeaders(accessToken) },
    body: JSON.stringify({
      draftPartId,
      positions: positions.map((p) => ({
        name: p.name,
        picks: p.picks,
        hasBonusVeto: p.hasBonusVeto,
        hasBonusVetoOverride: p.hasBonusVetoOverride,
        hasBonusFungibleToken: p.hasBonusFungibleToken,
      })),
    }),
  });
  if (!res.ok) throw await res.json().catch(() => new Error("Failed to set positions"));
}

export async function startDraftPart(
  accessToken: string,
  draftId: string,
  partIndex: number
): Promise<void> {
  const res = await fetch(
    `${apiBase}/drafts/${encodeURIComponent(draftId)}/parts/${partIndex}/status`,
    {
      method: "PUT",
      headers: { Authorization: `Bearer ${accessToken}`, "Content-Type": "application/json" },
      body: JSON.stringify({ action: 1 }),
    }
  );
  if (!res.ok) {
    const text = await res.text().catch(() => res.statusText);
    throw new Error(`PUT /drafts/${draftId}/parts/${partIndex}/status failed (${res.status}): ${text}`);
  }
}

export async function completeDraftPart(
  accessToken: string,
  draftId: string,
  partIndex: number
): Promise<void> {
  const res = await fetch(
    `${apiBase}/drafts/${encodeURIComponent(draftId)}/parts/${partIndex}/status`,
    {
      method: "PUT",
      headers: { Authorization: `Bearer ${accessToken}`, "Content-Type": "application/json" },
      // action: 2 assumed for Complete — Start is confirmed as 1 via
      // startDraftPart above; Complete's value wasn't independently
      // verified against DraftPartStatusAction.cs.
      body: JSON.stringify({ action: 2 }),
    }
  );
  if (!res.ok) {
    const text = await res.text().catch(() => res.statusText);
    throw new Error(`PUT /drafts/${draftId}/parts/${partIndex}/status failed (${res.status}): ${text}`);
  }
}

// Retries a transient "movie not found" — same gap as playSubDraftPick:
// importAndResolve's poll (in movie-resolve.ts) only confirms the title
// landed in the Movies module's own table; a second, separate outbox hop
// syncs it into the Drafts module's own denormalized copy, which is what
// this endpoint actually reads from. That hop can still be in flight even
// after resolve succeeds. Not independently reported broken here yet, but
// it's the identical resolve-then-POST shape that caused it for sub-draft
// picks, so applying the same fix rather than waiting to hit it live.
export async function playPick(
  accessToken: string,
  body: {
    draftPartId: string;
    position: number;
    playOrder: number;
    participantPublicId: string | null;
    participantKind: number;
    moviePublicId: string;
    movieVersionName?: string | null;
  }
): Promise<void> {
  const url = `${apiBase}/draft-parts/${body.draftPartId}/picks`;
  const payload = JSON.stringify(body);

  const maxAttempts = 5;

  for (let attempt = 1; attempt <= maxAttempts; attempt++) {
    const res = await fetch(url, {
      method: "POST",
      headers: { Authorization: `Bearer ${accessToken}`, "Content-Type": "application/json" },
      body: payload,
    });

    if (res.ok) return;

    const problem = await res.json().catch(() => null);
    const detail: string = problem?.detail ?? "";

    const isTransientNotFound =
      (res.status === 404 || res.status === 500) && detail.toLowerCase().includes("not found");

    if (!isTransientNotFound || attempt === maxAttempts) {
      throw new Error(detail || `Failed to record pick: ${res.status}`);
    }

    await new Promise((r) => setTimeout(r, 1000));
  }
}

// Seed-only reveal — hits the new /seed/picks/{playOrder}/reveal route added
// alongside SeedRevealPickCommand, not the live /picks/{playOrder}/reveal
// route (which requires the caller to resolve as the draft part's primary
// host — wrong check for a backfilling admin).
export async function seedRevealPick(
  accessToken: string,
  params: { draftPartId: string; playOrder: number; actedByPublicId: string }
): Promise<void> {
  const res = await fetch(
    `${apiBase}/draft-parts/${params.draftPartId}/seed/picks/${params.playOrder}/reveal`,
    {
      method: "POST",
      headers: { Authorization: `Bearer ${accessToken}`, "Content-Type": "application/json" },
      body: JSON.stringify({ actedByPublicId: params.actedByPublicId }),
    }
  );
  if (!res.ok) {
    const problem = await res.json().catch(() => null);
    throw new Error(problem?.detail ?? `Failed to reveal pick: ${res.status}`);
  }
}

// No seed variant needed — ApplyVeto resolves the caller's own identity as
// the audit-trail actor server-side with no authorization check attached to
// it, so calling this as the seeding admin is harmless.
export async function applyVeto(
  accessToken: string,
  params: {
    draftPartId: string;
    playOrder: number;
    participantPublicId: string | null;
    participantKind: number;
  }
): Promise<void> {
  const res = await fetch(
    `${apiBase}/draft-parts/${params.draftPartId}/picks/${params.playOrder}/veto`,
    {
      method: "POST",
      headers: { Authorization: `Bearer ${accessToken}`, "Content-Type": "application/json" },
      body: JSON.stringify({
        participantPublicId: params.participantPublicId,
        participantKind: params.participantKind,
      }),
    }
  );
  if (!res.ok) {
    const problem = await res.json().catch(() => null);
    throw new Error(problem?.detail ?? `Failed to apply veto: ${res.status}`);
  }
}

// Note the field name is participantIdValue here, not participantPublicId —
// matches ApplyVetoOverrideRequest in dto.ts exactly; the two request types
// are inconsistent with each other, not a typo on this end.
export async function applyVetoOverride(
  accessToken: string,
  params: {
    draftPartId: string;
    playOrder: number;
    participantIdValue: string | null;
    participantKind: number;
  }
): Promise<void> {
  const res = await fetch(
    `${apiBase}/draft-parts/${params.draftPartId}/veto-override/${params.playOrder}`,
    {
      method: "POST",
      headers: { Authorization: `Bearer ${accessToken}`, "Content-Type": "application/json" },
      body: JSON.stringify({
        participantIdValue: params.participantIdValue,
        participantKind: params.participantKind,
      }),
    }
  );
  if (!res.ok) {
    const problem = await res.json().catch(() => null);
    throw new Error(problem?.detail ?? `Failed to apply veto override: ${res.status}`);
  }
}

export async function applyCommissionerOverride(
  accessToken: string,
  params: { draftPartId: string; playOrder: number }
): Promise<void> {
  const res = await fetch(
    `${apiBase}/draft-parts/${params.draftPartId}/commissioner-override/${params.playOrder}`,
    {
      method: "POST",
      headers: { Authorization: `Bearer ${accessToken}` },
    }
  );
  if (!res.ok) {
    const problem = await res.json().catch(() => null);
    throw new Error(problem?.detail ?? `Failed to apply commissioner override: ${res.status}`);
  }
}

// Removes a pick entirely so it can be re-entered. Backend refuses a vetoed or
// commissioner-overridden pick (409); needs the picks:undo permission, which
// Administrator and SuperAdministrator have. Regular drafts only — the
// subDraftPublicId body field is for speed drafts and is deliberately omitted.
export async function undoPick(
  accessToken: string,
  params: { draftPartId: string; playOrder: number }
): Promise<void> {
  const res = await fetch(
    `${apiBase}/draft-parts/${encodeURIComponent(params.draftPartId)}/picks/${params.playOrder}`,
    {
      method: "DELETE",
      headers: { Authorization: `Bearer ${accessToken}` },
    }
  );
  if (!res.ok) {
    const problem = await res.json().catch(() => null);
    throw new Error(problem?.detail ?? `Failed to undo pick: ${res.status}`);
  }
}

// Reverses the pick's current veto and refunds the token to whoever issued it.
// Backend requires the draft part to be InProgress and refuses once the veto has
// been overridden. Needs picks:veto-undo — see the permission note in the reply.
export async function undoVeto(
  accessToken: string,
  params: { draftPartId: string; playOrder: number }
): Promise<void> {
  const res = await fetch(
    `${apiBase}/draft-parts/${encodeURIComponent(params.draftPartId)}/picks/${params.playOrder}/undo-veto`,
    {
      method: "POST",
      headers: { Authorization: `Bearer ${accessToken}` },
    }
  );
  if (!res.ok) {
    const problem = await res.json().catch(() => null);
    throw new Error(problem?.detail ?? `Failed to undo veto: ${res.status}`);
  }
}

export async function deleteDraft(
  accessToken: string,
  draftId: string
): Promise<void> {
  const res = await fetch(`${apiBase}/drafts/${encodeURIComponent(draftId)}`, {
    method: "DELETE",
    headers: { Authorization: `Bearer ${accessToken}` },
  });
  if (!res.ok) {
    const text = await res.text().catch(() => res.statusText);
    throw new Error(`DELETE /drafts/${draftId} failed (${res.status}): ${text}`);
  }
}

export async function restoreDraft(
  accessToken: string,
  draftId: string
): Promise<void> {
  const res = await fetch(`${apiBase}/drafts/${encodeURIComponent(draftId)}/restore`, {
    method: "POST",
    headers: { Authorization: `Bearer ${accessToken}`, "Content-Type": "application/json" },
  });
  if (!res.ok) {
    const text = await res.text().catch(() => res.statusText);
    throw new Error(`POST /drafts/${draftId}/restore failed (${res.status}): ${text}`);
  }
}

export async function setDraftPartRelease(
  accessToken: string,
  draftPartId: string,
  releaseDate: string, // "YYYY-MM-DD" — matches DateOnly / <input type="date">
  releaseChannel: number
): Promise<void> {
  const res = await fetch(
    `${apiBase}/draft-parts/${encodeURIComponent(draftPartId)}/releases`,
    {
      method: "POST",
      headers: { Authorization: `Bearer ${accessToken}`, "Content-Type": "application/json" },
      body: JSON.stringify({ draftPartId, releaseDate, releaseChannel }),
    }
  );
  if (!res.ok) {
    const text = await res.text().catch(() => res.statusText);
    throw new Error(`POST /draft-parts/${draftPartId}/releases failed (${res.status}): ${text}`);
  }
}

export async function setDraftEpisodeNumber(
  accessToken: string,
  draftPublicId: string,
  episodeNumber: number | null,
  releaseChannel = 0
): Promise<void> {
  const res = await fetch(
    `${apiBase}/drafts/${encodeURIComponent(draftPublicId)}/episode`,
    {
      method: "PUT",
      headers: { Authorization: `Bearer ${accessToken}`, "Content-Type": "application/json" },
      body: JSON.stringify({ draftId: draftPublicId, releaseChannel, episodeNumber }),
    }
  );
  if (!res.ok) {
    const text = await res.text().catch(() => res.statusText);
    throw new Error(`PUT /drafts/${draftPublicId}/episode failed (${res.status}): ${text}`);
  }
}

export interface DraftPoolData {
  publicId: string;
  draftId: string;
  isLocked: boolean;
  tmdbIds: number[];
}

export async function getDraftPool(
  accessToken: string | undefined,
  draftId: string
): Promise<DraftPoolData | null> {
  try {
    const res = await fetch(`${apiBase}/drafts/${encodeURIComponent(draftId)}/pool`, {
      headers: authHeaders(accessToken),
      cache: "no-store",
    });
    if (res.status === 404) return null;
    if (!res.ok) return null;
    return (await res.json()) as DraftPoolData;
  } catch (err) {
    console.error("[getDraftPool]", err);
    return null;
  }
}

export async function createDraftPool(
  accessToken: string,
  draftId: string
): Promise<void> {
  const res = await fetch(`${apiBase}/drafts/${encodeURIComponent(draftId)}/pool`, {
    method: "POST",
    headers: { Authorization: `Bearer ${accessToken}`, "Content-Type": "application/json" },
    body: JSON.stringify({}),
  });
  if (!res.ok) {
    const text = await res.text().catch(() => res.statusText);
    throw new Error(`POST /drafts/${draftId}/pool failed (${res.status}): ${text}`);
  }
}

/**
 * mediaType is required (no default) — matches the backend, which now
 * rejects a missing MediaType outright rather than silently guessing Movie.
 * Same note as addCandidateListEntry / addMovieToDraftBoard.
 */
export async function addMovieToDraftPool(
  accessToken: string,
  draftId: string,
  tmdbId: number,
  mediaType: number,
  tvSeriesTmdbId?: number,
  seasonNumber?: number,
  episodeNumber?: number
): Promise<void> {
  const res = await fetch(`${apiBase}/drafts/${encodeURIComponent(draftId)}/pool/items`, {
    method: "POST",
    headers: { Authorization: `Bearer ${accessToken}`, "Content-Type": "application/json" },
    body: JSON.stringify({ tmdbId, mediaType, tvSeriesTmdbId, seasonNumber, episodeNumber }),
  });
  if (!res.ok) {
    const text = await res.text().catch(() => res.statusText);
    throw new Error(`POST /drafts/${draftId}/pool/items failed (${res.status}): ${text}`);
  }
}

export async function removeMovieFromDraftPool(
  accessToken: string,
  draftId: string,
  tmdbId: number
): Promise<void> {
  // TODO: confirm DELETE /drafts/{draftId}/pool/items/{tmdbId} endpoint
  const res = await fetch(
    `${apiBase}/drafts/${encodeURIComponent(draftId)}/pool/items/${tmdbId}`,
    {
      method: "DELETE",
      headers: { Authorization: `Bearer ${accessToken}` },
    }
  );
  if (!res.ok) {
    const text = await res.text().catch(() => res.statusText);
    throw new Error(`DELETE /drafts/${draftId}/pool/items/${tmdbId} failed (${res.status}): ${text}`);
  }
}

export async function bulkAddMoviesToDraftPool(
  accessToken: string,
  draftId: string,
  file: File
): Promise<void> {
  const form = new FormData();
  form.append("file", file);
  const res = await fetch(`${apiBase}/drafts/${encodeURIComponent(draftId)}/pool/bulk`, {
    method: "POST",
    headers: { Authorization: `Bearer ${accessToken}` },
    body: form,
  });
  if (!res.ok) {
    const text = await res.text().catch(() => res.statusText);
    throw new Error(`POST /drafts/${draftId}/pool/bulk failed (${res.status}): ${text}`);
  }
}

export async function listDraftPositions(
  accessToken: string | undefined,
  draftPartId: string
): Promise<PositionConfig[]> {
  const res = await fetch(`${apiBase}/draft-parts/${draftPartId}/positions`, {
    method: "GET",
    headers: { ...authHeaders(accessToken) },
  });
  if (!res.ok) return [];
  const data = await res.json();
  return (data.positions ?? []).map(
    (p: {
      name?: string;
      picks?: number[];
      hasBonusVeto?: boolean;
      hasBonusVetoOverride?: boolean;
      hasBonusFungibleToken?: boolean;
    }) => ({
      name: p.name ?? "",
      picks: p.picks ?? [],
      hasBonusVeto: p.hasBonusVeto ?? false,
      hasBonusVetoOverride: p.hasBonusVetoOverride ?? false,
      hasBonusFungibleToken: p.hasBonusFungibleToken ?? false,
    })
  );
}

export interface GameplayPick {
  playOrder: number;
  boardPosition: number;
  movieTitle: string;
  tmdbId: number | null;
  playedById: string;
  playedByKind: number;
  playedByName: string;
  wasVetoed: boolean;
  wasVetoOverridden: boolean;
  wasCommissionerOverride: boolean;
  isPhantomPick?: boolean | null;
  vetoedByName: string | null;
  savedByName: string | null;
  // True when the pick's current veto/override was paid for by a fungible token
  // (BUV, Rabbit's Foot, etc.) rather than a normal veto/override. Meaningless
  // when wasVetoed/wasVetoOverridden is false respectively.
  wasVetoFungible: boolean;
  wasVetoOverrideFungible: boolean;
  // 1-based position of the current veto in the pick's full veto history.
  // Normally 1; a value of 2 means this pick was vetoed, overridden, and then
  // re-vetoed. 0 when the pick has never been vetoed.
  vetoSequence: number;
  // Only set on a hostless draft (DraftPartGameplay.isHostless) — the participant this
  // pick was "sent to," authorized to reveal it. Null on every hosted-draft pick.
  revealAuthorizedParticipantId: string | null;
  revealAuthorizedByName: string | null;
  // Full veto history for this pick, in order — every veto ever issued against it, not
  // just the current one (wasVetoed/wasVetoOverridden above still reflect only the
  // current one, unchanged). Normally holds at most one entry; a second entry only
  // occurs when the first veto was overridden and the resulting override was itself
  // overridden (re-vetoing the pick).
  vetoHistory: GameplayVetoHistoryEntry[];
}

export interface GameplayVetoHistoryEntry {
  sequence: number;
  vetoedByName: string;
  wasVetoFungible: boolean;
  isOverridden: boolean;
  overriddenByName: string | null;
  wasOverrideFungible: boolean;
}

export interface GameplayParticipant {
  participantId: string;
  participantPublicId: string | null;
  participantKind: number;
  participantName: string;
  vetoTokensRemaining: number;
  overrideTokensRemaining: number;
  vetoesRollingIn: number;
  vetoOverridesRollingIn: number;
  // Remaining balance of this participant's fungible token, spendable as
  // either a veto or an override. 0 for participants not on a fungible-token
  // draft — see DraftPartGameplay.fungibleTokenName for whether one applies.
  fungibleTokensRemaining: number;
  fungibleTokensRollingIn: number;
  isPhantom?: boolean | null;
}

export interface GameplayTriviaResult {
  participantId: string;
  participantKind: number;
  participantName: string;
  questionsWon: number;
  position: number;
}

// Matches GameplaySubDraftSummaryResponse. subjectKind/subjectName/subjectImdbId
// come back null for a pending subject the caller isn't allowed to see yet
// (canSeePendingSubjects in the handler) — not relevant to seeding, which
// runs after the draft's already fully set up, but nullable here regardless.
export interface GameplaySubDraftSummary {
  publicId: string;
  index: number;
  status: number; // SubDraftStatus: Pending=0, Active=1, Completed=2
  subjectKind: number | null;
  subjectName: string | null;
  subjectImdbId: string | null;
  drafterIds: string[]; // Empty: every participant in the draft part.
}

export interface GameplayBoostersChampionAssignment {
  publicId: string;
  assignedDrafterPublicId: string;
  assignedDrafterDisplayName: string;
  tmdbId: number | null;
  title: string | null;
}

// Matches GameplayDraftPositionResponse. Previously not parsed at all here —
// getDraftPartGameplay silently dropped it the same way it was dropping
// subDrafts before that fix. Needed so the seed wizard's position-assignment
// step (and anything else admin-side) can see current assignment state.
export interface GameplayDraftPosition {
  positionPublicId: string;
  positionName: string;
  ownedBoardSlots: number[];
  hasBonusVeto: boolean;
  hasBonusVetoOverride: boolean;
  hasBonusFungibleToken: boolean;
  assignedParticipantId: string | null;
  assignedParticipantKind: number | null;
  assignedParticipantName: string | null;
  isCommunityPosition: boolean;
}

export interface DraftPartGameplay {
  picks: GameplayPick[];
  triviaResults: GameplayTriviaResult[];
  subDrafts: GameplaySubDraftSummary[];
  participants: GameplayParticipant[];
  // Flavor name for this draft's fungible veto/override token (e.g. "Blessing
  // of Unusual Versatility"). Null for the overwhelming majority of drafts.
  fungibleTokenName: string | null;
  // True when this draft has no dedicated host — reveal authority for a pick then
  // belongs to whichever participant it's sent to (see GameplayPick.revealAuthorizedParticipantId)
  // rather than the primary host.
  isHostless: boolean;
  // Legends Mega only — see GameplayBoostersChampionAssignment.
  boostersChampionAssignments: GameplayBoostersChampionAssignment[];
  // Was silently dropped before — see GameplayDraftPosition's comment.
  draftPositions: GameplayDraftPosition[];
}

export async function getDraftPartGameplay(
  accessToken: string | undefined,
  draftPartId: string
): Promise<DraftPartGameplay | null> {
  try {
    const res = await fetch(
      `${apiBase}/draft-parts/${encodeURIComponent(draftPartId)}/gameplay`,
      { headers: authHeaders(accessToken), cache: "no-store" }
    );
    if (!res.ok) return null;
    const text = await res.text();
    if (!text) return null;
    const data = JSON.parse(text) as {
      picks?: GameplayPick[];
      triviaResults?: GameplayTriviaResult[];
      subDrafts?: GameplaySubDraftSummary[];
      participants?: GameplayParticipant[];
      fungibleTokenName?: string;
      isHostless?: boolean;
      boostersChampionAssignments?: GameplayBoostersChampionAssignment[];
      draftPositions?: GameplayDraftPosition[];
    };
    return {
      picks: data.picks ?? [],
      triviaResults: data.triviaResults ?? [],
      subDrafts: data.subDrafts ?? [],
      participants: data.participants ?? [],
      fungibleTokenName: data.fungibleTokenName ?? null,
      isHostless: data.isHostless ?? false,
      boostersChampionAssignments: data.boostersChampionAssignments ?? [],
      draftPositions: data.draftPositions ?? [],
    };
  } catch (err) {
    console.error("[getDraftPartGameplay]", err);
    return null;
  }
}

export interface TriviaResultEntryBody {
  participantPublicId: string;
  kind: number;
  position: number;
  questionsWon: number;
}

export async function assignTriviaResults(
  accessToken: string,
  params: { draftPartId: string; results: TriviaResultEntryBody[] }
): Promise<void> {
  const res = await fetch(`${apiBase}/draft-parts/${params.draftPartId}/trivia-results`, {
    method: "PUT",
    headers: { Authorization: `Bearer ${accessToken}`, "Content-Type": "application/json" },
    body: JSON.stringify({ results: params.results }),
  });
  if (!res.ok) {
    const problem = await res.json().catch(() => null);
    throw new Error(problem?.detail ?? `Failed to assign trivia results: ${res.status}`);
  }
}

// The real live-gameplay position-assignment command — same endpoint
// primary-host-tab.tsx's DraftPositionsForm calls during an actual draft
// (PUT/DELETE .../positions/{positionPublicId}/participant). This is what
// grants the bonus veto/override/fungible token on assignment
// (DraftPart.AssignParticipantToPositionAsync on the backend) — nothing
// seed-specific here, per the "only SeedRevealPick and
// SeedSubmitPredictionSet are seed-only" constraint.
export async function assignParticipantToDraftPosition(
  accessToken: string,
  draftPartId: string,
  positionPublicId: string,
  participantPublicId: string,
  participantKind: number
): Promise<void> {
  const res = await fetch(
    `${apiBase}/draft-parts/${encodeURIComponent(draftPartId)}/positions/${encodeURIComponent(positionPublicId)}/participant`,
    {
      method: "PUT",
      headers: { Authorization: `Bearer ${accessToken}`, "Content-Type": "application/json" },
      body: JSON.stringify({ participantPublicId, participantKind }),
    }
  );
  if (!res.ok) {
    const problem = await res.json().catch(() => null);
    throw new Error(problem?.detail ?? `Failed to assign position: ${res.status}`);
  }
}

export async function clearDraftPositionAssignment(
  accessToken: string,
  draftPartId: string,
  positionPublicId: string
): Promise<void> {
  const res = await fetch(
    `${apiBase}/draft-parts/${encodeURIComponent(draftPartId)}/positions/${encodeURIComponent(positionPublicId)}/participant`,
    {
      method: "DELETE",
      headers: { Authorization: `Bearer ${accessToken}` },
    }
  );
  if (!res.ok) {
    const problem = await res.json().catch(() => null);
    throw new Error(problem?.detail ?? `Failed to clear position: ${res.status}`);
  }
}

// Updates an existing DraftPart's min/max position range — distinct from
// setDraftPositions (the individual position ROWS). Needed whenever a
// part's actual board range doesn't start at 1 (e.g. Part 2 of a two-part
// countdown draft covering slots 17-30) — Pick.Create validates every
// played position against these bounds inclusively, so they have to match
// the real range or PickPositionIsOutOfRange fires on perfectly valid
// picks. No path existed to set this after creation before now.
export async function setDraftPartPositionRange(
  accessToken: string,
  draftPartId: string,
  minimumPosition: number,
  maximumPosition: number
): Promise<void> {
  const res = await fetch(
    `${apiBase}/draft-parts/${encodeURIComponent(draftPartId)}/position-range`,
    {
      method: "PUT",
      headers: { Authorization: `Bearer ${accessToken}`, "Content-Type": "application/json" },
      body: JSON.stringify({ minimumPosition, maximumPosition }),
    }
  );
  if (!res.ok) {
    const problem = await res.json().catch(() => null);
    throw new Error(problem?.detail ?? `Failed to update position range: ${res.status}`);
  }
}

export async function setDraftPartSchedule(
  accessToken: string,
  draftPartId: string,
  scheduledForUtc: string | null
): Promise<void> {
  const res = await fetch(
    `${apiBase}/draft-parts/${encodeURIComponent(draftPartId)}/schedule`,
    {
      method: "PUT",
      headers: { Authorization: `Bearer ${accessToken}`, "Content-Type": "application/json" },
      body: JSON.stringify({ scheduledForUtc: toUtcIso(scheduledForUtc) }),
    }
  );
  if (!res.ok) {
    const problem = await res.json().catch(() => null);
    throw new Error(problem?.detail ?? `Failed to update schedule: ${res.status}`);
  }
}

export async function getMediaByTmdbIds(
  accessToken: string,
  tmdbIds: number[]
): Promise<GetMediaByTmdbIdsResponse> {
  const url = new URL(`${apiBase}/media/by-tmdb-ids`);
  tmdbIds.forEach((id) => url.searchParams.append("tmdbIds", String(id)));
  const res = await fetch(url.toString(), {
    headers: { Authorization: `Bearer ${accessToken}` },
    cache: "no-store",
  });
  if (!res.ok) return { items: [] };
  return res.json() as Promise<GetMediaByTmdbIdsResponse>;
}

export async function getDraftPartPredictionRules(
  accessToken: string | undefined,
  draftPartId: string
): Promise<DraftPartPredictionRulesDto | null> {
  try {
    const res = await fetch(
      `${apiBase}/draft-parts/${encodeURIComponent(draftPartId)}/prediction-rules`,
      { headers: authHeaders(accessToken), cache: "no-store" }
    );
    if (!res.ok || res.status === 204) return null;
    const text = await res.text();
    if (!text) return null;
    return JSON.parse(text) as DraftPartPredictionRulesDto;
  } catch (err) {
    console.error("[getDraftPartPredictionRules]", err);
    return null;
  }
}

export async function getDraftPartPredictors(
  accessToken: string | undefined,
  draftPartId: string
): Promise<DraftPartPredictorDto[]> {
  try {
    const res = await fetch(
      `${apiBase}/draft-parts/${encodeURIComponent(draftPartId)}/predictors`,
      { headers: authHeaders(accessToken), cache: "no-store" }
    );
    if (!res.ok) return [];
    const data = (await res.json()) as { predictors?: DraftPartPredictorDto[] };
    return data.predictors ?? [];
  } catch (err) {
    console.error("[getDraftPartPredictors]", err);
    return [];
  }
}

export async function setDraftPartPredictionRules(
  accessToken: string,
  draftPartId: string,
  body: { predictionMode: number; requiredCount: number; topN: number | null; deadlineUtc: string | null }
): Promise<void> {
  const res = await fetch(
    `${apiBase}/draft-parts/${encodeURIComponent(draftPartId)}/prediction-rules`,
    {
      method: "PUT",
      headers: { Authorization: `Bearer ${accessToken}`, "Content-Type": "application/json" },
      body: JSON.stringify({ draftPartId, ...body }),
    }
  );
  if (!res.ok) {
    const text = await res.text().catch(() => res.statusText);
    throw new Error(
      `PUT /draft-parts/${draftPartId}/prediction-rules failed (${res.status}): ${text}`
    );
  }
}

export async function setDraftPartPredictors(
  accessToken: string,
  draftPartId: string,
  predictors: Array<{ contestantPublicId: string; allowedSubmitterPersonPublicId: string | null }>
): Promise<void> {
  const res = await fetch(
    `${apiBase}/draft-parts/${encodeURIComponent(draftPartId)}/predictors`,
    {
      method: "PUT",
      headers: { Authorization: `Bearer ${accessToken}`, "Content-Type": "application/json" },
      body: JSON.stringify({ draftPartId, predictors }),
    }
  );
  if (!res.ok) {
    const text = await res.text().catch(() => res.statusText);
    throw new Error(
      `PUT /draft-parts/${draftPartId}/predictors failed (${res.status}): ${text}`
    );
  }
}

export async function syncPredictionConfig(
  accessToken: string,
  draftPartId: string,
  config: PredictionConfig
): Promise<void> {
  if (!config.enabled) return;

  await setDraftPartPredictionRules(accessToken, draftPartId, {
    predictionMode: PREDICTION_MODE_VALUES[config.mode],
    requiredCount: config.requiredCount,
    topN: config.topN,
    deadlineUtc: toUtcIso(config.deadlineUtc),
  });

  await setDraftPartPredictors(
    accessToken,
    draftPartId,
    config.predictors.map((p) => ({
      contestantPublicId: p.contestantPublicId,
      allowedSubmitterPersonPublicId: p.allowedSubmitterPersonPublicId,
    }))
  );
}

export async function listSeasons(
  accessToken: string | undefined
): Promise<ListPredictionSeasonsResponse[]> {
  try {
    const res = await fetch(`${apiBase}/prediction-seasons`, {
      headers: authHeaders(accessToken),
      cache: "no-store",
    });
    if (!res.ok) return [];
    const data = (await res.json()) as ListPredictionSeasonsResponse;
    return data.seasons ?? [];
  } catch (err) {
    console.error("[listSeasons]", err);
    return [];
  }
}

export interface SeedPredictionEntryBody {
  tmdbId: number;
  mediaTitle: string;
  orderIndex?: number | null;
  notes?: string | null;
  mediaPublicId?: string | null;
}

// Hits the new /seed/predictions route added alongside
// SeedSubmitPredictionSetCommand — not /predictions (SubmitSet), which
// requires the caller to resolve as the contestant or their designated
// submitter. sourceKind is unconfirmed against the real PredictionSourceKind
// enum — defaulting to 0, verify before relying on this.
export async function seedSubmitPredictionSet(
  accessToken: string,
  params: {
    draftPartId: string;
    seasonPublicId: string;
    contestantPublicId: string;
    submittedByPersonPublicId?: string | null;
    sourceKind?: number;
    entries: SeedPredictionEntryBody[];
  }
): Promise<void> {
  const res = await fetch(`${apiBase}/draft-parts/${params.draftPartId}/predictions/seed`, {
    method: "POST",
    headers: { Authorization: `Bearer ${accessToken}`, "Content-Type": "application/json" },
    body: JSON.stringify({
      seasonPublicId: params.seasonPublicId,
      contestantPublicId: params.contestantPublicId,
      submittedByPersonPublicId: params.submittedByPersonPublicId ?? null,
      sourceKind: params.sourceKind ?? 0,
      entries: params.entries,
    }),
  });
  if (!res.ok) {
    const problem = await res.json().catch(() => null);
    throw new Error(problem?.detail ?? `Failed to submit predictions: ${res.status}`);
  }
}

// ── Additions for fetch-admin-drafts.ts ──

export interface PredictionEntrySummary {
  tmdbId: number;
  mediaPublicId: string | null;
  mediaTitle: string;
  orderIndex: number | null;
  isCorrect: boolean | null;
  notes: string | null;
}

export interface PredictionResultSummary {
  correctCount: number;
  shootsTheMoon: boolean;
  pointsAwarded: number;
  scoredAtUtc: string;
}

export interface SurrogateAssignmentSummary {
  surrogateSetPublicId: string;
  surrogateContestantDisplayName: string;
  mergePolicy: string;
}

export interface DraftPartPrediction {
  publicId: string;
  contestantPublicId: string;
  contestantDisplayName: string;
  submittedAtUtc: string;
  sourceKind: string;
  isLocked: boolean;
  lockedAtUtc: string | null;
  entries: PredictionEntrySummary[];
  result: PredictionResultSummary | null;
  surrogates: SurrogateAssignmentSummary[];
}

// GetDraftPartPredictionsQuery returns IReadOnlyList<DraftPartPredictionResponse>
// directly (not wrapped, no PagedResult envelope) — read from the C# query
// signature, not runtime-confirmed against an actual response body yet.
export async function getDraftPartPredictions(
  accessToken: string | undefined,
  draftPartId: string
): Promise<DraftPartPrediction[]> {
  try {
    const res = await fetch(`${apiBase}/draft-parts/${draftPartId}/predictions`, {
      headers: authHeaders(accessToken),
      cache: "no-store",
    });
    if (!res.ok) return [];
    const text = await res.text();
    if (!text) return [];
    return JSON.parse(text) as DraftPartPrediction[];
  } catch (err) {
    console.error("[getDraftPartPredictions]", err);
    return [];
  }
}

export async function assignSurrogate(
  accessToken: string,
  params: {
    draftPartId: string;
    primarySetPublicId: string;
    surrogateSetPublicId: string;
    mergePolicy: number;
  }
): Promise<void> {
  const res = await fetch(
    `${apiBase}/draft-parts/${params.draftPartId}/predictions/${params.primarySetPublicId}/surrogate`,
    {
      method: "POST",
      headers: { Authorization: `Bearer ${accessToken}`, "Content-Type": "application/json" },
      body: JSON.stringify({
        surrogateSetPublicId: params.surrogateSetPublicId,
        mergePolicy: params.mergePolicy,
      }),
    }
  );
  if (!res.ok) {
    const problem = await res.json().catch(() => null);
    throw new Error(problem?.detail ?? `Failed to assign surrogate: ${res.status}`);
  }
}

export async function createPredictionContestant(
  accessToken: string,
  personPublicId: string
): Promise<string> {
  const res = await fetch(`${apiBase}/prediction-contestants`, {
    method: "POST",
    headers: { Authorization: `Bearer ${accessToken}`, "Content-Type": "application/json" },
    body: JSON.stringify({ personPublicId }),
  });
  if (!res.ok) {
    const problem = await res.json().catch(() => null);
    throw new Error(problem?.detail ?? `Failed to create contestant: ${res.status}`);
  }
  const text = await res.text();
  try {
    return JSON.parse(text) as string;
  } catch {
    return text;
  }
}

export async function addSubDraft(
  accessToken: string,
  draftPartPublicId: string,
  index: number,
  drafterPublicIds?: string[]
): Promise<string> {
  const res = await fetch(`${apiBase}/draft-parts/${draftPartPublicId}/sub-drafts`, {
    method: "POST",
    headers: {
      Authorization: `Bearer ${accessToken}`,
      "Content-Type": "application/json",
    },
    body: JSON.stringify({ draftPartPublicId, index, drafterPublicIds }),
  });

  if (!res.ok) {
    const body = await res.json().catch(() => null);
    throw new Error(body?.detail ?? `Failed to add sub-draft ${index}: ${res.status}`);
  }

  const data = await res.json();
  return data.publicId as string;
}

export async function setSubDraftSubject(
  accessToken: string,
  draftPartPublicId: string,
  subDraftPublicId: string,
  subjectKind: number,
  subjectName: string,
  subjectImdbId: string | null
): Promise<void> {
  const res = await fetch(
    `${apiBase}/draft-parts/${draftPartPublicId}/sub-drafts/${subDraftPublicId}/subject`,
    {
      method: "PATCH",
      headers: {
        Authorization: `Bearer ${accessToken}`,
        "Content-Type": "application/json",
      },
      body: JSON.stringify({
        draftPartPublicId,
        subDraftPublicId,
        subjectKind,
        subjectName,
        subjectImdbId: subjectImdbId ?? null,
      }),
    }
  );

  if (!res.ok) {
    const body = await res.json().catch(() => null);
    throw new Error(body?.detail ?? `Failed to set subject for ${subDraftPublicId}: ${res.status}`);
  }
}

export async function setSpeedDraftPositions(
  accessToken: string,
  draftPartId: string
): Promise<void> {
  const res = await fetch(`${apiBase}/draft-parts/${draftPartId}/sub-drafts/positions`, {
    method: "POST",
    headers: {
      Authorization: `Bearer ${accessToken}`,
      "Content-Type": "application/json",
    },
    body: JSON.stringify({
      draftPartId,
      // Fixed Speed Draft layout — same shape positions-editor.tsx already
      // uses for the read-only summary, applied identically to all three
      // sub-draft boards by the handler (see SetSpeedDraftPositions.cs).
      positions: [
        { name: "A", picks: [7, 5, 3, 1] },
        { name: "B", picks: [6, 4, 2] },
      ],
    }),
  });

  if (!res.ok) {
    const body = await res.json().catch(() => null);
    throw new Error(body?.detail ?? `Failed to set Speed Draft positions: ${res.status}`);
  }
}

// ── Speed Draft sub-draft gameplay ──
// Mirrors GetDraftPartGameplayQueryHandler's field casing exactly — same
// object-initializer property names run through the same camelCase
// serialization, confirmed against GameplayPick above. wasCommissionerOverride
// is always false and vetoedByName/savedByName are always null for sub-draft
// picks (GetSubDraftGameplayQueryHandler hardcodes these — sub-drafts have no
// commissioner overrides, and the query doesn't join for veto-issuer names).
// Track vetoedByName locally in session state instead, same as the issuer
// picker already does in seed-picks-step.tsx.

export interface SubDraftGameplayPosition {
  positionPublicId: string;
  positionName: string;
  ownedBoardSlots: number[];
  hasBonusVeto: boolean;
  hasBonusVetoOverride: boolean;
  assignedParticipantId: string | null;
  assignedParticipantKind: number | null;
  assignedParticipantName: string | null;
  isCommunityPosition: boolean;
}

export interface SubDraftGameplayPick {
  playOrder: number;
  boardPosition: number;
  movieTitle: string;
  movieYear: string | null;
  tmdbId: number | null;
  imdbId: string | null;
  igdbId: number | null;
  mediaType: number | null;
  playedById: string;
  playedByKind: number;
  playedByName: string;
  wasVetoed: boolean;
  wasVetoOverridden: boolean;
  wasCommissionerOverride: boolean;
  isPhantomPick?: boolean | null;
  vetoedByName: string | null;
  savedByName: string | null;
}

export interface SubDraftGameplayTriviaResult {
  participantId: string;
  participantKind: number;
  participantName: string;
  questionsWon: number;
  position: number;
}

export interface SubDraftGameplay {
  subDraftPublicId: string;
  index: number;
  status: number; // SubDraftStatus: Pending=0, Active=1, Completed=2
  draftPositions: SubDraftGameplayPosition[];
  picks: SubDraftGameplayPick[];
  triviaResults: SubDraftGameplayTriviaResult[];
}

export async function getSubDraftGameplay(
  accessToken: string | undefined,
  draftPartId: string,
  subDraftId: string
): Promise<SubDraftGameplay | null> {
  try {
    const res = await fetch(
      `${apiBase}/draft-parts/${draftPartId}/sub-drafts/${subDraftId}/gameplay`,
      { headers: authHeaders(accessToken), cache: "no-store" }
    );
    if (!res.ok) return null;
    const text = await res.text();
    if (!text) return null;
    return JSON.parse(text) as SubDraftGameplay;
  } catch (err) {
    console.error("[getSubDraftGameplay]", err);
    return null;
  }
}

// No seed variant needed — same reasoning as playPick: ActedByPublicId comes
// straight from the JWT (PlaySubDraftPickCommandHandler doesn't check it
// against a specific role), so the seeding admin's own token is harmless.
//
// draftPartPublicId/subDraftPublicId are sent in the body as well as the
// URL — confirmed necessary for trivia/position/veto/advance in
// speed-draft-tabs.tsx (the [FromRoute]-bound properties on these DTOs come
// back empty without it; the body is the actual source these commands read
// from, not route binding).
//
// Retries a transient "movie not found" — importAndResolveTitle's poll (in
// seed-speed-draft-step.tsx) only confirms the title landed in the Movies
// module's own table; a second, separate outbox hop syncs it into the
// Drafts module's own denormalized copy, which is what this endpoint
// actually reads from. That hop can still be in flight even after resolve
// succeeds. Same retry shape as speed-draft-pick-panel.tsx's submitPick
// (live gameplay) — 5 attempts, 1s apart, only for a 404/500 whose message
// actually says "not found" rather than retrying every failure blindly.
export async function playSubDraftPick(
  accessToken: string,
  body: {
    draftPartId: string;
    subDraftId: string;
    position: number;
    playOrder: number;
    participantPublicId: string;
    participantKind: number;
    moviePublicId: string;
  }
): Promise<void> {
  const url = `${apiBase}/draft-parts/${body.draftPartId}/sub-drafts/${body.subDraftId}/picks`;
  const payload = JSON.stringify({
    draftPartPublicId: body.draftPartId,
    subDraftPublicId: body.subDraftId,
    moviePublicId: body.moviePublicId,
    position: body.position,
    playOrder: body.playOrder,
    participantPublicId: body.participantPublicId,
    participantKind: body.participantKind,
  });

  const maxAttempts = 5;

  for (let attempt = 1; attempt <= maxAttempts; attempt++) {
    const res = await fetch(url, {
      method: "POST",
      headers: { Authorization: `Bearer ${accessToken}`, "Content-Type": "application/json" },
      body: payload,
    });

    if (res.ok) return;

    const problem = await res.json().catch(() => null);
    const detail: string = problem?.detail ?? "";

    const isTransientNotFound =
      (res.status === 404 || res.status === 500) && detail.toLowerCase().includes("not found");

    if (!isTransientNotFound || attempt === maxAttempts) {
      throw new Error(detail || `Failed to record sub-draft pick: ${res.status}`);
    }

    await new Promise((r) => setTimeout(r, 1000));
  }
}

export async function applySubDraftVeto(
  accessToken: string,
  params: {
    draftPartId: string;
    subDraftId: string;
    playOrder: number;
    issuerPublicId: string;
    issuerKind: number;
  }
): Promise<void> {
  const res = await fetch(
    `${apiBase}/draft-parts/${params.draftPartId}/sub-drafts/${params.subDraftId}/picks/${params.playOrder}/veto`,
    {
      method: "POST",
      headers: { Authorization: `Bearer ${accessToken}`, "Content-Type": "application/json" },
      body: JSON.stringify({
        draftPartPublicId: params.draftPartId,
        subDraftPublicId: params.subDraftId,
        playOrder: params.playOrder,
        issuerPublicId: params.issuerPublicId,
        issuerKind: params.issuerKind,
      }),
    }
  );
  if (!res.ok) {
    const problem = await res.json().catch(() => null);
    throw new Error(problem?.detail ?? `Failed to apply sub-draft veto: ${res.status}`);
  }
}

// Submitting results also activates the sub-draft server-side
// (DraftPart.AssignSubDraftTriviaResults calls SubDraft.Activate()) — there
// is no separate "start" call and no skip option, unlike the part-level
// trivia step. Reuses TriviaResultEntryBody, same shape as AssignSubDraftTriviaRequest.
export async function assignSubDraftTrivia(
  accessToken: string,
  params: { draftPartId: string; subDraftId: string; results: TriviaResultEntryBody[] }
): Promise<void> {
  const res = await fetch(
    `${apiBase}/draft-parts/${params.draftPartId}/sub-drafts/${params.subDraftId}/trivia-results`,
    {
      method: "POST",
      headers: { Authorization: `Bearer ${accessToken}`, "Content-Type": "application/json" },
      body: JSON.stringify({
        draftPartPublicId: params.draftPartId,
        subDraftPublicId: params.subDraftId,
        results: params.results,
      }),
    }
  );
  if (!res.ok) {
    const problem = await res.json().catch(() => null);
    throw new Error(problem?.detail ?? `Failed to assign sub-draft trivia: ${res.status}`);
  }
}

// winnerChoice must be "A" or "B" (DraftPart.AssignSubDraftPosition rejects
// anything else). Only valid once the sub-draft is Active (trivia already
// submitted) and only before either slot has been assigned.
export async function assignSubDraftPosition(
  accessToken: string,
  params: {
    draftPartId: string;
    subDraftId: string;
    winnerParticipantPublicId: string;
    winnerParticipantKind: number;
    choice: "A" | "B";
  }
): Promise<void> {
  const res = await fetch(
    `${apiBase}/draft-parts/${params.draftPartId}/sub-drafts/${params.subDraftId}/position`,
    {
      method: "POST",
      headers: { Authorization: `Bearer ${accessToken}`, "Content-Type": "application/json" },
      body: JSON.stringify({
        draftPartPublicId: params.draftPartId,
        subDraftPublicId: params.subDraftId,
        winnerParticipantPublicId: params.winnerParticipantPublicId,
        winnerParticipantKind: params.winnerParticipantKind,
        choice: params.choice,
      }),
    }
  );
  if (!res.ok) {
    const problem = await res.json().catch(() => null);
    throw new Error(problem?.detail ?? `Failed to assign sub-draft position: ${res.status}`);
  }
}

// Completes the named sub-draft (Active -> Completed) and, server-side,
// rolls unused veto tokens into whichever sub-draft comes next — no separate
// call needed for that. On the 3rd sub-draft this also fires
// AllSubDraftsCompletedDomainEvent, but that's consumed elsewhere, not
// something the wizard needs to react to directly.
export async function advanceSubDraft(
  accessToken: string,
  params: { draftPartId: string; subDraftId: string }
): Promise<void> {
  const res = await fetch(
    `${apiBase}/draft-parts/${params.draftPartId}/sub-drafts/${params.subDraftId}/advance`,
    {
      method: "POST",
      headers: { Authorization: `Bearer ${accessToken}`, "Content-Type": "application/json" },
      body: JSON.stringify({
        draftPartPublicId: params.draftPartId,
        subDraftPublicId: params.subDraftId,
      }),
    }
  );
  if (!res.ok) {
    const problem = await res.json().catch(() => null);
    throw new Error(problem?.detail ?? `Failed to advance sub-draft: ${res.status}`);
  }
}

export async function searchImdbPeople(
  accessToken: string,
  query: string
): Promise<ImdbPersonSearchResult[]> {
  const res = await fetch(
    `${apiBase}/movie-people/search?query=${encodeURIComponent(query)}`,
    { headers: { Authorization: `Bearer ${accessToken}` } }
  );

  if (!res.ok) {
    return [];
  }

  const data = await res.json();
  return data.results ?? data.items ?? [];
}