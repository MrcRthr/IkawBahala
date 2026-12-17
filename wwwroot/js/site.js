// SHARED JS
// dito yung mga kailangan ng lahat ng page (yung pang-isang page lang, sa sarili niyang file)

document.addEventListener("DOMContentLoaded", () => {
  window.addEventListener("pageshow", () => {
    document.body.classList.remove("page-leaving");
  });

  document.addEventListener("click", (e) => {
    const link = e.target.closest("a");
    if (!link) return;

    const href = link.getAttribute("href");
    if (
      !href ||
      href.startsWith("#") ||
      href.startsWith("mailto:") ||
      href.startsWith("tel:") ||
      link.target === "_blank" ||
      link.hasAttribute("download") ||
      e.ctrlKey ||
      e.metaKey ||
      e.shiftKey
    ) {
      return;
    }

    if (link.origin === window.location.origin && link.href !== window.location.href) {
      e.preventDefault();
      document.body.classList.add("page-leaving");

      setTimeout(() => {
        window.location.href = link.href;
      }, 210);
    }
  });
});