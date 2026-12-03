import { useState } from "react";

const links = [
  "WOMEN",
  "MEN",
  "KIDS",
  "ETHNIC WEAR",
  "EVERYDAY ESSENTIALS",
  "OFFICE WEAR",
  "FESTIVE",
];

export default function Navbar() {
  const [menuOpen, setMenuOpen] = useState(false);

  return (
    <header className="sticky top-0 z-50 border-b border-border bg-surface/95">
      <div className="mx-auto flex min-h-[76px] items-center justify-between px-6 lg:px-16">
        <button
          className="text-2xl xl:hidden"
          onClick={() => setMenuOpen(!menuOpen)}
          aria-label="Toggle navigation"
        >
          ☰
        </button>

        <a href="/" className="font-display text-xl tracking-tight sm:text-2xl">
          THREAD & FORM
        </a>

        <nav className="hidden items-center gap-5 xl:flex">
          {links.map((link) => (
            <a
              key={link}
              href="#collections"
              className="border-b border-transparent py-2 text-[10px] font-medium tracking-[0.13em] transition hover:border-primary"
            >
              {link}
            </a>
          ))}
        </nav>

        <div className="flex items-center gap-4 text-lg">
          <button aria-label="Search">⌕</button>
          <button aria-label="Wishlist">♡</button>
          <button aria-label="Shopping bag">♧</button>
          <button aria-label="Account" className="hidden sm:block">♙</button>
        </div>
      </div>

      {menuOpen && (
        <nav className="flex flex-col border-t border-border bg-surface px-6 py-4 xl:hidden">
          {links.map((link) => (
            <a
              key={link}
              href="#collections"
              onClick={() => setMenuOpen(false)}
              className="border-b border-border py-3 text-xs tracking-widest"
            >
              {link}
            </a>
          ))}
        </nav>
      )}
    </header>
  );
}
