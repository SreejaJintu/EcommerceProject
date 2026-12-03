
import image from "../../assets/contemperory.jpg";


export default function FeaturedCollection() {
  return (
    <section className="grid grid-cols-1 gap-10 px-6 py-20 lg:grid-cols-2 lg:items-center lg:gap-16 lg:px-16 lg:py-24">
      <img
        src={image}
        alt="Contemporary Indian fashion editorial look"
        className="aspect-[2/3] w-full object-cover"
      />

      <div className="max-w-xl">
        <p className="mb-4 text-[10px] uppercase tracking-[0.2em] text-stone">
          THE EVERYDAY EDIT
        </p>
        <h2 className="font-display text-4xl leading-tight sm:text-5xl">
          The Contemporary Kurta & Easy Trousers
        </h2>
        <p className="mt-6 text-sm leading-7 text-secondary">
          A considered pairing for days that move effortlessly from one
          moment to the next. Comfortable fabrics, thoughtful details and
          timeless silhouettes made for everyday India.
        </p>

        <div className="mt-8 grid grid-cols-2 gap-6 border-y border-border py-5">
          <div>
            <p className="text-[10px] tracking-widest text-stone">STARTING AT</p>
            <p className="mt-2 text-xl">₹799</p>
          </div>
          <div>
            <p className="text-[10px] tracking-widest text-stone">THE EDIT</p>
            <p className="mt-2 text-xl">Everyday comfort</p>
          </div>
        </div>

        <a href="#collections" className="mt-8 inline-block bg-primary px-8 py-4 text-[10px] tracking-[0.16em] text-white hover:bg-stone">
          SHOP THE EDIT
        </a>
      </div>
    </section>
  );
}
