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
// DROPDOWNS
// lahat ng <select class="form-select"> ginagawang yung custom dropdown natin (yung nasa solo)
// nakatago lang yung totoong select, kaya gumagana pa rin yung form, model binding tsaka validation
// pag ayaw mo ma-convert yung isang select, lagyan mo ng data-native
// pag data-icons="category", may icon bawat option (galing sa wwwroot/images/icons)
function makeDropdown(select) {
  const dd = document.createElement("div");
  dd.className = "cat-dropdown";

  const btn = document.createElement("button");
  btn.type = "button";
  btn.className = "cat-selected";
  btn.setAttribute("aria-haspopup", "listbox");
  btn.setAttribute("aria-expanded", "false");
  btn.innerHTML = '<span class="cat-selected-text"></span><span class="cat-arrow">⌄</span>';

  const list = document.createElement("ul");
  list.className = "cat-list";
  list.setAttribute("role", "listbox");
  list.hidden = true;

  const iconFor = (text) =>
    select.dataset.icons === "category" && text !== "Any" && !text.startsWith("All")
      ? `/images/icons/${text.replace(/\s/g, "").toLowerCase()}.png`
      : null;

  [...select.options].forEach((opt) => {
    const li = document.createElement("li");
    li.setAttribute("role", "option");
    li.dataset.value = opt.value;
    const icon = iconFor(opt.text);
    if (icon) {
      const img = document.createElement("img");
      img.src = icon;
      img.alt = "";
      li.append(img);
    }
    const span = document.createElement("span");
    span.textContent = opt.text;
    li.append(span);
    list.append(li);
  });

  // ipakita kung ano yung naka-select ngayon
  const sync = () => {
    const opt = select.options[select.selectedIndex];
    btn.querySelector(".cat-selected-text").textContent = opt ? opt.text : "";
    list.querySelectorAll("li").forEach((li) => {
      const on = opt && li.dataset.value === opt.value;
      li.classList.toggle("active", on);
      li.setAttribute("aria-selected", on);
    });
  };

  const close = () => {
    list.hidden = true;
    btn.setAttribute("aria-expanded", "false");
  };

  const open = () => {
    document.querySelectorAll(".cat-list").forEach((l) => (l.hidden = true));
    list.hidden = false;
    btn.setAttribute("aria-expanded", "true");
    // pag kulang yung space sa baba, pataas bumukas
    const below = window.innerHeight - btn.getBoundingClientRect().bottom;
    dd.classList.toggle("drop-up", below < list.offsetHeight + 12 && btn.getBoundingClientRect().top > below);
    (list.querySelector(".active") || list.firstElementChild)?.focus();
  };

  const choose = (li) => {
    select.value = li.dataset.value;
    sync();
    close();
    btn.focus();
    select.dispatchEvent(new Event("change", { bubbles: true }));
  };

  btn.addEventListener("click", () => (list.hidden ? open() : close()));
  btn.addEventListener("keydown", (e) => {
    if (e.key === "ArrowDown" || e.key === "ArrowUp") {
      e.preventDefault();
      open();
    }
  });

  list.querySelectorAll("li").forEach((li) => {
    li.tabIndex = -1;
    li.addEventListener("click", () => choose(li));
  });

  // keyboard: taas/baba para lumipat, enter para pumili, esc para isara
  list.addEventListener("keydown", (e) => {
    const items = [...list.children];
    const i = items.indexOf(document.activeElement);
    if (e.key === "ArrowDown") items[Math.min(i + 1, items.length - 1)].focus();
    else if (e.key === "ArrowUp") items[Math.max(i - 1, 0)].focus();
    else if (e.key === "Enter" || e.key === " ") choose(items[i]);
    else if (e.key === "Escape" || e.key === "Tab") {
      close();
      btn.focus();
    } else return;
    e.preventDefault();
  });

  // pag clinick yung label, yung button yung ma-focus
  select.labels.forEach((l) => l.addEventListener("click", (e) => {
    e.preventDefault();
    btn.focus();
  }));

  select.classList.add("cat-native");
  select.tabIndex = -1;
  select.setAttribute("aria-hidden", "true");
  select.addEventListener("change", sync);
  select.before(dd);
  dd.append(btn, list, select);
  sync();
}

document.addEventListener("DOMContentLoaded", () => {
  document.querySelectorAll("select.form-select:not([data-native])").forEach(makeDropdown);

  // pag nag-click sa labas, sarado lahat
  document.addEventListener("click", (e) => {
    document.querySelectorAll(".cat-dropdown").forEach((dd) => {
      if (!dd.contains(e.target)) {
        dd.querySelector(".cat-list").hidden = true;
        dd.querySelector(".cat-selected").setAttribute("aria-expanded", "false");
      }
    });
  });
});
