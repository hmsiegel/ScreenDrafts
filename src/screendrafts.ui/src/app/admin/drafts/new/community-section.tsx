"use client";
// app/admin/drafts/new/community-section.tsx

import { useState, useRef, useCallback } from "react";
import { env } from "@/lib/env";

// ── Types ────────────────────────────────────────────────────────────────────

export type CommunityFilmRuleKind =
  | "BoostersVeto"
  | "BoostersPick"
  | "PhantomTopN"
  | "PhantomExactSlot";

/** Values match the backend CommunityFilmRuleKind smart enum. */
export const RULE_KIND_VALUE: Record<CommunityFilmRuleKind, number> = {
  BoostersVeto: 0,
  BoostersPick: 1,
  PhantomTopN: 2,
  PhantomExactSlot: 3,
};

export function ruleKindFromName(name: string | null | undefined): CommunityFilmRuleKind {
  switch (name) {
    case "BoostersPick":
      return "BoostersPick";
    case "PhantomTopN":
      return "PhantomTopN";
    case "PhantomExactSlot":
      return "PhantomExactSlot";
    default:
      return "BoostersVeto";
  }
}

function isPhantomKind(kind: CommunityFilmRuleKind): boolean {
  return kind === "PhantomTopN" || kind === "PhantomExactSlot";
}

export interface CommunityFilmRuleState {
  /** Client-only stable identity for list rendering */
  localId: string;
  /** Set once persisted; null for pending rules */
  publicId: string | null;
  ruleKind: CommunityFilmRuleKind;
  /** Required for every kind except "BoostersVeto". For PhantomTopN it is N. */
  targetSlot: number | null;
  tmdbId: number | null;
  title: string | null;
  status: "persisted" | "pending" | "removing";
}

export interface CommunityConfig {
  /** Community participant on the part. Phantom rules do not need it. */
  enabled: boolean;
  maxCommunityPicks: number;
  maxCommunityVetoes: number;
  filmRules: CommunityFilmRuleState[];
}

export function defaultCommunityConfig(): CommunityConfig {
  return {
    enabled: false,
    maxCommunityPicks: 0,
    maxCommunityVetoes: 0,
    filmRules: [],
  };
}

// ── Media search ─────────────────────────────────────────────────────────────

interface MediaSearchResult {
  tmdbId: number;
  title: string;
  year: string | null;
}

async function searchMedia(query: string): Promise<MediaSearchResult[]> {
  if (!query.trim()) return [];
  try {
    const url = new URL(`${env.apiUrl}/media/search`);
    url.searchParams.set("query", query);
    url.searchParams.set("pageSize", "10");
    const res = await fetch(url.toString(), { cache: "no-store" });
    if (!res.ok) return [];
    const data = (await res.json()) as {
      results?: { items?: { tmdbId?: number | null; title?: string; year?: string | null }[] };
    };
    return (data.results?.items ?? [])
      .filter((r) => r.tmdbId != null)
      .map((r) => ({ tmdbId: r.tmdbId!, title: r.title ?? "", year: r.year ?? null }));
  } catch {
    return [];
  }
}

// ── Styles ───────────────────────────────────────────────────────────────────

const LABEL = "block text-[11px] font-mono tracking-widest text-sd-ink/60 uppercase mb-1";
const INPUT =
  "border border-sd-ink/20 bg-sd-paper px-3 py-2 text-sd-ink font-sans text-sm focus:outline-hidden focus:ring-2 focus:ring-sd-blue rounded-sm w-full";
const ADD_BUTTON =
  "border border-sd-ink/20 text-sd-ink/70 font-mono text-[11px] tracking-wide uppercase px-3 py-1.5 hover:bg-sd-ink/5 rounded-sm transition-colors";

// ── Film rules panel (one per rule family) ───────────────────────────────────

interface RuleKindOption {
  kind: CommunityFilmRuleKind;
  label: string;
  hint: string;
  defaultSlot: number | null;
}

const BOOSTERS_KINDS: RuleKindOption[] = [
  { kind: "BoostersVeto", label: "Boosters Veto", hint: "veto fires if played at all", defaultSlot: null },
  { kind: "BoostersPick", label: "Boosters Pick", hint: "veto fires if not at target slot", defaultSlot: 1 },
];

const PHANTOM_KINDS: RuleKindOption[] = [
  { kind: "PhantomTopN", label: "Phantom — Top N", hint: "vetoed once if not played in the top N", defaultSlot: 4 },
  { kind: "PhantomExactSlot", label: "Phantom — Exact Slot", hint: "vetoed unless played at the slot", defaultSlot: 1 },
];

interface PanelProps {
  title: string;
  intro: string;
  kinds: RuleKindOption[];
  addLabels: Record<string, string>;
  /** Rules of this family, not marked for removal. */
  rules: CommunityFilmRuleState[];
  onAdd: (kind: CommunityFilmRuleKind) => void;
  onUpdate: (localId: string, patch: Partial<CommunityFilmRuleState>) => void;
  onRemove: (localId: string) => void;
}

function FilmRulesPanel({ title, intro, kinds, addLabels, rules, onAdd, onUpdate, onRemove }: PanelProps) {
  const [filmSearch, setFilmSearch] = useState("");
  const [filmResults, setFilmResults] = useState<MediaSearchResult[]>([]);
  const [filmSearchLoading, setFilmSearchLoading] = useState(false);
  const debounceRef = useRef<ReturnType<typeof setTimeout> | null>(null);

  const runSearch = useCallback(async (q: string) => {
    setFilmSearchLoading(true);
    try {
      setFilmResults(await searchMedia(q));
    } finally {
      setFilmSearchLoading(false);
    }
  }, []);

  function handleFilmSearchChange(value: string) {
    setFilmSearch(value);
    if (debounceRef.current) clearTimeout(debounceRef.current);
    if (!value.trim()) { setFilmResults([]); return; }
    debounceRef.current = setTimeout(() => runSearch(value), 300);
  }

  const unassigned = rules.filter((r) => !r.tmdbId);

  return (
    <div className="border border-sd-ink/10 rounded-sm p-4 bg-white">
      <p className={`${LABEL} mb-3`}>{title}</p>
      <p className="text-[11px] font-mono text-sd-ink/50 mb-4">{intro}</p>

      {/* Existing rules */}
      {rules.length > 0 && (
        <div className="space-y-3 mb-4">
          {rules.map((rule) => (
            <div
              key={rule.localId}
              className="border border-sd-ink/10 rounded-sm p-3 bg-sd-paper space-y-3"
            >
              {/* Rule kind */}
              <div className="flex items-start gap-4 flex-wrap">
                {kinds.map((opt) => (
                  <label key={opt.kind} className="flex items-center gap-1.5 text-sm text-sd-ink cursor-pointer">
                    <input
                      type="radio"
                      name={`rule-kind-${rule.publicId ?? rule.localId}`}
                      checked={rule.ruleKind === opt.kind}
                      onChange={() =>
                        onUpdate(rule.localId, {
                          ruleKind: opt.kind,
                          targetSlot: opt.defaultSlot === null ? null : rule.targetSlot ?? opt.defaultSlot,
                        })
                      }
                      className="accent-sd-red"
                    />
                    <span>
                      <strong className="font-medium">{opt.label}</strong>
                      <span className="text-sd-ink/50 text-[11px] ml-1.5">— {opt.hint}</span>
                    </span>
                  </label>
                ))}
              </div>

              {/* Target slot (every kind except BoostersVeto) */}
              {rule.ruleKind !== "BoostersVeto" && (
                <div className="max-w-[120px]">
                  <label className={LABEL}>
                    {rule.ruleKind === "PhantomTopN" ? "Top N" : "Target Slot #"}
                  </label>
                  <input
                    type="number"
                    min={1}
                    className={INPUT}
                    value={rule.targetSlot ?? ""}
                    placeholder="e.g. 1"
                    onChange={(e) => {
                      const v = parseInt(e.target.value, 10);
                      onUpdate(rule.localId, { targetSlot: isNaN(v) ? null : Math.max(1, v) });
                    }}
                  />
                </div>
              )}

              {/* Assigned film */}
              <div className="flex flex-wrap items-center gap-3">
                {rule.tmdbId ? (
                  <div className="flex flex-wrap items-center gap-x-2 gap-y-1 flex-1 min-w-0">
                    <span className="text-sm text-sd-ink font-medium">{rule.title}</span>
                    <span className="text-[11px] font-mono text-sd-ink/40">TMDb #{rule.tmdbId}</span>
                    <button
                      type="button"
                      onClick={() => onUpdate(rule.localId, { tmdbId: null, title: null })}
                      className="text-[11px] font-mono text-sd-ink/40 hover:text-sd-red ml-1"
                    >
                      clear film
                    </button>
                  </div>
                ) : (
                  <span className="text-[11px] font-mono text-sd-ink/40 italic flex-1">
                    No film assigned yet — search below to assign
                  </span>
                )}
                <button
                  type="button"
                  onClick={() => onRemove(rule.localId)}
                  className="text-sd-ink/40 hover:text-sd-red text-lg leading-none ml-auto"
                  aria-label="Remove rule"
                >
                  ×
                </button>
              </div>

              {rule.status === "persisted" && (
                <p className="text-[10px] font-mono text-sd-ink/30">saved</p>
              )}
            </div>
          ))}
        </div>
      )}

      {/* Add new rule (blank) */}
      <div className="flex flex-wrap gap-2 mb-4">
        {kinds.map((opt) => (
          <button key={opt.kind} type="button" onClick={() => onAdd(opt.kind)} className={ADD_BUTTON}>
            {addLabels[opt.kind]}
          </button>
        ))}
      </div>

      {/* Film search — assigns to any unassigned rule in this panel */}
      {unassigned.length > 0 && (
        <div>
          <p className={`${LABEL} mb-2`}>Assign Film to Rule</p>
          <input
            type="text"
            placeholder="Search films…"
            className={`${INPUT} mb-2`}
            value={filmSearch}
            onChange={(e) => handleFilmSearchChange(e.target.value)}
          />
          {filmSearchLoading && <p className="text-sm text-sd-ink/40 font-mono px-1">Searching…</p>}
          {!filmSearchLoading && filmResults.length > 0 && (
            <div className="border border-sd-ink/10 rounded-sm overflow-hidden">
              {filmResults.map((film) => (
                <div
                  key={film.tmdbId}
                  className="flex flex-wrap items-center justify-between gap-2 px-3 py-2 text-sm text-sd-ink hover:bg-sd-ink/5 border-b border-sd-ink/5 last:border-0"
                >
                  <span>
                    {film.title}
                    {film.year && (
                      <span className="text-sd-ink/50 ml-1.5 text-[11px] font-mono">({film.year})</span>
                    )}
                  </span>
                  <div className="flex flex-wrap gap-1.5 sm:ml-4 shrink-0">
                    {unassigned.map((rule) => (
                      <button
                        key={rule.localId}
                        type="button"
                        onClick={() => {
                          onUpdate(rule.localId, { tmdbId: film.tmdbId, title: film.title });
                          setFilmSearch("");
                          setFilmResults([]);
                        }}
                        className="text-[11px] font-mono border border-sd-ink/20 px-2 py-1.5 sm:py-0.5 rounded-sm hover:bg-sd-ink/5 text-sd-ink/70"
                      >
                        {unassigned.length > 1 ? `Assign to Rule ${rules.indexOf(rule) + 1}` : "Assign"}
                      </button>
                    ))}
                  </div>
                </div>
              ))}
            </div>
          )}
        </div>
      )}
    </div>
  );
}

// ── Component ─────────────────────────────────────────────────────────────────

interface Props {
  config: CommunityConfig;
  onChange: (next: CommunityConfig) => void;
  /**
   * Show the phantom rules panel. Pass true when the part has a phantom drafter.
   * The panel also shows whenever the part already has a phantom rule.
   */
  showPhantomRules?: boolean;
}

export function CommunitySection({ config, onChange, showPhantomRules = false }: Props) {
  function set(patch: Partial<CommunityConfig>) {
    onChange({ ...config, ...patch });
  }

  function setRules(rules: CommunityFilmRuleState[]) {
    set({ filmRules: rules });
  }

  function addRule(ruleKind: CommunityFilmRuleKind) {
    const defaultSlot =
      ruleKind === "PhantomTopN" ? 4 : ruleKind === "BoostersVeto" ? null : 1;
    const newRule: CommunityFilmRuleState = {
      localId: crypto.randomUUID(),
      publicId: null,
      ruleKind,
      targetSlot: defaultSlot,
      tmdbId: null,
      title: null,
      status: "pending",
    };
    setRules([...config.filmRules.filter((r) => r.status !== "removing"), newRule]);
  }

  function updateRule(localId: string, patch: Partial<CommunityFilmRuleState>) {
    setRules(config.filmRules.map((r) => (r.localId === localId ? { ...r, ...patch } : r)));
  }

  function removeRule(localId: string) {
    setRules(
      config.filmRules.flatMap((r) => {
        if (r.localId !== localId) return [r];
        // Pending rules are discarded entirely; persisted rules are marked for removal
        return r.status === "pending" ? [] : [{ ...r, status: "removing" as const }];
      })
    );
  }

  const visibleRules = config.filmRules.filter((r) => r.status !== "removing");
  const boostersRules = visibleRules.filter((r) => !isPhantomKind(r.ruleKind));
  const phantomRules = visibleRules.filter((r) => isPhantomKind(r.ruleKind));
  const phantomPanelVisible = showPhantomRules || phantomRules.length > 0;

  return (
    <div className="space-y-5">
      <div>
        {/* Toggle */}
        <label className="flex items-center gap-2.5 cursor-pointer select-none group w-fit">
          <input
            type="checkbox"
            checked={config.enabled}
            onChange={(e) => set({ enabled: e.target.checked })}
            className="accent-sd-red w-4 h-4"
          />
          <span className="font-mono text-[11px] tracking-widest uppercase text-sd-ink/70 group-hover:text-sd-ink transition-colors">
            Community Participation (Patreon / Boosters)
          </span>
        </label>

        {config.enabled && (
          <div className="mt-4 space-y-5">
            {/* ── Limits ── */}
            <div className="border border-sd-ink/10 rounded-sm p-4 bg-white">
              <p className={`${LABEL} mb-3`}>Limits</p>
              <div className="grid grid-cols-2 gap-4 max-w-xs">
                <div>
                  <label className={LABEL}>Max Picks</label>
                  <input
                    type="number"
                    min={0}
                    className={INPUT}
                    value={config.maxCommunityPicks}
                    onChange={(e) =>
                      set({ maxCommunityPicks: Math.max(0, parseInt(e.target.value, 10) || 0) })
                    }
                  />
                </div>
                <div>
                  <label className={LABEL}>Max Vetoes</label>
                  <input
                    type="number"
                    min={0}
                    className={INPUT}
                    value={config.maxCommunityVetoes}
                    onChange={(e) =>
                      set({ maxCommunityVetoes: Math.max(0, parseInt(e.target.value, 10) || 0) })
                    }
                  />
                </div>
              </div>
            </div>

            {/* ── Boosters film rules ── */}
            <FilmRulesPanel
              title="Film Rules (Optional)"
              intro="Set the rule first, then assign a film once the community has voted."
              kinds={BOOSTERS_KINDS}
              addLabels={{ BoostersVeto: "+ Boosters Veto Rule", BoostersPick: "+ Boosters Pick Rule" }}
              rules={boostersRules}
              onAdd={addRule}
              onUpdate={updateRule}
              onRemove={removeRule}
            />
          </div>
        )}
      </div>

      {/* ── Phantom film rules: independent of the community toggle ── */}
      {phantomPanelVisible && (
        <FilmRulesPanel
          title="Phantom Pick Rules"
          intro="The phantom drafter's pick is vetoed automatically if it lands outside the rule. The phantom's own veto is not spent."
          kinds={PHANTOM_KINDS}
          addLabels={{
            PhantomTopN: "+ Phantom Rule (Top N)",
            PhantomExactSlot: "+ Phantom Rule (Exact Slot)",
          }}
          rules={phantomRules}
          onAdd={addRule}
          onUpdate={updateRule}
          onRemove={removeRule}
        />
      )}
    </div>
  );
}
