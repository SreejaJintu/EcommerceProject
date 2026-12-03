import AnnouncementBar from "../components/layout/AnnouncementBar";
import Navbar from "../components/layout/Navbar";
import Footer from "../components/layout/Footer";

import HeroSection from "../components/home/HeroSection";
import DepartmentSection from "../components/home/DepartmentSection";
import ProductSection from "../components/home/ProductSection";
import PromiseSection from "../components/home/PromiseSection";
import FeaturedCollection from "../components/home/FeaturedCollection";
import CraftsmanshipSection from "../components/home/CraftsmanshipSection";
import NewsletterSection from "../components/home/NewsletterSection";

import { favoriteProducts, lovedProducts } from "../data/products";

export default function HomePage() {
  return (
    <>
      <AnnouncementBar />
      <Navbar />

      <main>
        <HeroSection />
        <DepartmentSection />

        <ProductSection
          id="collections"
          title="Everyday Favorites & Best Deals"
          subtitle="YOUR EVERYDAY WARDROBE"
          products={favoriteProducts}
        />

        <PromiseSection />
        <FeaturedCollection />

        <ProductSection
          title="Most Loved Wardrobe Staples"
          subtitle="THE PIECES YOU LOVE"
          products={lovedProducts}
        />

        <CraftsmanshipSection />
        <NewsletterSection />
      </main>

      <Footer />
    </>
  );
}
