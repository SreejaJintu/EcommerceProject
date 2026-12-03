import packing from "../../assets/packing.jpg";

export default function CraftsmanshipSection() {
  return (
    <section className="grid bg-[#1c1c1a] text-surface lg:grid-cols-2">
      <img
        src={packing}
        alt="Artisan carefully working on garment craftsmanship"
        className="h-full min-h-[360px] w-full object-cover grayscale"
      />
      <div className="flex flex-col justify-center px-6 py-16 sm:px-12 lg:px-16">
        <p className="mb-4 text-[10px] tracking-[0.2em] text-stone">
          THE THREAD & FORM STANDARD
        </p>
        <h2 className="font-display text-4xl leading-tight sm:text-5xl">
          Guaranteed Quality & Doorstep Care
        </h2>
        <p className="mt-6 text-sm leading-7 text-white/70">
          Every garment from Thread & Form is made with considered details,
          quality fabrics and thoughtful finishing. Discover everyday
          essentials designed to bring comfort, confidence and lasting value.
        </p>
        <a href="#collections" className="mt-8 w-fit border border-white px-7 py-4 text-[10px] tracking-[0.15em] transition hover:bg-white hover:text-primary">
          DISCOVER OUR PROMISE
        </a>
      </div>
    </section>
  );
}
