import heroImage from "../../assets/HeroImage.png";

export default function HeroSection() {
  return (
    <section className="relative flex min-h-[320px] items-end overflow-hidden bg-[#777064] sm:min-h-0 sm:aspect-[1671/941]">
      <img
        src={heroImage}
        alt="Family wearing contemporary Indian everyday fashion"
        className="absolute inset-0 h-full w-full object-contain object-top"
      />

      <div className="absolute inset-0 bg-gradient-to-t from-black/75 via-black/20 to-black/5" />

      <div className="relative z-10 w-full px-6 pb-16 pt-40 text-white sm:px-12 lg:px-16 lg:pb-24">
       

   

      

        <div className="mt-8 flex flex-wrap gap-3">
          {["SHOP WOMEN", "SHOP MEN", "SHOP KIDS"].map((item) => (
            <a
              key={item}
              href="#collections"
              className="border border-white px-6 py-3 text-[10px] tracking-[0.16em] transition hover:bg-white hover:text-primary"
            >
              {item}
            </a>
          ))}
        </div>
      </div>
    </section>
  );
}
