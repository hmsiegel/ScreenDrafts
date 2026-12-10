// app/admin/drafts/[draftId]/edit/phantom-drafters-section.tsx
"use client";

interface PhantomDrafter {
  publicId: string;
  displayName: string;
}

interface Props {
  /** Drafters already saved on this part (not pending adds, not being removed). */
  drafters: PhantomDrafter[];
  /** Current selection, including unsaved changes. */
  phantomIds: Set<string>;
  /** What the server has. A saved phantom cannot be cleared once the part starts. */
  originalPhantomIds: Set<string>;
  partStarted: boolean;
  onToggle: (publicId: string) => void;
}

const SECTION_HEADING =
  "font-oswald font-bold text-[18px] tracking-wide uppercase text-sd-ink mb-4 pb-2 border-b border-sd-ink/10";

export function PhantomDraftersSection({
  drafters,
  phantomIds,
  originalPhantomIds,
  partStarted,
  onToggle,
}: Props) {
  if (drafters.length === 0) return null;

  return (
    <div>
      <p className={SECTION_HEADING}>Phantom Drafters</p>
      <p className="text-[11px] font-mono text-sd-ink/50 mb-3">
        A phantom cancelled at the last minute and only gave a pick. They get no starting veto and
        no appearance. A veto rolling in carries through. Add the pick as a Phantom rule under
        Community. Newly added drafters can be marked after saving.
      </p>

      <div className="space-y-2">
        {drafters.map((d) => {
          const locked = partStarted && originalPhantomIds.has(d.publicId);

          return (
            <label
              key={d.publicId}
              className={`flex items-center gap-2 text-sm text-sd-ink ${
                locked ? "opacity-60 cursor-not-allowed" : "cursor-pointer"
              }`}
            >
              <input
                type="checkbox"
                checked={phantomIds.has(d.publicId)}
                disabled={locked}
                onChange={() => onToggle(d.publicId)}
                className="accent-sd-red"
              />
              <span>{d.displayName}</span>
              {locked && (
                <span className="text-[11px] font-mono text-sd-ink/40">
                  can&apos;t be cleared after the part starts
                </span>
              )}
            </label>
          );
        })}
      </div>
    </div>
  );
}
