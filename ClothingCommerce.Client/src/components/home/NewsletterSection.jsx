export default function NewsletterSection() {
  return (
    <section className="bg-[#efeeeb] px-6 py-20 text-center">
      <p className="mb-3 text-[10px] tracking-[0.2em] text-stone">
        A LITTLE SOMETHING FOR YOU
      </p>
      <h2 className="font-display text-4xl sm:text-5xl">
        Get ₹200 Off Your First Order
      </h2>
      <p className="mx-auto mt-4 max-w-lg text-sm leading-6 text-secondary">
        Sign up for thoughtful updates, new collections and a welcome offer
        on your first purchase.
      </p>

      <form
        className="mx-auto mt-8 flex max-w-xl flex-col sm:flex-row"
        onSubmit={(event) => {
          event.preventDefault();
          alert("Thank you for subscribing!");
        }}
      >
        <input
          type="email"
          required
          placeholder="ENTER YOUR EMAIL ADDRESS"
          className="min-w-0 flex-1 border border-primary bg-transparent px-4 py-4 text-xs tracking-wider outline-none placeholder:text-stone"
        />
        <button className="bg-primary px-8 py-4 text-[10px] tracking-[0.16em] text-white hover:bg-stone">
          SIGN ME UP
        </button>
      </form>
    </section>
  );
}
