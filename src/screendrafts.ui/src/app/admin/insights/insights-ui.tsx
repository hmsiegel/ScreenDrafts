// app/admin/insights/insights-ui.tsx
import type { ReactNode } from "react";

const numberFormat = new Intl.NumberFormat("en-US");

export function formatNumber(value: number): string {
  return numberFormat.format(Math.round(value));
}

// "2026-12-13" -> "Dec 13". Parsed as UTC so the label never shifts a day.
export function formatDay(date: string): string {
  return new Date(`${date}T00:00:00Z`).toLocaleDateString("en-US", {
    month: "short",
    day: "numeric",
    timeZone: "UTC",
  });
}

const CATEGORY_LABELS: Record<string, string> = {
  LikelyHuman: "Likely human",
  Search: "Search engine",
  SeoScraper: "SEO tool",
  AiScraper: "AI crawler",
  LinkPreview: "Link preview",
  OtherBot: "Other bot",
  Suspected: "Suspected bot",
};

export function categoryLabel(category: string): string {
  return CATEGORY_LABELS[category] ?? category;
}

export function SectionError({ message }: { message: string }) {
  return (
    <p className="font-mono text-[12px] text-sd-red border border-sd-red/30 bg-sd-red/5 px-4 py-3">
      {message}
    </p>
  );
}

export function Card({ title, note, children }: { title: string; note?: string; children: ReactNode }) {
  return (
    <section className="bg-white border border-sd-ink/10">
      <div className="flex items-center gap-3 px-4 sm:px-6 py-4 border-b border-sd-ink/10 bg-sd-ink">
        <div className="w-1 h-5 bg-sd-red shrink-0" />
        <h2 className="font-oswald font-bold text-[16px] tracking-wide uppercase text-white">{title}</h2>
      </div>
      <div className="p-4 sm:p-6">
        {note && <p className="font-serif italic text-[14px] text-sd-ink/70 mb-4 max-w-2xl">{note}</p>}
        {children}
      </div>
    </section>
  );
}

export function StatTile({ label, value, hint }: { label: string; value: string; hint?: string }) {
  return (
    <div className="bg-white border border-sd-ink/10 px-4 py-4">
      <p className="font-mono text-[11px] tracking-widest uppercase text-sd-ink/50">{label}</p>
      <p className="font-oswald font-bold text-[32px] leading-none text-sd-ink mt-2">{value}</p>
      {hint && <p className="font-mono text-[11px] text-sd-ink/50 mt-2">{hint}</p>}
    </div>
  );
}

interface BarSegment {
  value: number;
  className: string;
  name: string;
}

export interface BarColumn {
  label: string;
  segments: BarSegment[];
}

// Stacked daily columns drawn with plain divs. Each column carries its numbers in a tooltip
// and in the aria-label, so the data is readable without the picture.
export function DailyBars({ title, columns, legend }: {
  title: string;
  columns: BarColumn[];
  legend: { className: string; name: string }[];
}) {
  const totals = columns.map((c) => c.segments.reduce((sum, s) => sum + s.value, 0));
  const max = Math.max(1, ...totals);
  const summary = columns
    .map((c) => `${c.label}: ${c.segments.map((s) => `${formatNumber(s.value)} ${s.name}`).join(", ")}`)
    .join("; ");

  return (
    <figure className="m-0">
      <figcaption className="font-mono text-[11px] tracking-widest uppercase text-sd-ink/50 mb-3">
        {title}
      </figcaption>
      <div role="img" aria-label={`${title}. ${summary}`} className="flex items-end gap-1 h-40">
        {columns.map((column, index) => (
          <div
            key={column.label}
            className="flex-1 min-w-0 h-full flex flex-col justify-end"
            title={`${column.label}: ${column.segments.map((s) => `${formatNumber(s.value)} ${s.name}`).join(" · ")}`}
          >
            <div className="flex flex-col-reverse" style={{ height: `${(totals[index] / max) * 100}%` }}>
              {column.segments.map((segment) => (
                <div
                  key={segment.name}
                  className={segment.className}
                  style={{ height: totals[index] === 0 ? 0 : `${(segment.value / totals[index]) * 100}%` }}
                />
              ))}
            </div>
          </div>
        ))}
      </div>
      <div className="flex justify-between font-mono text-[10px] text-sd-ink/50 mt-2">
        <span>{columns[0]?.label}</span>
        <span>{columns[columns.length - 1]?.label}</span>
      </div>
      <ul className="flex flex-wrap gap-x-4 gap-y-1 mt-3 list-none p-0 m-0">
        {legend.map((item) => (
          <li key={item.name} className="flex items-center gap-2 font-mono text-[11px] text-sd-ink/70">
            <span className={`inline-block w-3 h-3 ${item.className}`} />
            {item.name}
          </li>
        ))}
      </ul>
      <p className="font-mono text-[11px] text-sd-ink/50 mt-2">Peak day: {formatNumber(max)}</p>
    </figure>
  );
}

// A horizontal bar with its label and value on one line.
export function BarRow({ label, value, max, valueLabel }: {
  label: string;
  value: number;
  max: number;
  valueLabel?: string;
}) {
  return (
    <div className="py-1.5">
      <div className="flex justify-between gap-4 font-mono text-[12px] text-sd-ink">
        <span className="truncate" title={label}>{label}</span>
        <span className="shrink-0">{valueLabel ?? formatNumber(value)}</span>
      </div>
      <div className="h-1.5 bg-sd-ink/10 mt-1">
        <div className="h-full bg-sd-ink" style={{ width: `${Math.min(100, (value / Math.max(1, max)) * 100)}%` }} />
      </div>
    </div>
  );
}

export function Table({ head, children }: { head: string[]; children: ReactNode }) {
  return (
    <div className="overflow-x-auto">
      <table className="w-full text-left border-collapse">
        <thead>
          <tr className="border-b border-sd-ink/20">
            {head.map((h, i) => (
              <th
                key={h}
                className={`font-mono text-[11px] tracking-widest uppercase text-sd-ink/50 font-normal py-2 pr-4 ${i === 0 ? "" : "text-right"}`}
              >
                {h}
              </th>
            ))}
          </tr>
        </thead>
        <tbody>{children}</tbody>
      </table>
    </div>
  );
}

export function Cell({ children, first = false, title }: { children: ReactNode; first?: boolean; title?: string }) {
  return (
    <td
      title={title}
      className={`font-mono text-[12px] text-sd-ink py-2 pr-4 border-b border-sd-ink/10 ${first ? "max-w-[420px] truncate" : "text-right whitespace-nowrap"}`}
    >
      {children}
    </td>
  );
}

export function Empty({ children }: { children: ReactNode }) {
  return <p className="font-mono text-[12px] text-sd-ink/50">{children}</p>;
}
