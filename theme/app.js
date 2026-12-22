/* MonoGame Field Guide — page behaviour (navigation drawer, copy buttons, tabs, contents highlight, search). */
{
  const root = document.documentElement;
  root.classList.add("js");

  const store = {
    get(key) { try { return localStorage.getItem(key); } catch { return null; } },
    set(key, value) { try { localStorage.setItem(key, value); } catch { /* storage unavailable */ } },
  };

  /* ---------- Chapter drawer (narrow screens and the home page) ---------- */
  const menuBtn = document.querySelector(".menu-btn");
  const scrim = document.querySelector(".scrim");
  const sidebar = document.getElementById("sidebar");
  function setNav(open) {
    document.body.classList.toggle("nav-open", open);
    if (menuBtn) {
      menuBtn.setAttribute("aria-expanded", String(open));
      menuBtn.setAttribute("aria-label", open ? "Close the chapter list" : "Open the chapter list");
    }
    if (scrim) scrim.hidden = !open;
    if (open && sidebar) {
      const current = sidebar.querySelector("[aria-current=page]") || sidebar.querySelector("a");
      if (current) current.focus({ preventScroll: true });
    }
  }
  if (menuBtn) menuBtn.addEventListener("click", () => setNav(!document.body.classList.contains("nav-open")));
  if (scrim) scrim.addEventListener("click", () => setNav(false));
  document.addEventListener("keydown", (e) => {
    if (e.key === "Escape" && document.body.classList.contains("nav-open")) { setNav(false); menuBtn && menuBtn.focus(); }
  });
  if (sidebar) {
    const current = sidebar.querySelector("[aria-current=page]");
    if (current && window.matchMedia("(min-width: 901px)").matches) {
      const box = sidebar.getBoundingClientRect();
      const r = current.getBoundingClientRect();
      if (r.bottom > box.bottom - 40) sidebar.scrollTop = r.top - box.top - box.height / 3;
    }
  }

  /* ---------- Copy buttons ---------- */
  document.addEventListener("click", async (e) => {
    const btn = e.target.closest(".copy");
    if (!btn) return;
    const usings = btn.closest(".code-usings");           // the row of using lines has a button of its own
    const code = usings ? usings.querySelector(".lines") : btn.closest(".code").querySelector("pre code");
    const text = usings ? [...code.children].map((line) => line.textContent).join("\n") : code.innerText.replace(/\n$/, "");
    let ok = false;
    try { await navigator.clipboard.writeText(text); ok = true; } catch { ok = false; }
    if (!ok) {
      const range = document.createRange();
      range.selectNodeContents(code);
      const sel = window.getSelection();
      sel.removeAllRanges();
      sel.addRange(range);
      btn.textContent = "Press Ctrl+C";
    } else {
      btn.textContent = "Copied";
      btn.classList.add("done");
    }
    setTimeout(() => { btn.textContent = "Copy"; btn.classList.remove("done"); }, 1800);
  });

  /* ---------- Tabs (tabs with the same group stay in sync and are remembered) ---------- */
  function selectTab(tabs, key) {
    const buttons = [...tabs.querySelectorAll(":scope > .tab-list > button")];
    const match = buttons.find((b) => b.dataset.key === key);
    if (!match) return false;
    for (const b of buttons) {
      const on = b === match;
      b.setAttribute("aria-selected", String(on));
      b.tabIndex = on ? 0 : -1;
      const panel = document.getElementById(b.getAttribute("aria-controls"));
      if (panel) panel.hidden = !on;
    }
    return true;
  }
  const allTabs = [...document.querySelectorAll(".tabs")];
  for (const tabs of allTabs) {
    const group = tabs.dataset.group;
    if (group) {
      const saved = store.get("tabs:" + group);
      if (saved) selectTab(tabs, saved);
    }
    tabs.querySelector(".tab-list").addEventListener("click", (e) => {
      const b = e.target.closest("button[role=tab]");
      if (!b) return;
      const key = b.dataset.key;
      if (group) {
        store.set("tabs:" + group, key);
        const before = b.getBoundingClientRect().top;
        for (const t of allTabs) if (t.dataset.group === group) selectTab(t, key);
        const after = b.getBoundingClientRect().top;
        window.scrollBy(0, after - before);
      } else {
        selectTab(tabs, key);
      }
    });
    tabs.querySelector(".tab-list").addEventListener("keydown", (e) => {
      if (e.key !== "ArrowRight" && e.key !== "ArrowLeft") return;
      const buttons = [...tabs.querySelectorAll(":scope > .tab-list > button")];
      const i = buttons.indexOf(document.activeElement);
      if (i < 0) return;
      const next = buttons[(i + (e.key === "ArrowRight" ? 1 : buttons.length - 1)) % buttons.length];
      next.focus();
      next.click();
    });
  }

  /* ---------- "On this page" highlight ---------- */
  const tocLinks = [...document.querySelectorAll(".toc a")];
  if (tocLinks.length && "IntersectionObserver" in window) {
    const byId = new Map(tocLinks.map((a) => [decodeURIComponent(a.hash.slice(1)), a]));
    const headings = [...document.querySelectorAll(".prose h2[id], .prose h3[id]")];
    let active = null;
    const visible = new Set();
    const headingObserver = new IntersectionObserver((entries) => {
      for (const en of entries) {
        if (en.isIntersecting) visible.add(en.target); else visible.delete(en.target);
      }
      let target = null;
      if (visible.size) {
        target = headings.find((h) => visible.has(h));
      } else {
        const above = headings.filter((h) => h.getBoundingClientRect().top < 120);
        target = above[above.length - 1] || null;
      }
      const link = target && byId.get(target.id);
      if (link && link !== active) {
        if (active) active.classList.remove("active");
        link.classList.add("active");
        active = link;
      }
    }, { rootMargin: "-60px 0px -65% 0px" });
    headings.forEach((h) => headingObserver.observe(h));
  }

  /* ---------- Search ---------- */
  const input = document.getElementById("search-input");
  const results = document.getElementById("search-results");
  let index = null;
  let loading = null;
  let selected = -1;

  function loadIndex() {
    if (index) return Promise.resolve(index);
    if (loading) return loading;
    loading = new Promise((resolve) => {
      const s = document.createElement("script");
      s.src = "assets/search-index.js";
      s.onload = () => { index = window.SEARCH_INDEX || []; resolve(index); };
      s.onerror = () => { index = []; resolve(index); };
      document.head.appendChild(s);
    });
    return loading;
  }

  const escapeHtml = (s) => s.replace(/[&<>"']/g, (c) => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c]));
  const escapeRe = (s) => s.replace(/[.*+?^${}()|[\]\\]/g, "\\$&");

  function snippet(text, terms) {
    const lower = text.toLowerCase();
    let pos = -1;
    for (const t of terms) { const p = lower.indexOf(t); if (p >= 0 && (pos < 0 || p < pos)) pos = p; }
    if (pos < 0) return escapeHtml(text.slice(0, 140)) + (text.length > 140 ? "…" : "");
    const start = Math.max(0, pos - 50);
    let s = (start > 0 ? "…" : "") + text.slice(start, start + 170) + (start + 170 < text.length ? "…" : "");
    s = escapeHtml(s);
    const re = new RegExp("(" + terms.map(escapeRe).join("|") + ")", "gi");
    return s.replace(re, "<mark>$1</mark>");
  }

  function search(query) {
    const terms = query.toLowerCase().split(/\s+/).filter((t) => t.length > 1 || /\d/.test(t));
    if (!terms.length || !index) return [];
    const hits = [];
    for (const page of index) {
      const pt = page.p.toLowerCase();
      for (const sec of page.s) {
        const h = sec.h.toLowerCase();
        const t = sec.t.toLowerCase();
        const k = sec.k.toLowerCase();
        let score = 0;
        let all = true;
        for (const term of terms) {
          let s = 0;
          if (pt.includes(term)) s += 6;
          if (h.includes(term)) s += 10;
          if (k.includes(term)) s += 4;
          let from = 0, count = 0, p;
          while ((p = t.indexOf(term, from)) >= 0 && count < 4) { count++; from = p + term.length; }
          s += count * 1.5;
          if (!s) { all = false; break; }
          score += s;
        }
        if (!all) continue;
        if (!sec.h) score -= 2;
        const phrase = query.toLowerCase().trim();
        if (terms.length > 1 && (h.includes(phrase) || t.includes(phrase))) score += 8;
        hits.push({ page, sec, score, terms });
      }
    }
    hits.sort((a, b) => b.score - a.score);
    const seen = new Set();
    const out = [];
    for (const hit of hits) {
      const key = hit.page.u + "#" + hit.sec.a;
      if (seen.has(key)) continue;
      seen.add(key);
      out.push(hit);
      if (out.length >= 12) break;
    }
    return out;
  }

  function render(query) {
    const hits = search(query);
    selected = -1;
    if (!query.trim()) { results.hidden = true; return; }
    if (!hits.length) {
      results.innerHTML = '<div class="r-empty">No matches. Try a class name such as SpriteBatch, or a topic such as collision.</div>';
    } else {
      results.innerHTML = hits.map((h, i) => {
        const href = h.page.u + (h.sec.a ? "#" + h.sec.a : "");
        const sec = h.sec.h ? ' <span class="r-sec">› ' + escapeHtml(h.sec.h) + "</span>" : "";
        return '<a role="option" id="sr-' + i + '" href="' + escapeHtml(href) + '"><span class="r-title">' + escapeHtml(h.page.p) + "</span>" + sec +
          '<span class="r-snip">' + snippet(h.sec.t || h.sec.k, h.terms) + "</span></a>";
      }).join("");
    }
    results.hidden = false;
  }

  function move(delta) {
    const items = [...results.querySelectorAll("a")];
    if (!items.length) return;
    selected = (selected + delta + items.length) % items.length;
    items.forEach((a, i) => a.setAttribute("aria-selected", String(i === selected)));
    items[selected].scrollIntoView({ block: "nearest" });
    input.setAttribute("aria-activedescendant", items[selected].id);
  }

  if (input && results) {
    input.addEventListener("focus", loadIndex);
    input.addEventListener("input", () => { loadIndex().then(() => render(input.value)); });
    input.addEventListener("keydown", (e) => {
      if (e.key === "ArrowDown") { e.preventDefault(); move(1); }
      else if (e.key === "ArrowUp") { e.preventDefault(); move(-1); }
      else if (e.key === "Enter") {
        const items = [...results.querySelectorAll("a")];
        const target = items[selected >= 0 ? selected : 0];
        if (target) { e.preventDefault(); window.location.href = target.getAttribute("href"); }
      } else if (e.key === "Escape") { results.hidden = true; input.blur(); }
    });
    document.addEventListener("click", (e) => { if (!e.target.closest(".search")) results.hidden = true; });
    document.addEventListener("keydown", (e) => {
      const typing = /^(INPUT|TEXTAREA|SELECT)$/.test(document.activeElement.tagName) || document.activeElement.isContentEditable;
      if ((e.key === "/" && !typing) || (e.key.toLowerCase() === "k" && (e.ctrlKey || e.metaKey))) {
        e.preventDefault();
        input.focus();
        input.select();
      }
    });
  }
}
