// SHARED JS
// dito yung mga kailangan ng lahat ng page (yung pang-isang page lang, sa sarili niyang file)

document.addEventListener("DOMContentLoaded", () => {
  window.addEventListener("pageshow", () => {
    document.body.classList.remove("page-leaving");
  });

  document.addEventListener("click", (e) => {
    // may View Transitions na yung browser, siya na bahala sa animation
    if (document.documentElement.classList.contains("vt")) return;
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

// POP-UP NOTIFICATIONS (toast)
// ikbToast("Saved!")  o  ikbToast("May mali", "error")
// type: success, error, info. kusang nawawala after 4.5 seconds
function ikbToast(message, type = "success") {
  const box = document.getElementById("toasts");
  if (!box) return;
  const t = document.createElement("div");
  t.className = `ikb-toast ikb-toast-${type}`;
  t.setAttribute("role", type === "error" ? "alert" : "status");
  const icon = document.createElement("span");
  icon.className = "ikb-toast-icon";
  icon.textContent = type === "error" ? "!" : type === "info" ? "i" : "✓";
  const text = document.createElement("span");
  text.className = "ikb-toast-text";
  text.textContent = message;
  t.append(icon, text);
  box.append(t);
  showToast(t);
}

// lagyan ng close button, tapos i-animate papasok at palabas
function showToast(t) {
  const x = document.createElement("button");
  x.type = "button";
  x.className = "ikb-toast-close";
  x.setAttribute("aria-label", "Close");
  x.textContent = "×";
  t.append(x);

  const hide = () => {
    t.classList.add("ikb-toast-out");
    setTimeout(() => t.remove(), 250);
  };
  x.addEventListener("click", hide);
  requestAnimationFrame(() => t.classList.add("ikb-toast-in"));
  setTimeout(hide, 4500);
}

// toast na lalabas sa SUSUNOD na page (hal. bago mag-redirect)
function ikbToastNext(message, type = "info") {
  sessionStorage.setItem("ikb-toast", JSON.stringify({ message, type }));
}

// CONFIRM POP-UP
// kapalit ng confirm() ng browser. ikbConfirm("Sure?").then(ok => ...)
// sa forms, lagyan lang ng data-confirm="Tanong?" tapos ito na bahala
function ikbConfirm(message, okText = "Delete") {
  return new Promise((resolve) => {
    const back = document.createElement("div");
    back.className = "ikb-modal-back";
    back.innerHTML = `
      <div class="ikb-modal" role="dialog" aria-modal="true">
        <div class="ikb-modal-icon">?</div>
        <p class="ikb-modal-text"></p>
        <div class="ikb-modal-actions">
          <button type="button" class="btn btn-outline-secondary" data-ok="0">Cancel</button>
          <button type="button" class="btn btn-primary" data-ok="1"></button>
        </div>
      </div>`;
    back.querySelector(".ikb-modal-text").textContent = message;
    back.querySelector('[data-ok="1"]').textContent = okText;
    document.body.append(back);
    requestAnimationFrame(() => back.classList.add("show"));

    const done = (ok) => {
      back.classList.remove("show");
      setTimeout(() => back.remove(), 200);
      document.removeEventListener("keydown", esc);
      resolve(ok);
    };
    const esc = (e) => e.key === "Escape" && done(false);
    document.addEventListener("keydown", esc);
    back.addEventListener("click", (e) => {
      if (e.target === back) done(false);
      else if (e.target.dataset.ok) done(e.target.dataset.ok === "1");
    });
    back.querySelector('[data-ok="0"]').focus();
  });
}

// LOCATION PICKER
// dalawang choice: PUP Sta. Mesa (default) o yung location ng device
// natatandaan yung pinili (localStorage), pwedeng palitan kahit kailan
// pag na-block yung location, balik sa PUP tapos may toast
// onChange(isNew): tinatawag pag nagbago yung lat/lng (hal. para i-submit ulit yung solo filters)
const PUP = { lat: 14.5986, lng: 121.0108 };

function initLocationPicker(onChange) {
  const picker = document.querySelector(".loc-picker");
  if (!picker) return;
  const lat = document.getElementById("lat");
  const lng = document.getElementById("lng");
  const status = document.getElementById("location-status");
  const buttons = picker.querySelectorAll("[data-loc]");

  const mark = (which, text) => {
    buttons.forEach((b) => {
      const on = b.dataset.loc === which;
      b.classList.toggle("active", on);
      b.setAttribute("aria-pressed", on);
    });
    if (status) status.textContent = text;
  };

  const setCoords = (la, ln) => {
    const changed = Math.abs(Number(lat.value) - la) > 0.0001 || Math.abs(Number(lng.value) - ln) > 0.0001;
    lat.value = la;
    lng.value = ln;
    if (changed) onChange?.();
  };

  const usePup = (text = "Using PUP Sta. Mesa as the meeting point.") => {
    localStorage.setItem("ikb-loc", "pup");
    mark("pup", text);
    setCoords(PUP.lat, PUP.lng);
  };

  const useMine = (fromClick) => {
    if (!navigator.geolocation) {
      usePup("Your browser can't share location, using PUP Sta. Mesa.");
      return;
    }
    mark("me", "Getting your location…");
    navigator.geolocation.getCurrentPosition(
      (pos) => {
        localStorage.setItem("ikb-loc", "me");
        mark("me", "Using your current location.");
        setCoords(pos.coords.latitude, pos.coords.longitude);
      },
      () => {
        usePup("Location blocked, using PUP Sta. Mesa instead.");
        // pag pinindot mismo ng user, sabihan kung paano i-allow
        if (fromClick) ikbToast("Location is blocked. Allow it in your browser's site settings, then try again.", "error");
      },
      { timeout: 10000 }
    );
  };

  buttons.forEach((b) =>
    b.addEventListener("click", () => (b.dataset.loc === "me" ? useMine(true) : usePup()))
  );

  // SIMULA: yung huling pinili; first time, susubukan muna yung location ng device
  const saved = localStorage.getItem("ikb-loc") || "me";
  const atPup = Math.abs(Number(lat.value) - PUP.lat) < 0.0001 && Math.abs(Number(lng.value) - PUP.lng) < 0.0001;
  if (saved === "pup") usePup();
  else if (!atPup) mark("me", "Using your current location.");
  else useMine(false);
}

document.addEventListener("DOMContentLoaded", () => {
  // toasts galing sa server (TempData), kahit saan naka-render, ilipat sa taas
  const box = document.getElementById("toasts");
  document.querySelectorAll(".ikb-toast").forEach((t) => {
    if (box && t.parentElement !== box) box.append(t);
    showToast(t);
  });

  // toast na iniwan ng nakaraang page
  const next = sessionStorage.getItem("ikb-toast");
  if (next) {
    sessionStorage.removeItem("ikb-toast");
    const { message, type } = JSON.parse(next);
    ikbToast(message, type);
  }

  // forms na may data-confirm, tanungin muna
  document.addEventListener("submit", (e) => {
    const form = e.target;
    if (!form.dataset.confirm || form.dataset.confirmed) return;
    e.preventDefault();
    ikbConfirm(form.dataset.confirm, form.dataset.confirmOk || "Delete").then((ok) => {
      if (!ok) return;
      form.dataset.confirmed = "1";
      form.requestSubmit ? form.requestSubmit() : form.submit();
    });
  });

  // pag pumindot ng link sa mobile menu, isara na yung menu
  document.querySelectorAll(".ikb-nav .navbar-collapse .nav-link").forEach((a) =>
    a.addEventListener("click", () => {
      const menu = document.querySelector(".ikb-nav .navbar-collapse.show");
      if (menu && window.bootstrap) bootstrap.Collapse.getOrCreateInstance(menu).hide();
    })
  );
});

// IMAGE FALLBACK
// pag wala pa yung image (hal. di pa na-upload sa doodles), may pamalit muna
// data-fallback="👑" -> text/emoji;  data-fallback-src="/images/..." -> ibang image
function useFallback(img) {
  if (img.dataset.fallbackSrc && img.src.indexOf(img.dataset.fallbackSrc) === -1) {
    img.src = img.dataset.fallbackSrc;
  } else if (img.dataset.fallback) {
    const span = document.createElement("span");
    span.className = img.className + " img-fallback";
    span.textContent = img.dataset.fallback;
    span.title = img.title;
    img.replaceWith(span);
  }
}
function watchFallbacks(root = document) {
  root.querySelectorAll("img[data-fallback], img[data-fallback-src]").forEach((img) => {
    if (img.complete && img.naturalWidth === 0) useFallback(img);
    else img.addEventListener("error", () => useFallback(img), { once: true });
  });
}
document.addEventListener("DOMContentLoaded", () => watchFallbacks());
