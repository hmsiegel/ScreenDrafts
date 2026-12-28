// src/app/admin/drafts/new/create-draft-form.tsx
"use client";

import { useState, useEffect, useRef } from "react";
import { useRouter } from "next/navigation";
import {
  AdminSeriesOption,
  AdminHostOption,
  createDraft,
  syncPredictionConfig,
  getDraft,
  addSubDraft,
  setSubDraftSubject,
  setSpeedDraftPositions,
  searchImdbPeople,
  addBoostersChampionAssignment,
  updateDraft,
  setDraftTvSeriesRestriction,
  type ImdbPersonSearchResult,
} from "@/services/admin/fetch-admin-drafts";
import { DrafterPicker } from "../../drafter-teams/drafter-picker";
import { CampaignResponse, CategoryResponse, SmartEnumResponse } from "@/lib/dto";
import { formatDraftType } from "@/lib/draft-type-display";
import { ParticipantsSection } from "./participants-section";
import { CommunityConfig, CommunitySection, defaultCommunityConfig, RULE_KIND_VALUE } from "./community-section";
import { getDefaultPositions, isFixedPositionType, PositionConfig, PositionsEditor } from "./positions-editor";
import { defaultPredictionConfig, PredictionConfig, PredictionRulesSection } from "./prediction-rules-section";
import { MovieSearchPicker } from "./movie-search-picker";
import type { ResolvedMovie } from "@/lib/movie-resolve";
import {
  TvSeriesRestrictionField,
  type TvSeriesRestrictionValue,
} from "@/components/drafts/tv-series-restriction-field";

const LABEL = "block text-[11px] font-mono tracking-widest text-sd-ink/60 uppercase mb-1";
const INPUT =
  "border border-sd-ink/20 bg-sd-paper px-3 py-2 text-sd-ink font-sans text-sm focus:outline-hidden focus:ring-2 focus:ring-sd-blue rounded-sm w-full";
const SELECT =
  "border border-sd-ink/20 bg-sd-paper px-3 py-2 text-sd-ink font-sans text-sm focus:outline-hidden focus:ring-2 focus:ring-sd-blue rounded-sm w-full";
const BTN_PRIMARY =
  "bg-sd-red text-white font-oswald font-medium tracking-wide uppercase px-5 py-2.5 hover:bg-sd-red/90 disabled:opacity-50 transition-colors";
const BTN_SECONDARY =
  "border border-sd-ink/20 text-sd-ink font-sans text-sm px-4 py-2 hover:bg-sd-ink/5 disabled:opacity-50 transition-colors rounded-sm";
const SECTION_HEADING =
  "font-oswald font-bold text-[18px] tracking-wide uppercase text-sd-ink mb-4 pb-2 border-b border-sd-ink/10";

// ── Series kind groupings ─────────────────────────────────────────────────────
// Main Feed: LegendsSuper (9), Regular (0), LiveDraft (6)
// Patreon:   Regular (0), LiveDraft (6), FranchiseMiniSuper (1),
//            InMemoriam (2), LegendsMega (3), BestPictureNominee (4),
//            PatreonVs (5), Special (7), SpeedDrafts (8)

const MAIN_FEED_KINDS = new Set([0, 6, 9]);
const PATREON_KINDS = new Set([0, 1, 2, 3, 4, 5, 6, 7, 8]);

type FeedType = "main" | "patreon" | "";

// Confirmed against the actual SubjectKind SmartEnum: Actor/Director/Word.
const SUBJECT_KIND_OPTIONS = [
  { value: 0, label: "Actor" },
  { value: 1, label: "Director" },
  { value: 2, label: "Word" },
];

const PERSON_SUBJECT_KINDS = new Set([0, 1]); // Actor, Director

interface SubDraftSubjectDraft {
  index: number;
  subjectKind: number;
  subjectName: string;
  // Only set for Actor/Director — resolved via person search, not typed.
  // Null for Word, which stays free text.
  subjectImdbId: string | null;
  subjectPhotoUrl: string | null;
  // [Drafter A, Drafter B] public ids. Used only when more than 2 drafters are selected.
  drafterPublicIds: [string, string];
}

function defaultSubDraftSubjects(): SubDraftSubjectDraft[] {
  return [1, 2, 3].map((index) => ({
    index,
    subjectKind: 0,
    subjectName: "",
    subjectImdbId: null,
    subjectPhotoUrl: null,
    drafterPublicIds: ["", ""],
  }));
}

// Debounced IMDb person search + select, replacing free-text entry for
// Actor/Director subjects. Once a person is picked, shows a compact
// resolved state (photo + name + "change") instead of the search box —
// mirrors picking, not typing, matching the "open IMDb and search" flow
// this whole redesign is trying to replicate at setup time instead of live.
function PersonSubjectPicker({
  accessToken,
  value,
  onChange,
}: {
  accessToken: string;
  value: SubDraftSubjectDraft;
  onChange: (next: Partial<SubDraftSubjectDraft>) => void;
}) {
  const [query, setQuery] = useState("");
  const [results, setResults] = useState<ImdbPersonSearchResult[]>([]);
  const [loading, setLoading] = useState(false);
  const debounceRef = useRef<ReturnType<typeof setTimeout> | null>(null);

  useEffect(() => {
    if (debounceRef.current) clearTimeout(debounceRef.current);
    if (query.trim().length < 2) {
      setResults([]);
      setLoading(false);
      return;
    }
    // A slow search can answer after a newer one; ignore it.
    let stale = false;
    debounceRef.current = setTimeout(async () => {
      setLoading(true);
      try {
        const found = await searchImdbPeople(accessToken, query.trim());
        if (!stale) setResults(found);
      } finally {
        if (!stale) setLoading(false);
      }
    }, 350);
    return () => {
      stale = true;
      if (debounceRef.current) clearTimeout(debounceRef.current);
    };
  }, [query, accessToken]);

  if (value.subjectImdbId) {
    return (
      <div className="flex items-center gap-2 border border-sd-ink/20 bg-sd-paper px-3 py-2">
        {value.subjectPhotoUrl ? (
          <img
            src={value.subjectPhotoUrl}
            alt=""
            className="w-8 h-8 rounded-full object-cover shrink-0"
          />
        ) : (
          <div className="w-8 h-8 rounded-full bg-sd-ink/10 shrink-0" />
        )}
        <span className="text-sm text-sd-ink flex-1 truncate">{value.subjectName}</span>
        <button
          type="button"
          onClick={() => onChange({ subjectName: "", subjectImdbId: null, subjectPhotoUrl: null })}
          className="text-[11px] font-mono text-sd-blue hover:text-sd-ink uppercase shrink-0"
        >
          Change
        </button>
      </div>
    );
  }

  return (
    <div className="relative">
      <input
        type="text"
        className={INPUT}
        value={query}
        onChange={(e) => setQuery(e.target.value)}
        placeholder="Search IMDb for a person…"
      />
      {(loading || results.length > 0) && query.trim().length >= 2 && (
        <div className="absolute z-10 mt-1 w-full max-h-64 overflow-y-auto border border-sd-ink/20 bg-white shadow-lg">
          {loading && (
            <p className="px-3 py-2 text-[11px] font-mono text-sd-ink/40 italic">Searching…</p>
          )}
          {!loading &&
            results.map((r) => (
              <button
                key={r.imdbId}
                type="button"
                onClick={() => {
                  onChange({
                    subjectName: r.name,
                    subjectImdbId: r.imdbId,
                    subjectPhotoUrl: r.photoUrl ?? null,
                  });
                  setQuery("");
                  setResults([]);
                }}
                className="flex items-center gap-2 w-full px-3 py-2 hover:bg-sd-ink/5 text-left"
              >
                {r.photoUrl ? (
                  <img
                    src={r.photoUrl}
                    alt=""
                    className="w-8 h-8 rounded-full object-cover shrink-0"
                  />
                ) : (
                  <div className="w-8 h-8 rounded-full bg-sd-ink/10 shrink-0" />
                )}
                <div className="min-w-0">
                  <p className="text-sm text-sd-ink truncate">{r.name}</p>
                  {r.description && (
                    <p className="text-[11px] text-sd-ink/50 truncate">{r.description}</p>
                  )}
                </div>
              </button>
            ))}
          {!loading && results.length === 0 && (
            <p className="px-3 py-2 text-[11px] font-mono text-sd-ink/40 italic">No results.</p>
          )}
        </div>
      )}
    </div>
  );
}

function getMaxPositionsConfig(draftTypeName: string): { max: number; locked: boolean } {
  switch (draftTypeName) {
    case "Standard": return { max: 7, locked: true };
    case "SpeedDraft": return { max: 7, locked: true };
    case "MiniSuper": return { max: 5, locked: true };
    default: return { max: 7, locked: false };
  }
}

interface PartConfig {
  partIndex: number;
  minPositions: number;
  maxPositions: number;
  maxLocked: boolean;
  collapsed: boolean;
  communityConfig: CommunityConfig;
  predictionConfig: PredictionConfig;
  positions: PositionConfig[];
}

interface SelectedHost {
  publicId: string;
  displayName: string;
  role: "Primary" | "CoHost";
}

interface Props {
  seriesList: AdminSeriesOption[];
  hostList: AdminHostOption[];
  categoryList: CategoryResponse[];
  campaignList: CampaignResponse[];
  accessToken: string;
}

export default function CreateDraftForm({
  seriesList,
  hostList,
  categoryList,
  campaignList,
  accessToken,
}: Props) {
  const router = useRouter();

  const [title, setTitle] = useState("");
  const [selectedFeed, setSelectedFeed] = useState<FeedType>("");
  const [selectedSeriesId, setSelectedSeriesId] = useState("");
  const [selectedDraftType, setSelectedDraftType] = useState<SmartEnumResponse | null>(null);

  const [numParts, setNumParts] = useState(1);
  const [parts, setParts] = useState<PartConfig[]>([
    {
      partIndex: 1,
      minPositions: 1,
      maxPositions: 7,
      maxLocked: true,
      collapsed: false,
      communityConfig: defaultCommunityConfig(),
      predictionConfig: defaultPredictionConfig(),
      positions: getDefaultPositions("Standard"),
    },
  ]);

  const [hosts, setHosts] = useState<SelectedHost[]>([]);
  const [hostSearch, setHostSearch] = useState("");
  const [selectedDrafterIds, setSelectedDrafterIds] = useState<Set<string>>(new Set());
  const [drafterNames, setDrafterNames] = useState<Map<string, string>>(new Map());  // Draft-level policy flags — mirror edit-draft-form.tsx's Core Details fields exactly.
  // Neither is in the initial createDraft() payload (CreateDraftCommand's exact shape
  // isn't something I have visibility into), so both are set via a follow-up updateDraft()
  // call right after creation, before anything is redirected to. Safe: UpdateDraftCommand's
  // "locked after a part starts" guard only blocks this once a part has actually started,
  // which nothing has at this point.
  const [useFungibleToken, setUseFungibleToken] = useState(false);
  const [fungibleTokenName, setFungibleTokenName] = useState("");
  const [isHostless, setIsHostless] = useState(false);

  // Same "set via a follow-up call right after creation" pattern as
  // fungibleTokenName/isHostless just above — SetTvSeriesRestriction is its
  // own endpoint (not part of CreateDraftCommand), and the backend enforces
  // this can only happen while the draft is still in the Created state,
  // which is trivially true immediately after creation.
  const [tvSeriesRestriction, setTvSeriesRestriction] = useState<TvSeriesRestrictionValue>({
    tvSeriesTmdbId: null,
    tvSeriesTitle: null,
  });

  function handleToggleFungibleToken(checked: boolean) {
    setUseFungibleToken(checked);
    if (!checked) {
      setFungibleTokenName("");
      // Bonus Token only applies on a fungible-token draft — clear any stale true
      // left over from before the toggle so it can't ride along hidden once the
      // checkbox disappears.
      setParts((prev) =>
        prev.map((part) => ({
          ...part,
          positions: part.positions.map((p) => ({
            ...p,
            hasBonusFungibleToken: false,
          })),
        }))
      );
      return;
    }
    // Veto/Override are baked into the fungible token itself on these drafts —
    // clear any bonus veto/override left over from before the toggle so a
    // stale true doesn't ride along hidden once those columns disappear.
    setParts((prev) =>
      prev.map((part) => ({
        ...part,
        positions: part.positions.map((p) => ({
          ...p,
          hasBonusVeto: false,
          hasBonusVetoOverride: false,
        })),
      }))
    );
  }

  // Legends Mega only — see the gated section below. A specific film reserved for a
  // specific drafter; can be left unassigned and set later if the title isn't decided
  // at draft-setup time (mirrors CommunityFilmRule's own TmdbId nullability). tmdbId/
  // title are set together via MovieSearchPicker — never hand-typed.
  const [boostersChampionAssignments, setBoostersChampionAssignments] = useState<
    { drafterPublicId: string; drafterDisplayName: string; tmdbId: number | null; title: string | null }[]
  >([]);

  function handleAddBoostersChampion(drafter: { publicId: string; displayName: string }) {
    setBoostersChampionAssignments((prev) => [
      ...prev,
      {
        drafterPublicId: drafter.publicId,
        drafterDisplayName: drafter.displayName,
        tmdbId: null,
        title: null,
      },
    ]);
  }

  function handleRemoveBoostersChampion(drafterPublicId: string) {
    setBoostersChampionAssignments((prev) =>
      prev.filter((a) => a.drafterPublicId !== drafterPublicId)
    );
  }

  function handleBoostersChampionFilmSelected(drafterPublicId: string, movie: ResolvedMovie) {
    setBoostersChampionAssignments((prev) =>
      prev.map((a) =>
        a.drafterPublicId === drafterPublicId ? { ...a, tmdbId: movie.tmdbId, title: movie.title } : a
      )
    );
  }

  function handleBoostersChampionFilmCleared(drafterPublicId: string) {
    setBoostersChampionAssignments((prev) =>
      prev.map((a) => (a.drafterPublicId === drafterPublicId ? { ...a, tmdbId: null, title: null } : a))
    );
  }
  const [selectedTeamIds, setSelectedTeamIds] = useState<Set<string>>(new Set());
  const [selectedCategoryIds, setSelectedCategoryIds] = useState<Set<string>>(new Set());
  const [campaignId, setCampaignId] = useState("");
  const [subDraftSubjects, setSubDraftSubjects] = useState<SubDraftSubjectDraft[]>(
    defaultSubDraftSubjects()
  );

  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  // Filter series by selected feed
  const filteredSeriesList = selectedFeed === ""
    ? []
    : seriesList.filter((s) =>
      selectedFeed === "main"
        ? MAIN_FEED_KINDS.has(s.kindValue)
        : PATREON_KINDS.has(s.kindValue)
    );

  const selectedSeries = seriesList.find((s) => s.publicId === selectedSeriesId);
  const availableDraftTypes = selectedSeries?.allowedDraftTypes ?? [];

  function handleFeedChange(feed: FeedType) {
    setSelectedFeed(feed);
    setSelectedSeriesId("");
    setSelectedDraftType(null);
  }

  function handleSeriesChange(seriesId: string) {
    setSelectedSeriesId(seriesId);
    const series = seriesList.find((s) => s.publicId === seriesId);
    const defaultType = series?.defaultDraftType ?? series?.allowedDraftTypes?.[0] ?? null;
    setSelectedDraftType(defaultType ?? null);
    if (defaultType?.name) {
      syncPartsToType(defaultType.name, numParts);
    }
  }

  function handleDraftTypeChange(typeName: string) {
    const typeObj = availableDraftTypes.find((t) => t.name === typeName) ?? null;
    setSelectedDraftType(typeObj);
    const count = typeName === "SpeedDraft" ? 1 : numParts;
    if (typeName === "SpeedDraft") setNumParts(1);
    syncPartsToType(typeName, count);
  }

  function syncPartsToType(typeName: string, count: number) {
    const { max, locked } = getMaxPositionsConfig(typeName);
    setParts((prev) =>
      Array.from({ length: count }, (_, i) => ({
        partIndex: i + 1,
        minPositions: 1,
        maxPositions: max,
        maxLocked: locked,
        collapsed: i > 0,
        communityConfig: prev[i]?.communityConfig ?? defaultCommunityConfig(),
        predictionConfig: prev[i]?.predictionConfig ?? defaultPredictionConfig(),
        positions: getDefaultPositions(typeName),
      }))
    );
  }

  function handleNumPartsChange(n: number) {
    const count = Math.max(1, n);
    setNumParts(count);
    const typeName = selectedDraftType?.name ?? "";
    const { max, locked } = getMaxPositionsConfig(typeName);
    setParts((prev) =>
      Array.from({ length: count }, (_, i) => ({
        partIndex: i + 1,
        minPositions: 1,
        maxPositions: parts[i]?.maxPositions ?? max,
        maxLocked: locked,
        collapsed: i > 0,
        communityConfig: prev[i]?.communityConfig ?? defaultCommunityConfig(),
        predictionConfig: prev[i]?.predictionConfig ?? defaultPredictionConfig(),
        positions: prev[i]?.positions ?? getDefaultPositions(typeName),
      }))
    );
  }

  function updatePartMax(idx: number, value: number) {
    setParts((prev) =>
      prev.map((p, i) => (i === idx ? { ...p, maxPositions: Math.max(1, value) } : p))
    );
  }

  function updatePartPositions(idx: number, positions: PositionConfig[]) {
    setParts((prev) =>
      prev.map((p, i) => (i === idx ? { ...p, positions } : p))
    );
  }

  function updatePartCommunityConfig(idx: number, config: CommunityConfig) {
    setParts((prev) =>
      prev.map((p, i) => (i === idx ? { ...p, communityConfig: config } : p))
    );
  }

  function updatePartPredictionConfig(idx: number, config: PredictionConfig) {
    setParts((prev) =>
      prev.map((p, i) => (i === idx ? { ...p, predictionConfig: config } : p))
    );
  }

  function togglePartCollapsed(idx: number) {
    setParts((prev) =>
      prev.map((p, i) => (i === idx ? { ...p, collapsed: !p.collapsed } : p))
    );
  }

  function addHost(host: AdminHostOption) {
    if (hosts.some((h) => h.publicId === host.publicId)) return;
    setHosts((prev) => [
      ...prev,
      { publicId: host.publicId, displayName: host.displayName, role: "CoHost" },
    ]);
  }

  function removeHost(publicId: string) {
    setHosts((prev) => prev.filter((h) => h.publicId !== publicId));
  }

  function setHostRole(publicId: string, role: "Primary" | "CoHost") {
    setHosts((prev) =>
      prev.map((h) => {
        if (h.publicId === publicId) return { ...h, role };
        if (role === "Primary" && h.role === "Primary") return { ...h, role: "CoHost" };
        return h;
      })
    );
  }

  function toggleDrafter(id: string, displayName?: string) {
    if (displayName) setDrafterNames((prev) => new Map(prev).set(id, displayName));
    setSelectedDrafterIds((prev) => {
      const next = new Set(prev);
      if (next.has(id)) next.delete(id); else next.add(id);
      return next;
    });
  }

  function toggleTeam(id: string) {
    setSelectedTeamIds((prev) => {
      const next = new Set(prev);
      if (next.has(id)) next.delete(id); else next.add(id);
      return next;
    });
  }

  function toggleCategory(id: string) {
    setSelectedCategoryIds((prev) => {
      const next = new Set(prev);
      if (next.has(id)) next.delete(id); else next.add(id);
      return next;
    });
  }

  const filteredHosts = hostList.filter(
    (h) =>
      !hosts.some((sel) => sel.publicId === h.publicId) &&
      h.displayName.toLowerCase().includes(hostSearch.toLowerCase())
  );

  const hasPrimaryHost = hosts.length === 0 || hosts.some((h) => h.role === "Primary");
  const isSpeedDraft = selectedDraftType?.name === "SpeedDraft";
  const speedDraftHasValidRoster = selectedDrafterIds.size >= 2 && selectedTeamIds.size === 0;
  // More than 2 drafters: each sub-draft names its own pair, and everyone selected must play.
  const needsPairs = isSpeedDraft && selectedDrafterIds.size > 2;
  const pairedDrafterIds = new Set(subDraftSubjects.flatMap((s) => s.drafterPublicIds));
  const speedDraftPairsFilled =
    !needsPairs ||
    (subDraftSubjects.every(({ drafterPublicIds: [a, b] }) =>
      selectedDrafterIds.has(a) && selectedDrafterIds.has(b) && a !== b
    ) &&
      [...selectedDrafterIds].every((id) => pairedDrafterIds.has(id)));
  const hasAtLeastOneHost = hosts.length >= 1;
  const speedDraftSubjectsFilled = subDraftSubjects.every(
    (s) =>
      s.subjectName.trim() !== "" &&
      (!PERSON_SUBJECT_KINDS.has(s.subjectKind) || !!s.subjectImdbId)
  );

  // GameBoard.AssignDraftPositions requires draftPositions.Count to exactly
  // equal TotalDrafters + TotalDrafterTeams for a part, and rejects Count==0
  // even when the participant count is also 0. Two valid states follow:
  // nobody selected yet (skip positions entirely, add both later via edit —
  // CreateDraftCommandHandler already skips AssignDraftPositions when a
  // part's Positions array is empty) or a full, matching roster. Anything
  // in between — some participants picked but not enough to fill every
  // part's position slots — can never be saved, so it's caught here with a
  // clear message instead of surfacing GameBoard.InvalidNumberOfParticipants.
  const totalParticipants = selectedDrafterIds.size + selectedTeamIds.size;
  const partialParticipantParts = isSpeedDraft
    ? []
    : parts.filter((p) => p.positions.length > 0 && totalParticipants !== p.positions.length);
  const hasPartialParticipants = totalParticipants > 0 && partialParticipantParts.length > 0;
  const partialParticipantMessage = hasPartialParticipants
    ? partialParticipantParts.length === 1
      ? `${totalParticipants} participant${totalParticipants !== 1 ? "s" : ""} selected, but ` +
      `Part ${partialParticipantParts[0].partIndex} has ${partialParticipantParts[0].positions.length} position${partialParticipantParts[0].positions.length !== 1 ? "s" : ""} defined. ` +
      `Select exactly ${partialParticipantParts[0].positions.length}, or clear all participants and add them later.`
      : `${totalParticipants} participant${totalParticipants !== 1 ? "s" : ""} selected, but these parts don't have a matching number of positions: ` +
      `${partialParticipantParts.map((p) => `Part ${p.partIndex} (${p.positions.length})`).join(", ")}. ` +
      `Select a matching count, or clear all participants and add them later.`
    : null;

  const canSubmit =
    title.trim() !== "" &&
    selectedSeriesId !== "" &&
    selectedDraftType !== null &&
    hasPrimaryHost &&
    !hasPartialParticipants &&
    (!isSpeedDraft ||
      (speedDraftHasValidRoster && speedDraftPairsFilled && hasAtLeastOneHost && speedDraftSubjectsFilled));

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    if (!canSubmit || submitting) return;
    setError(null);
    setSubmitting(true);

    try {
      const created = await createDraft(accessToken, {
        title: title.trim(),
        draftType: selectedDraftType!.value ?? 0,
        seriesId: selectedSeriesId,
        parts: parts.map((part) => ({
          partIndex: parts.length === 1 ? 1 : part.partIndex,
          minimumPosition: part.minPositions,
          maximumPosition: part.maxPositions,
          community: part.communityConfig.enabled
            ? {
              maxCommunityPicks: part.communityConfig.maxCommunityPicks,
              maxCommunityVetoes: part.communityConfig.maxCommunityVetoes,
              filmRules: part.communityConfig.filmRules
                .filter((r) => r.status !== "removing")
                .map((r) => ({
                  ruleKind: RULE_KIND_VALUE[r.ruleKind],
                  targetSlot: r.targetSlot ?? null,
                  tmdbId: r.tmdbId ?? null,
                })),
            }
            : null,
          // totalParticipants === 0 means nobody's been added yet — send no
          // positions so CreateDraftCommandHandler skips AssignDraftPositions
          // entirely (it only calls it when Positions.Count > 0) rather than
          // failing on a 0-vs-N mismatch. canSubmit blocks every other
          // mismatch, so any non-zero selection here is already a match.
          positions:
            // More than 2 speed drafters can't share one A/B board; each sub-draft has its own.
            (totalParticipants === 0 && !isSpeedDraft) || needsPairs
              ? []
              : part.positions.map((p) => ({
                name: p.name,
                picks: p.picks,
                hasBonusVeto: p.hasBonusVeto,
                hasBonusVetoOverride: p.hasBonusVetoOverride,
                hasBonusFungibleToken: p.hasBonusFungibleToken,
              })),
        })),
        hosts: hosts.map((h) => ({
          hostPublicId: h.publicId,
          hostRole: h.role === "Primary" ? 0 : 1,
        })),
        drafterIds: [...selectedDrafterIds],
        teamIds: [...selectedTeamIds],
        categoryIds: [...selectedCategoryIds],
        campaignId: campaignId || null,
        releaseChannel: selectedFeed === "patreon" ? 1 : 0,
      });

      // Draft-level policy flags — not part of the initial create payload (see the state
      // declarations above for why), set here immediately after creation while nothing
      // has started yet. Only call this when something's actually set, avoiding a
      // no-op PUT on every single draft creation.
      if (fungibleTokenName.trim() || isHostless) {
        await updateDraft(accessToken, created.publicId, {
          draftTypeValue: selectedDraftType!.value ?? 0,
          fungibleTokenName: fungibleTokenName.trim() || undefined,
          isHostless,
        });
      }

      if (tvSeriesRestriction.tvSeriesTmdbId) {
        await setDraftTvSeriesRestriction(
          accessToken,
          created.publicId,
          tvSeriesRestriction.tvSeriesTmdbId,
          tvSeriesRestriction.tvSeriesTitle
        );
      }

      const hasPredictions = parts.some((p) => p.predictionConfig.enabled);
      if (hasPredictions) {
        const detail = await getDraft(accessToken, created.publicId);
        if (detail) {
          for (let i = 0; i < parts.length; i++) {
            const config = parts[i].predictionConfig;
            if (!config.enabled) continue;
            const detailPart = detail.parts.find((dp) => dp.partIndex === parts[i].partIndex);
            if (detailPart) {
              await syncPredictionConfig(accessToken, detailPart.publicId, config);
            }
          }
        }
      }

      if (isSpeedDraft) {
        const detail = await getDraft(accessToken, created.publicId);
        const draftPart = detail?.parts.find((dp) => dp.partIndex === 1);
        if (draftPart) {
          // Sequential, not Promise.all — each AddSubDraft call needs the
          // previous one committed since index uniqueness is checked against
          // the current state of the aggregate, and running them concurrently
          // risks two calls both seeing the same "not yet added" state.
          for (const subject of subDraftSubjects) {
            const subDraftPublicId = await addSubDraft(
              accessToken,
              draftPart.publicId,
              subject.index,
              needsPairs ? subject.drafterPublicIds : undefined
            );
            await setSubDraftSubject(
              accessToken,
              draftPart.publicId,
              subDraftPublicId,
              subject.subjectKind,
              subject.subjectName.trim(),
              subject.subjectImdbId
            );
          }

          // Once, after all three sub-drafts exist — creates the fixed A/B
          // positions on every sub-draft's board at once. Without this,
          // GetSubDraftGameplay returns an empty draftPositions array for
          // every round and the live page has nothing to gate the position-
          // choice picker on.
          await setSpeedDraftPositions(accessToken, draftPart.publicId);
        }
      }

      if (boostersChampionAssignments.length > 0) {
        const detail = await getDraft(accessToken, created.publicId);
        const draftPart = detail?.parts.find((dp) => dp.partIndex === 1);
        if (draftPart) {
          for (const assignment of boostersChampionAssignments) {
            await addBoostersChampionAssignment(
              accessToken,
              draftPart.publicId,
              assignment.drafterPublicId,
              assignment.tmdbId
            );
          }
        }
      }

      router.push(`/admin/drafts`);
    } catch (err) {
      setError(err instanceof Error ? err.message : "An unexpected error occurred.");
    } finally {
      setSubmitting(false);
    }
  }

  const draftTypeName = selectedDraftType?.name ?? "";
  const fixedPositions = isFixedPositionType(draftTypeName);

  return (
    <form onSubmit={handleSubmit} className="space-y-10">
      {/* ── Section 1: Core metadata ── */}
      <section>
        <h2 className={SECTION_HEADING}>Core Details</h2>
        <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
          <div className="md:col-span-3">
            <label className={LABEL}>
              Title <span className="text-sd-red">*</span>
            </label>
            <input
              type="text"
              className={INPUT}
              value={title}
              onChange={(e) => setTitle(e.target.value)}
              placeholder="Draft title"
              required
            />
          </div>

          {/* Feed selector */}
          <div>
            <label className={LABEL}>
              Feed <span className="text-sd-red">*</span>
            </label>
            <select
              className={SELECT}
              value={selectedFeed}
              onChange={(e) => handleFeedChange(e.target.value as FeedType)}
              required
            >
              <option value="">— Select feed —</option>
              <option value="main">Main Feed</option>
              <option value="patreon">Patreon</option>
            </select>
          </div>

          {/* Series selector — appears once feed is chosen */}
          <div>
            <label className={LABEL}>
              Series <span className="text-sd-red">*</span>
            </label>
            <select
              className={SELECT}
              value={selectedSeriesId}
              onChange={(e) => handleSeriesChange(e.target.value)}
              disabled={selectedFeed === ""}
              required
            >
              <option value="">
                {selectedFeed === "" ? "— Select feed first —" : "— Select series —"}
              </option>
              {filteredSeriesList.map((s) => (
                <option key={s.publicId} value={s.publicId}>
                  {s.name}
                </option>
              ))}
            </select>
          </div>

          {/* Draft type selector */}
          <div>
            <label className={LABEL}>
              Draft Type <span className="text-sd-red">*</span>
            </label>
            <select
              className={SELECT}
              value={selectedDraftType?.name ?? ""}
              onChange={(e) => handleDraftTypeChange(e.target.value)}
              disabled={availableDraftTypes.length === 0}
              required
            >
              <option value="">— Select draft type —</option>
              {availableDraftTypes.map((t) => (
                <option key={t.name} value={t.name ?? ""}>
                  {formatDraftType(t.name)}
                </option>
              ))}
            </select>
            {selectedSeriesId && availableDraftTypes.length === 0 && (
              <p className="text-[11px] text-sd-ink/50 mt-1 font-mono">
                No draft types available for this series.
              </p>
            )}
          </div>

          <div className="md:col-span-2">
            <label className="flex items-center gap-2 cursor-pointer select-none mb-2">
              <input
                type="checkbox"
                checked={useFungibleToken}
                onChange={(e) => handleToggleFungibleToken(e.target.checked)}
                className="accent-sd-red w-4 h-4"
              />
              <span className="text-[11px] font-mono tracking-widest text-sd-ink/60 uppercase">
                Use Fungible Token
              </span>
            </label>
            {useFungibleToken && (
              <>
                <label className={LABEL}>Token Name</label>
                <input
                  type="text"
                  className={INPUT}
                  value={fungibleTokenName}
                  onChange={(e) => setFungibleTokenName(e.target.value)}
                  placeholder="e.g. Blessing of Unusual Versatility"
                  required
                />
              </>
            )}
            <p className="text-[11px] font-mono text-sd-ink/50 mt-1">
              Only for drafts using a fungible veto/override token. Leave unchecked for a normal draft, where everyone gets a separate
              veto and override allotment instead.
            </p>
          </div>

          <div className="md:col-span-2">
            <label className="flex items-center gap-2 cursor-pointer select-none">
              <input
                type="checkbox"
                checked={isHostless}
                onChange={(e) => setIsHostless(e.target.checked)}
                className="accent-sd-red w-4 h-4"
              />
              <span className="text-[11px] font-mono tracking-widest text-sd-ink/60 uppercase">No Dedicated Host</span>
            </label>
            <p className="text-[11px] font-mono text-sd-ink/50 mt-1">
              For drafts with no dedicated host at all.  Picks get sent to another drafter to
              reveal instead of a host: automatically to &quot;the other drafter&quot; in a
              2-drafter draft, or a random draw among the rest in a larger one.
            </p>
          </div>

          <div className="md:col-span-3">
            <TvSeriesRestrictionField
              accessToken={accessToken}
              value={tvSeriesRestriction}
              onChange={setTvSeriesRestriction}
            />
          </div>
        </div>
      </section>

      {/* ── Section 2: Parts configuration ── */}
      <section>
        <h2 className={SECTION_HEADING}>Parts Configuration</h2>
        {!isSpeedDraft && (
          <div className="mb-6 max-w-40">
            <label className={LABEL}>Number of Parts</label>
            <input
              type="number"
              min={1}
              max={10}
              className={INPUT}
              value={numParts}
              onChange={(e) => handleNumPartsChange(parseInt(e.target.value, 10) || 1)}
            />
          </div>
        )}

        {numParts === 1 && parts[0]?.maxLocked && (
          <div className="space-y-4">
            <p className="text-[11px] font-mono text-sd-ink/50">
              Positions 1–{parts[0].maxPositions} (fixed by draft type)
            </p>
            <div>
              <p className={LABEL}>Positions</p>
              <PositionsEditor
                positions={parts[0].positions}
                onChange={(pos) => updatePartPositions(0, pos)}
                totalPicks={parts[0].maxPositions}
                readonly={fixedPositions}
                useFungibleToken={useFungibleToken}
              />
            </div>
          </div>
        )}

        {numParts === 1 && !parts[0]?.maxLocked && (
          <div className="space-y-4">
            <div className="max-w-40">
              <label className={LABEL}>Max Positions</label>
              <input
                type="number"
                min={1}
                className={INPUT}
                value={parts[0]?.maxPositions ?? 1}
                onChange={(e) => updatePartMax(0, parseInt(e.target.value, 10) || 1)}
              />
            </div>
            <div>
              <p className={LABEL}>Positions</p>
              <PositionsEditor
                positions={parts[0].positions}
                onChange={(pos) => updatePartPositions(0, pos)}
                totalPicks={parts[0].maxPositions}
                useFungibleToken={useFungibleToken}
              />
            </div>
          </div>
        )}

        {numParts > 1 && (
          <div className="space-y-3">
            {parts.map((part, idx) => (
              <div key={idx} className="border border-sd-ink/10 rounded-sm">
                <button
                  type="button"
                  className="w-full flex items-center justify-between px-4 py-3 text-left bg-sd-ink/5 hover:bg-sd-ink/10 transition-colors"
                  onClick={() => togglePartCollapsed(idx)}
                >
                  <span className="font-oswald font-medium text-sd-ink tracking-wide">
                    Part {part.partIndex}
                  </span>
                  <span className="text-sd-ink/50 text-sm">{part.collapsed ? "▶" : "▼"}</span>
                </button>

                {!part.collapsed && (
                  <div className="px-4 py-4 space-y-4">
                    <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
                      <div>
                        <label className={LABEL}>Part Index</label>
                        <div className="px-3 py-2 bg-sd-ink/5 rounded-sm text-sd-ink text-sm font-mono">
                          {part.partIndex}
                        </div>
                      </div>
                      <div>
                        <label className={LABEL}>Min Positions</label>
                        <div className="px-3 py-2 bg-sd-ink/5 rounded-sm text-sd-ink text-sm font-mono">
                          {part.minPositions}
                        </div>
                      </div>
                      <div>
                        <label className={LABEL}>Max Positions</label>
                        {part.maxLocked ? (
                          <div className="px-3 py-2 bg-sd-ink/5 rounded-sm text-sd-ink text-sm font-mono flex items-center gap-2">
                            {part.maxPositions}
                            <span className="text-[10px] text-sd-ink/40 font-mono uppercase tracking-wide">locked</span>
                          </div>
                        ) : (
                          <input
                            type="number"
                            min={1}
                            className={INPUT}
                            value={part.maxPositions}
                            onChange={(e) => updatePartMax(idx, parseInt(e.target.value, 10) || 1)}
                          />
                        )}
                      </div>
                    </div>

                    <div>
                      <p className={LABEL}>Positions</p>
                      <PositionsEditor
                        positions={part.positions}
                        onChange={(pos) => updatePartPositions(idx, pos)}
                        totalPicks={part.maxPositions}
                        readonly={fixedPositions}
                        useFungibleToken={useFungibleToken}
                      />
                    </div>
                  </div>
                )}
              </div>
            ))}
          </div>
        )}
      </section>

      {/* Legends Mega only — Booster's Champion film reservation. Unrelated to the
          slot-based Community Film Rules in CommunitySection above; see
          BoostersChampionAssignment.cs's remarks for why they're separate mechanisms. */}
      {selectedSeries?.kindValue === 3 && (
        <section>
          <h2 className={SECTION_HEADING}>Booster&apos;s Champion</h2>
          <p className="text-sm text-sd-ink/60 mb-4 max-w-2xl">
            Reserves a specific film for a specific drafter to play on the Legends
            community&apos;s behalf. They can play it at any board slot they choose —
            nobody else can play that film at all. The film can be left unassigned and
            set later if the title isn&apos;t decided yet.
          </p>

          {boostersChampionAssignments.length > 0 && (
            <div className="space-y-2 mb-4">
              {boostersChampionAssignments.map((a) => (
                <div
                  key={a.drafterPublicId}
                  className="border border-sd-ink/10 rounded-sm p-3 bg-white"
                >
                  <div className="flex items-center gap-3 mb-2">
                    <span className="text-sm font-medium text-sd-ink flex-1">
                      {a.drafterDisplayName}
                    </span>
                    <button
                      type="button"
                      onClick={() => handleRemoveBoostersChampion(a.drafterPublicId)}
                      className="text-sd-ink/30 hover:text-sd-red text-xl leading-none"
                      aria-label={`Remove ${a.drafterDisplayName}`}
                    >
                      ×
                    </button>
                  </div>

                  {a.tmdbId ? (
                    <div className="flex flex-wrap items-center gap-x-2 gap-y-1">
                      <span className="text-sm text-sd-ink font-medium">{a.title}</span>
                      <span className="text-[11px] font-mono text-sd-ink/40">
                        TMDb #{a.tmdbId}
                      </span>
                      <button
                        type="button"
                        onClick={() => handleBoostersChampionFilmCleared(a.drafterPublicId)}
                        className="text-[11px] font-mono text-sd-ink/40 hover:text-sd-red ml-1"
                      >
                        clear film
                      </button>
                    </div>
                  ) : (
                    <MovieSearchPicker
                      accessToken={accessToken}
                      onSelect={(movie) => handleBoostersChampionFilmSelected(a.drafterPublicId, movie)}
                    />
                  )}
                </div>
              ))}
            </div>
          )}

          <DrafterPicker
            accessToken={accessToken}
            excludeIds={new Set(boostersChampionAssignments.map((a) => a.drafterPublicId))}
            onSelect={handleAddBoostersChampion}
          />
        </section>
      )}

      {/* ── Section 3: Hosts ── */}
      <section>
        <h2 className={SECTION_HEADING}>Hosts (Optional)</h2>

        {hosts.length > 0 && !hasPrimaryHost && (
          <p className="mb-3 text-sm text-sd-red font-mono">
            Select a primary host before saving — the draft can&apos;t be started without one.
          </p>
        )}

        {hosts.length > 0 && (
          <div className="mb-4 space-y-2">
            {hosts.map((h) => (
              <div
                key={h.publicId}
                className="flex items-center justify-between gap-3 px-3 py-2 bg-white border border-sd-ink/10 rounded-sm"
              >
                <span className="text-sm text-sd-ink font-medium">{h.displayName}</span>
                <div className="flex items-center gap-3">
                  <label className="flex items-center gap-1.5 text-sm text-sd-ink/70 cursor-pointer">
                    <input
                      type="radio"
                      name={`host-role-${h.publicId}`}
                      checked={h.role === "Primary"}
                      onChange={() => setHostRole(h.publicId, "Primary")}
                      className="accent-sd-red"
                    />
                    Primary
                  </label>
                  <label className="flex items-center gap-1.5 text-sm text-sd-ink/70 cursor-pointer">
                    <input
                      type="radio"
                      name={`host-role-${h.publicId}`}
                      checked={h.role === "CoHost"}
                      onChange={() => setHostRole(h.publicId, "CoHost")}
                      className="accent-sd-red"
                    />
                    Co-Host
                  </label>
                  <button
                    type="button"
                    onClick={() => removeHost(h.publicId)}
                    className="text-sd-ink/40 hover:text-sd-red text-lg leading-none"
                    aria-label={`Remove ${h.displayName}`}
                  >
                    ×
                  </button>
                </div>
              </div>
            ))}
          </div>
        )}

        <div className="border border-sd-ink/10 rounded-sm p-4 bg-white">
          <input
            type="text"
            placeholder="Search hosts…"
            className={`${INPUT} mb-3`}
            value={hostSearch}
            onChange={(e) => setHostSearch(e.target.value)}
          />
          <div className="max-h-40 overflow-y-auto space-y-1">
            {filteredHosts.length === 0 ? (
              <p className="text-sm text-sd-ink/40 font-mono">No hosts found.</p>
            ) : (
              filteredHosts.map((h) => (
                <button
                  key={h.publicId}
                  type="button"
                  onClick={() => addHost(h)}
                  className="w-full text-left px-3 py-1.5 text-sm text-sd-ink hover:bg-sd-ink/5 rounded-sm transition-colors"
                >
                  {h.displayName}
                </button>
              ))
            )}
          </div>
        </div>
      </section>

      {/* ── Section 4: Participants ── */}
      <ParticipantsSection
        accessToken={accessToken}
        selectedDrafterIds={selectedDrafterIds}
        selectedTeamIds={selectedTeamIds}
        onToggleDrafter={toggleDrafter}
        onToggleTeam={toggleTeam}
      />

      {isSpeedDraft && (
        <p
          className={`text-sm font-mono ${speedDraftHasValidRoster && speedDraftPairsFilled ? "text-sd-ink/50" : "text-sd-red"
            }`}
        >
          Speed Drafts need at least 2 individual drafters — no teams. With more than 2, assign
          a pair to each sub-draft below; everyone selected must play
          — currently {selectedDrafterIds.size} drafter
          {selectedDrafterIds.size !== 1 ? "s" : ""}
          {selectedTeamIds.size > 0
            ? ` and ${selectedTeamIds.size} team${selectedTeamIds.size !== 1 ? "s" : ""} selected (remove teams)`
            : " selected"}
          .
        </p>
      )}

      {/* ── Sections 4c–6: Community / Predictions / Category / Campaign ──
          None of these apply to Speed Drafts — no categories, campaigns,
          predictions, or community participants. Skipped entirely rather
          than shown-and-disabled, since nothing in them is relevant. */}
      {!isSpeedDraft && (
        <>
          {/* ── Section 4c: Community (per part) ── */}
          <section>
            <h2 className={SECTION_HEADING}>Community (Optional)</h2>
            <div className="space-y-4">
              {parts.map((part, idx) => (
                <div key={idx}>
                  {parts.length > 1 && (
                    <p className="font-mono text-[11px] tracking-widest text-sd-ink/50 uppercase mb-2">
                      Part {part.partIndex}
                    </p>
                  )}
                  <CommunitySection
                    config={part.communityConfig}
                    onChange={(next) => updatePartCommunityConfig(idx, next)}
                  />
                </div>
              ))}
            </div>
          </section>

          {/* ── Section 4d: Commissioner Predictions (per part) ── */}
          <section>
            <h2 className={SECTION_HEADING}>Commissioner Predictions (Optional)</h2>
            <div className="space-y-4">
              {parts.map((part, idx) => (
                <div key={idx}>
                  {parts.length > 1 && (
                    <p className="font-mono text-[11px] tracking-widest text-sd-ink/50 uppercase mb-2">
                      Part {part.partIndex}
                    </p>
                  )}
                  <PredictionRulesSection
                    config={part.predictionConfig}
                    onChange={(next) => updatePartPredictionConfig(idx, next)}
                    accessToken={accessToken}
                  />
                </div>
              ))}
            </div>
          </section>

          {/* ── Section 5: Category ── */}
          <section>
            <h2 className={SECTION_HEADING}>Category (Optional)</h2>
            <div className="border border-sd-ink/10 rounded-sm p-4 bg-white">
              <div className="max-h-40 overflow-y-auto columns-2 gap-4">
                {categoryList.map((c) => {
                  const checked = selectedCategoryIds.has(c.publicId);
                  return (
                    <label
                      key={c.publicId}
                      className="flex items-center gap-2 mb-1 text-sm text-sd-ink hover:bg-sd-ink/5 rounded-sm px-2 py-1 cursor-pointer break-inside-avoid"
                    >
                      <input
                        type="checkbox"
                        checked={checked}
                        onChange={() => toggleCategory(c.publicId)}
                        className="accent-sd-red"
                      />
                      {c.name}
                    </label>
                  );
                })}
              </div>
              {selectedCategoryIds.size > 0 && (
                <p className="mt-2 text-[11px] font-mono text-sd-ink/50">
                  {selectedCategoryIds.size} categor{selectedCategoryIds.size !== 1 ? "ies" : "y"} selected
                </p>
              )}
            </div>
          </section>

          {/* ── Section 6: Campaign ── */}
          <section>
            <h2 className={SECTION_HEADING}>Campaign (Optional)</h2>
            <div className="max-w-sm">
              <select
                className={SELECT}
                value={campaignId}
                onChange={(e) => setCampaignId(e.target.value)}
              >
                <option value="">— No campaign —</option>
                {campaignList.map((c) => (
                  <option key={c.publicId} value={c.publicId}>
                    {c.name}
                  </option>
                ))}
              </select>
            </div>
          </section>
        </>
      )}

      {/* ── Section 7: Sub-Draft Subjects (SpeedDraft only) ──
          Pre-loaded here, hidden from drafters until each is revealed live —
          the reveal itself happens via the trivia-winner action during the
          draft, not here. This just stages what the host will reveal. */}
      {isSpeedDraft && (
        <section>
          <h2 className={SECTION_HEADING}>
            {needsPairs ? "Sub-Draft Subjects & Drafters" : "Sub-Draft Subjects"}
          </h2>
          <p className="text-[11px] font-mono text-sd-ink/50 mb-4">
            Hidden from drafters until revealed live. Only hosts can see these before air.
          </p>
          <div className="space-y-3">
            {subDraftSubjects.map((subject, idx) => (
              <div
                key={subject.index}
                className="border border-sd-ink/10 rounded-sm p-4 bg-white grid grid-cols-1 sm:grid-cols-[80px_160px_1fr] gap-3 sm:items-end"
              >
                <div className="font-oswald font-bold text-sd-ink pb-2">
                  Subject {subject.index}
                </div>
                <div>
                  <label className={LABEL}>Kind</label>
                  <select
                    className={SELECT}
                    value={subject.subjectKind}
                    onChange={(e) => {
                      const nextKind = parseInt(e.target.value, 10);
                      setSubDraftSubjects((prev) =>
                        prev.map((s, i) =>
                          i === idx
                            ? {
                              ...s,
                              subjectKind: nextKind,
                              // Switching kind invalidates whatever was
                              // resolved/typed before — Actor/Director
                              // and Word aren't interchangeable values.
                              subjectName: "",
                              subjectImdbId: null,
                              subjectPhotoUrl: null,
                            }
                            : s
                        )
                      );
                    }}
                  >
                    {SUBJECT_KIND_OPTIONS.map((o) => (
                      <option key={o.value} value={o.value}>
                        {o.label}
                      </option>
                    ))}
                  </select>
                </div>
                <div>
                  <label className={LABEL}>Subject</label>
                  {PERSON_SUBJECT_KINDS.has(subject.subjectKind) ? (
                    <PersonSubjectPicker
                      accessToken={accessToken}
                      value={subject}
                      onChange={(next) =>
                        setSubDraftSubjects((prev) =>
                          prev.map((s, i) => (i === idx ? { ...s, ...next } : s))
                        )
                      }
                    />
                  ) : (
                    <input
                      type="text"
                      className={INPUT}
                      value={subject.subjectName}
                      onChange={(e) =>
                        setSubDraftSubjects((prev) =>
                          prev.map((s, i) =>
                            i === idx ? { ...s, subjectName: e.target.value } : s
                          )
                        )
                      }
                      placeholder="e.g. Space"
                    />
                  )}
                </div>
                {needsPairs && (
                  <div className="grid grid-cols-1 sm:grid-cols-2 gap-3 sm:col-start-2 sm:col-span-2">
                    {([0, 1] as const).map((slot) => {
                      const selected = subject.drafterPublicIds[slot];
                      const other = subject.drafterPublicIds[slot === 0 ? 1 : 0];
                      return (
                        <div key={slot}>
                          <label className={LABEL}>Drafter {slot === 0 ? "A" : "B"}</label>
                          <select
                            className={SELECT}
                            value={selectedDrafterIds.has(selected) ? selected : ""}
                            onChange={(e) => {
                              const next: [string, string] = [...subject.drafterPublicIds];
                              next[slot] = e.target.value;
                              setSubDraftSubjects((prev) =>
                                prev.map((s, i) =>
                                  i === idx ? { ...s, drafterPublicIds: next } : s
                                )
                              );
                            }}
                          >
                            <option value="">— Select drafter —</option>
                            {[...selectedDrafterIds]
                              .filter((id) => id !== other)
                              .map((id) => (
                                <option key={id} value={id}>
                                  {drafterNames.get(id) ?? id}
                                </option>
                              ))}
                          </select>
                        </div>
                      );
                    })}
                  </div>
                )}
              </div>
            ))}
          </div>
        </section>
      )}

      {partialParticipantMessage && (
        <div className="border border-red-300 bg-red-50 text-red-800 text-sm px-4 py-3 rounded-sm">
          {partialParticipantMessage}
        </div>
      )}

      {error && (
        <div className="border border-red-300 bg-red-50 text-red-800 text-sm px-4 py-3 rounded-sm">
          {error}
        </div>
      )}

      <div className="flex items-center gap-4 pt-2">
        <button
          type="submit"
          disabled={!canSubmit || submitting}
          className={BTN_PRIMARY}
        >
          {submitting ? "Creating…" : "Create Draft"}
        </button>
        <a href="/admin/drafts" className={BTN_SECONDARY}>
          Cancel
        </a>
      </div>
    </form>
  );
}