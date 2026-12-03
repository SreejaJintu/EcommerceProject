const columns = [
  {
    title: "CUSTOMER CARE",
    items: ["Friendly support Monday to Saturday", "CARE@THREADANDFORM.IN", "+91 1800 200 4880"],
  },
  {
    title: "HELP & SERVICES",
    items: ["Track your order", "Returns & exchanges", "Delivery & COD info", "Size & fit guide", "Contact us"],
  },
  {
    title: "ABOUT THREAD & FORM",
    items: ["Contemporary everyday wear and traditional craftsmanship, at sensible prices.", "Read our brand story"],
  },
  {
    title: "PAYMENT & TRUST",
    items: ["Secure payments via UPI, NetBanking, cards and Cash on Delivery.", "Proudly made in India"],
  },
];

export default function Footer() {
  return (
    <footer className="bg-surface-alt px-6 pb-8 pt-16 lg:px-16">
      <div className="grid grid-cols-1 gap-10 border-b border-border pb-14 sm:grid-cols-2 lg:grid-cols-4">
        {columns.map((column) => (
          <div key={column.title}>
            <h3 className="mb-5 font-display text-xl">{column.title}</h3>
            <div className="flex flex-col gap-3 text-xs leading-6 text-secondary">
              {column.items.map((item) => <span key={item}>{item}</span>)}
            </div>
          </div>
        ))}
      </div>

      <div className="flex flex-col justify-between gap-5 pt-7 text-[9px] tracking-[0.12em] text-stone md:flex-row">
        <span>© 2026 THREAD & FORM. ALL RIGHTS RESERVED.</span>
        <div className="flex flex-wrap gap-5">
          <a href="#">PRIVACY POLICY</a>
          <a href="#">TERMS OF USE</a>
          <a href="#">RETURN POLICY</a>
        </div>
      </div>
    </footer>
  );
}
