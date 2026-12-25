// app/admin/register-drafter-card.tsx
"use client";

import { useState, type FormEvent } from "react";
import type { RegisterDrafterResponse } from "@/lib/dto";

interface RegisterDrafterCardProps {
  accessToken: string | undefined;
  apiBase: string;
}

type Status = { type: "success" | "error"; message: string };

const INPUT_CLASS =
  "border border-sd-ink/20 bg-sd-paper px-3 py-2 text-sd-ink text-sm focus:outline-hidden focus:ring-2 focus:ring-sd-blue rounded-sm w-full";
const LABEL_CLASS = "block font-mono text-[10px] tracking-widest text-sd-ink/50 uppercase mb-1";

export default function RegisterDrafterCard({ accessToken, apiBase }: RegisterDrafterCardProps) {
  const [firstName, setFirstName] = useState("");
  const [middleName, setMiddleName] = useState("");
  const [lastName, setLastName] = useState("");
  const [saving, setSaving] = useState(false);
  const [status, setStatus] = useState<Status | null>(null);

  const canSubmit = firstName.trim() !== "" && lastName.trim() !== "" && !saving;

  async function submit(e: FormEvent) {
    e.preventDefault();
    if (!canSubmit) return;
    setSaving(true);
    setStatus(null);
    try {
      const res = await fetch(`${apiBase}/users/register/drafter`, {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
          ...(accessToken ? { Authorization: `Bearer ${accessToken}` } : {}),
        },
        body: JSON.stringify({
          firstName: firstName.trim(),
          middleName: middleName.trim() || undefined,
          lastName: lastName.trim(),
        }),
      });
      if (!res.ok) {
        const problem = (await res.json().catch(() => null)) as { detail?: string } | null;
        throw new Error(problem?.detail ?? `Request failed (${res.status}).`);
      }
      const created = (await res.json()) as RegisterDrafterResponse;
      setStatus({
        type: "success",
        message: `Added ${firstName.trim()} ${lastName.trim()} (${created.email}). The drafter profile appears within a minute.`,
      });
      setFirstName("");
      setMiddleName("");
      setLastName("");
    } catch (err) {
      setStatus({
        type: "error",
        message: err instanceof Error ? err.message : "Failed to add drafter.",
      });
    } finally {
      setSaving(false);
    }
  }

  return (
    <form onSubmit={submit} className="space-y-4">
      <p className="text-[13px] text-sd-ink/70">
        For someone new to the site. Creates their account with a placeholder email and makes them a
        drafter. Send them a claim link later from Email Migration.
      </p>
      <div className="grid gap-4 sm:grid-cols-3">
        <label>
          <span className={LABEL_CLASS}>First Name</span>
          <input
            value={firstName}
            onChange={(e) => setFirstName(e.target.value)}
            maxLength={50}
            autoComplete="off"
            required
            className={INPUT_CLASS}
          />
        </label>
        <label>
          <span className={LABEL_CLASS}>Middle (optional)</span>
          <input
            value={middleName}
            onChange={(e) => setMiddleName(e.target.value)}
            maxLength={50}
            autoComplete="off"
            className={INPUT_CLASS}
          />
        </label>
        <label>
          <span className={LABEL_CLASS}>Last Name</span>
          <input
            value={lastName}
            onChange={(e) => setLastName(e.target.value)}
            maxLength={50}
            autoComplete="off"
            required
            className={INPUT_CLASS}
          />
        </label>
      </div>
      <button
        type="submit"
        disabled={!canSubmit}
        className="w-full sm:w-auto min-h-11 sm:min-h-0 bg-sd-red text-white font-oswald tracking-wide uppercase px-4 py-2 hover:bg-sd-red/90 disabled:opacity-50 transition-colors"
      >
        {saving ? "ADDING…" : "ADD DRAFTER"}
      </button>
      {status && (
        <p
          role="status"
          className={`text-[13px] ${status.type === "success" ? "text-green-700" : "text-sd-red"}`}
        >
          {status.message}
        </p>
      )}
    </form>
  );
}
