import ethnicWomenImage from "../../assets/ethnic/ethnicWomen.jpg";
import ethnicMenImage from "../../assets/ethnic/ethnicMen.jpg";
import kidEthnicImage from "../../assets/ethnic/kidEthnic.webp";

const departments = [
  {
    title: "Women’s Everyday & Ethnic",
    description: "Effortless everyday wear and timeless ethnic styles.",
    image: ethnicWomenImage,
  },
  {
    title: "Men’s festive & tradition",
    description: "Versatile pieces made for workdays and weekends.",
    image: ethnicMenImage,
  },
  {
    title: "Kids & Family Festive",
    description: "Comfortable little looks for every celebration.",
    image: kidEthnicImage,
  },
];

export default function DepartmentSection() {
  return (
    <section className="px-6 py-20 lg:px-16 lg:py-24">
      <div className="mb-10">
        <p className="mb-2 text-[10px] uppercase tracking-[0.2em] text-stone">
          EXPLORE OUR WORLD
        </p>
        <h2 className="font-display font-medium text-4xl sm:text-5xl">
          Shop by Department
        </h2>
      </div>

      <div className="grid grid-cols-1 gap-6 md:grid-cols-3">
        {departments.map((department) => (
          <a href="#collections" key={department.title} className="group">
            <div className="overflow-hidden bg-surface-alt">
              <img
                src={department.image}
                alt={department.title}
                className="aspect-[4/5] w-full object-cover transition duration-700 group-hover:scale-[1.03]"
              />
            </div>
            <h3 className="mt-4 font-body text-2xl">
              {department.title}
            </h3>
            <p className="mt-1 text-sm text-secondary">
              {department.description}
            </p>
            <span className="mt-3 inline-block border-b border-primary pb-1 text-[10px] tracking-[0.15em]">
              EXPLORE
            </span>
          </a>
        ))}
      </div>
    </section>
  );
}
