function ProductCard({ product }) {
  return (
    <article className="group min-w-0">
      <div className="relative overflow-hidden bg-surface-alt">
        <img
          src={product.image}
          alt={product.name}
          className="aspect-[3/4] w-full object-cover transition duration-700 group-hover:scale-[1.04]"
        />
        <span className="absolute left-2 top-2 bg-primary px-2 py-1 text-[9px] tracking-wider text-white">
          {product.label}
        </span>
        <button
          className="absolute right-2 top-2 flex h-8 w-8 items-center justify-center bg-surface text-lg"
          aria-label="Add to wishlist"
        >
          ♡
        </button>
      </div>

      <div className="pt-3">
        <p className="text-[9px] uppercase tracking-[0.14em] text-stone">
          {product.category}
        </p>
        <h3 className="mt-1 text-sm leading-5">{product.name}</h3>
        <div className="mt-2 flex flex-wrap items-baseline gap-2 text-sm">
          <span>₹{product.price.toLocaleString("en-IN")}</span>
          <span className="text-xs text-stone line-through">
            ₹{product.oldPrice.toLocaleString("en-IN")}
          </span>
        </div>
        <button className="mt-3 w-full bg-primary py-3 text-[10px] tracking-[0.16em] text-white transition hover:bg-stone">
          QUICK ADD
        </button>
      </div>
    </article>
  );
}

export default function ProductSection({ title, subtitle, products, id }) {
  return (
    <section id={id} className="border-y border-border bg-surface-alt px-6 py-20 lg:px-16 lg:py-24">
      <div className="mb-10 flex flex-wrap items-end justify-between gap-4">
        <div>
          <p className="mb-2 text-[10px] uppercase tracking-[0.2em] text-stone">
            {subtitle}
          </p>
          <h2 className="font-display text-4xl sm:text-5xl">{title}</h2>
        </div>
        <a href="#collections" className="border-b border-primary pb-1 text-[10px] tracking-[0.15em]">
          VIEW ALL
        </a>
      </div>

      <div className="grid grid-cols-2 gap-x-4 gap-y-10 md:grid-cols-4 md:gap-6">
        {products.map((product) => (
          <ProductCard key={product.id} product={product} />
        ))}
      </div>
    </section>
  );
}
