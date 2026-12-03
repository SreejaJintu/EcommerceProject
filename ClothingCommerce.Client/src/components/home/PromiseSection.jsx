const promises = [
  ["01", "BREATHABLE COTTONS & LINENS", "Natural fabrics chosen for everyday comfort."],
  ["02", "HONEST PRICING", "Thoughtful fashion without unnecessary markups."],
  ["03", "INDIAN FITS", "Designed around real Indian silhouettes."],
  ["04", "DOORSTEP EXCHANGES", "Hassle-free exchanges across India."],
];

export default function PromiseSection() {
  return (
    <section className="border-b border-border bg-[#e9e8e5] px-6 py-16 lg:px-16">
      <div className="mx-auto max-w-6xl">
        <div className="mb-10 text-center">
          <p className="mb-2 text-[10px] uppercase tracking-[0.22em] text-secondary">
            THE THREAD & FORM PROMISE
          </p>
          <h2 className="font-display text-3xl sm:text-4xl">
            Thoughtfully Crafted For Everyday India
          </h2>
        </div>

        <div className="grid grid-cols-1 gap-px border border-border bg-border sm:grid-cols-2 lg:grid-cols-4">
          {promises.map(([number, title, description]) => (
            <div key={number} className="bg-surface px-6 py-8 text-center">
              <span className="font-display text-2xl text-stone">{number}</span>
              <h3 className="mt-4 text-[10px] font-medium tracking-[0.13em]">
                {title}
              </h3>
              <p className="mt-3 text-xs leading-5 text-secondary">{description}</p>
            </div>
          ))}
        </div>
      </div>
    </section>
  );
}
