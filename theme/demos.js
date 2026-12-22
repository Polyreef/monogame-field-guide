/* Interactive demos for the MonoGame Field Guide. Each <div data-demo="name"> on a page
   is turned into a small widget. No dependencies. */
(function () {
  "use strict";

  // A colour variable as rgb(). Reading the variable itself would give its light-dark()
  // text, which canvases draw in the light colour even in dark mode.
  const probe = document.createElement("span");
  probe.hidden = true;
  const css = (name) => {
    if (!probe.isConnected) document.body.append(probe);
    probe.style.color = `var(${name})`;
    return getComputedStyle(probe).color;
  };

  // Calls fn when the colour theme changes: the system's, or a data-theme set by a host page.
  function onThemeChange(fn) {
    window.matchMedia("(prefers-color-scheme: dark)").addEventListener("change", fn);
    new MutationObserver(fn).observe(document.documentElement,
      { attributes: true, attributeFilter: ["data-theme"] });
  }
  const el = (tag, attrs, ...kids) => {
    const n = document.createElement(tag);
    for (const [k, v] of Object.entries(attrs || {})) {
      if (k === "class") n.className = v;
      else if (k.startsWith("on")) n.addEventListener(k.slice(2), v);
      else n.setAttribute(k, v);
    }
    for (const kid of kids) n.append(kid);
    return n;
  };
  const fmt = (n) => {
    const s = (Math.round(n * 100) / 100).toString();
    return s.includes(".") ? s + "f" : s + "f";
  };

  // A labelled range input. Returns [wrapper, input, output].
  function slider(label, min, max, step, value, onInput) {
    const id = "d" + Math.random().toString(36).slice(2, 8);
    const input = el("input", { type: "range", min, max, step, value, id });
    const out = el("output", { for: id });
    const wrap = el("label", { class: "demo-field", for: id }, el("span", {}, label), input, out);
    input.addEventListener("input", onInput);
    return [wrap, input, out];
  }

  function select(label, options, onChange) {
    const id = "d" + Math.random().toString(36).slice(2, 8);
    const sel = el("select", { id });
    for (const [value, text] of options) sel.append(el("option", { value }, text));
    sel.addEventListener("change", onChange);
    return [el("label", { class: "demo-field", for: id }, el("span", {}, label), sel), sel];
  }

  function hiDpiCanvas(width, height) {
    const canvas = el("canvas", { width: width * 2, height: height * 2, class: "demo-canvas" });
    canvas.style.aspectRatio = `${width} / ${height}`;
    const ctx = canvas.getContext("2d");
    ctx.scale(2, 2);
    return [canvas, ctx];
  }

  function gridBackground(ctx, w, h) {
    ctx.fillStyle = css("--bg-soft") || "#f4f6fc";
    ctx.fillRect(0, 0, w, h);
    ctx.strokeStyle = css("--line") || "#e1e5f1";
    ctx.lineWidth = 1;
    ctx.beginPath();
    for (let x = 0.5; x < w; x += 20) { ctx.moveTo(x, 0); ctx.lineTo(x, h); }
    for (let y = 0.5; y < h; y += 20) { ctx.moveTo(0, y); ctx.lineTo(w, y); }
    ctx.stroke();
  }

  /* ---------------------------------------------------------------------
     SpriteBatch.Draw playground
     --------------------------------------------------------------------- */
  function spriteDraw(root) {
    const W = 520, H = 300;
    const [canvas, ctx] = hiDpiCanvas(W, H);
    const code = el("pre", { class: "demo-code", "aria-live": "polite" });
    const img = new Image();
    img.src = root.dataset.src || "img/hero.png";
    const state = { rot: 0, scale: 6, origin: "tl", flip: "None", tint: "White", alpha: 1, sampler: "PointClamp" };
    const tints = { White: "#ffffff", Tomato: "#ff6347", LightGreen: "#90ee90", Gold: "#ffd700", CornflowerBlue: "#6495ed" };
    const off = document.createElement("canvas");
    off.width = 16; off.height = 16;
    const octx = off.getContext("2d");

    const [rotWrap, rotIn, rotOut] = slider("rotation (degrees)", 0, 360, 5, 0, () => { state.rot = +rotIn.value; draw(); });
    const [scaleWrap, scaleIn, scaleOut] = slider("scale", 1, 10, 0.5, 6, () => { state.scale = +scaleIn.value; draw(); });
    const [alphaWrap, alphaIn, alphaOut] = slider("fade (Color.White * a)", 0, 1, 0.05, 1, () => { state.alpha = +alphaIn.value; draw(); });
    const [originWrap, originSel] = select("origin", [["tl", "top-left (0, 0)"], ["c", "centre (8, 8)"], ["bc", "bottom-centre (8, 16)"]], () => { state.origin = originSel.value; draw(); });
    const [flipWrap, flipSel] = select("effects", [["None", "None"], ["FlipHorizontally", "FlipHorizontally"], ["FlipVertically", "FlipVertically"]], () => { state.flip = flipSel.value; draw(); });
    const [tintWrap, tintSel] = select("color", Object.keys(tints).map((k) => [k, "Color." + k]), () => { state.tint = tintSel.value; draw(); });
    const [sampWrap, sampSel] = select("samplerState", [["PointClamp", "PointClamp"], ["LinearClamp", "LinearClamp (default)"]], () => { state.sampler = sampSel.value; draw(); });

    function draw() {
      rotOut.textContent = state.rot + "°";
      scaleOut.textContent = state.scale;
      alphaOut.textContent = state.alpha.toFixed(2);
      gridBackground(ctx, W, H);
      const pos = { x: W / 2, y: H / 2 };
      const origin = state.origin === "tl" ? [0, 0] : state.origin === "c" ? [8, 8] : [8, 16];
      if (img.complete && img.naturalWidth) {
        // Tint: multiply the sprite by the colour, keeping its alpha.
        octx.clearRect(0, 0, 16, 16);
        octx.globalCompositeOperation = "source-over";
        octx.drawImage(img, 0, 0);
        octx.globalCompositeOperation = "multiply";
        octx.fillStyle = tints[state.tint];
        octx.fillRect(0, 0, 16, 16);
        octx.globalCompositeOperation = "destination-in";
        octx.drawImage(img, 0, 0);
        octx.globalCompositeOperation = "source-over";

        ctx.save();
        ctx.imageSmoothingEnabled = state.sampler !== "PointClamp";
        ctx.globalAlpha = state.alpha;
        ctx.translate(pos.x, pos.y);
        ctx.rotate((state.rot * Math.PI) / 180);
        ctx.scale(state.scale, state.scale);
        ctx.translate(-origin[0], -origin[1]);
        // SpriteEffects flip the image within its own rectangle; the origin stays put.
        if (state.flip === "FlipHorizontally") { ctx.translate(16, 0); ctx.scale(-1, 1); }
        if (state.flip === "FlipVertically") { ctx.translate(0, 16); ctx.scale(1, -1); }
        ctx.drawImage(off, 0, 0);
        ctx.restore();
      }
      // The position (where the origin lands)
      ctx.fillStyle = "#ff6347";
      ctx.beginPath(); ctx.arc(pos.x, pos.y, 4, 0, Math.PI * 2); ctx.fill();

      const color = state.alpha < 1 ? `Color.${state.tint} * ${fmt(state.alpha)}` : `Color.${state.tint}`;
      code.textContent =
        `_spriteBatch.Begin(samplerState: SamplerState.${state.sampler});\n` +
        `_spriteBatch.Draw(_hero, new Vector2(${pos.x}, ${pos.y}), null,\n` +
        `    ${color}, MathHelper.ToRadians(${state.rot}),\n` +
        `    new Vector2(${origin[0]}, ${origin[1]}), ${fmt(state.scale)},\n` +
        `    SpriteEffects.${state.flip}, 0f);\n` +
        `_spriteBatch.End();`;
    }

    img.addEventListener("load", draw);
    root.append(
      el("div", { class: "demo-stage" }, canvas),
      el("div", { class: "demo-controls" }, rotWrap, scaleWrap, originWrap, flipWrap, tintWrap, alphaWrap, sampWrap),
      code
    );
    root.setAttribute("role", "group");
    draw();
    onThemeChange(draw);
  }

  /* ---------------------------------------------------------------------
     Easing curves
     --------------------------------------------------------------------- */
  // The names are the ones in MonoGame.Extended's EasingFunctions.
  const EASINGS = {
    Linear: { f: (t) => t, code: "t" },
    QuadraticIn: { f: (t) => t * t, code: "t * t" },
    QuadraticOut: { f: (t) => 1 - (1 - t) * (1 - t), code: "1f - (1f - t) * (1f - t)" },
    QuadraticInOut: { f: (t) => (t < 0.5 ? 2 * t * t : 1 - Math.pow(-2 * t + 2, 2) / 2), code: "t < 0.5f ? 2f * t * t : 1f - MathF.Pow(-2f * t + 2f, 2f) / 2f" },
    CubicOut: { f: (t) => 1 - Math.pow(1 - t, 3), code: "1f - MathF.Pow(1f - t, 3f)" },
    SineInOut: { f: (t) => -(Math.cos(Math.PI * t) - 1) / 2, code: "-(MathF.Cos(MathF.PI * t) - 1f) / 2f" },
    BackOut: { f: (t) => { const c1 = 1.70158, c3 = c1 + 1; return 1 + c3 * Math.pow(t - 1, 3) + c1 * Math.pow(t - 1, 2); }, code: "1f + 2.70158f * MathF.Pow(t - 1f, 3f) + 1.70158f * MathF.Pow(t - 1f, 2f)" },
    ElasticOut: { f: (t) => (t === 0 ? 0 : t === 1 ? 1 : Math.pow(2, -10 * t) * Math.sin((t * 10 - 0.75) * ((2 * Math.PI) / 3)) + 1), code: "t == 0f ? 0f : t == 1f ? 1f : MathF.Pow(2f, -10f * t) * MathF.Sin((t * 10f - 0.75f) * (2f * MathF.PI / 3f)) + 1f" },
    BounceOut: { f: bounceOut, code: "EasingFunctions.BounceOut(t)   // four parabolas, each lower than the last" },
  };
  function bounceOut(t) {
    const n1 = 7.5625, d1 = 2.75;
    if (t < 1 / d1) return n1 * t * t;
    if (t < 2 / d1) return n1 * (t -= 1.5 / d1) * t + 0.75;
    if (t < 2.5 / d1) return n1 * (t -= 2.25 / d1) * t + 0.9375;
    return n1 * (t -= 2.625 / d1) * t + 0.984375;
  }

  function easing(root) {
    const W = 520, H = 260;
    const [canvas, ctx] = hiDpiCanvas(W, H);
    const code = el("pre", { class: "demo-code", "aria-live": "polite" });
    let name = "QuadraticOut", start = performance.now();
    const [selWrap, sel] = select("easing", Object.keys(EASINGS).map((k) => [k, k]), () => { name = sel.value; start = performance.now(); });
    sel.value = name;
    const replay = el("button", { type: "button", class: "demo-btn", onclick: () => { start = performance.now(); } }, "Replay");
    const reduce = window.matchMedia("(prefers-reduced-motion: reduce)").matches;

    function frame(now) {
      const f = EASINGS[name].f;
      const dur = 1400, pause = 700;
      let t = ((now - start) % (dur + pause)) / dur;
      if (reduce) t = 1;
      t = Math.min(1, t);
      gridBackground(ctx, W, H);
      // curve area
      const gx = 30, gy = 30, gw = 200, gh = 200;
      ctx.strokeStyle = css("--muted") || "#4d5470";
      ctx.lineWidth = 1;
      ctx.strokeRect(gx + 0.5, gy + 0.5, gw, gh);
      ctx.strokeStyle = "#6495ed";
      ctx.lineWidth = 3;
      ctx.beginPath();
      for (let i = 0; i <= 100; i++) {
        const x = i / 100, y = f(x);
        const px = gx + x * gw, py = gy + gh - y * gh;
        i ? ctx.lineTo(px, py) : ctx.moveTo(px, py);
      }
      ctx.stroke();
      const v = f(t);
      ctx.fillStyle = "#ff6347";
      ctx.beginPath(); ctx.arc(gx + t * gw, gy + gh - v * gh, 6, 0, Math.PI * 2); ctx.fill();
      // moving object
      const tx = 270, tw = 220;
      ctx.fillStyle = css("--line") || "#e1e5f1";
      ctx.fillRect(tx, 128, tw, 4);
      ctx.fillStyle = "#6495ed";
      ctx.fillRect(tx + v * (tw - 24) , 106, 24, 24);
      ctx.fillStyle = css("--ink") || "#161a2e";
      ctx.font = "13px system-ui, sans-serif";
      ctx.fillText("t = " + t.toFixed(2), gx, gy + gh + 20);
      ctx.fillText("progress = " + v.toFixed(2), tx, 160);
      code.textContent = `float t = MathHelper.Clamp(elapsed / duration, 0f, 1f);\nfloat eased = ${EASINGS[name].code};\nposition = Vector2.Lerp(start, end, eased);`;
      if (!reduce) requestAnimationFrame(frame);
    }
    root.append(el("div", { class: "demo-stage" }, canvas), el("div", { class: "demo-controls" }, selWrap, replay), code);
    requestAnimationFrame(frame);
  }

  /* ---------------------------------------------------------------------
     AABB overlap and resolution: drag the blue box
     --------------------------------------------------------------------- */
  function aabb(root) {
    const W = 520, H = 300;
    const [canvas, ctx] = hiDpiCanvas(W, H);
    const info = el("pre", { class: "demo-code", "aria-live": "polite" });
    const wall = { x: 220, y: 100, w: 140, h: 90 };
    const box = { x: 90, y: 60, w: 70, h: 70 };
    let dragging = null;
    let resolve = false;
    const toggle = el("label", { class: "demo-field demo-check" }, el("input", { type: "checkbox" }), el("span", {}, "Push out (resolve the overlap)"));
    toggle.querySelector("input").addEventListener("change", (e) => { resolve = e.target.checked; draw(); });

    function overlap(a, b) {
      const dx = Math.min(a.x + a.w, b.x + b.w) - Math.max(a.x, b.x);
      const dy = Math.min(a.y + a.h, b.y + b.h) - Math.max(a.y, b.y);
      return dx > 0 && dy > 0 ? { dx, dy } : null;
    }
    function draw() {
      gridBackground(ctx, W, H);
      let o = overlap(box, wall);
      if (o && resolve) {
        // Push out along the axis of least overlap.
        const boxCx = box.x + box.w / 2, wallCx = wall.x + wall.w / 2;
        const boxCy = box.y + box.h / 2, wallCy = wall.y + wall.h / 2;
        if (o.dx < o.dy) box.x += boxCx < wallCx ? -o.dx : o.dx;
        else box.y += boxCy < wallCy ? -o.dy : o.dy;
        o = null;
      }
      ctx.fillStyle = "rgba(122,74,50,.85)";
      ctx.fillRect(wall.x, wall.y, wall.w, wall.h);
      ctx.fillStyle = o ? "rgba(255,99,71,.85)" : "rgba(100,149,237,.9)";
      ctx.fillRect(box.x, box.y, box.w, box.h);
      if (o) {
        ctx.strokeStyle = "#1b1f3a";
        ctx.setLineDash([4, 3]);
        ctx.strokeRect(Math.max(box.x, wall.x) + 0.5, Math.max(box.y, wall.y) + 0.5, o.dx, o.dy);
        ctx.setLineDash([]);
      }
      const r = (b) => `new Rectangle(${Math.round(b.x)}, ${Math.round(b.y)}, ${b.w}, ${b.h})`;
      info.textContent = `Rectangle player = ${r(box)};\nRectangle wall   = ${r(wall)};\nplayer.Intersects(wall) == ${o ? "true" : "false"}` +
        (o ? `\nRectangle.Intersect(player, wall) is ${Math.round(o.dx)} x ${Math.round(o.dy)}: push out along ${o.dx < o.dy ? "X" : "Y"}` : "");
    }
    function pos(e) {
      const r = canvas.getBoundingClientRect();
      return { x: ((e.clientX - r.left) / r.width) * W, y: ((e.clientY - r.top) / r.height) * H };
    }
    function moveTo(x, y) {
      box.x = Math.max(0, Math.min(W - box.w, x));
      box.y = Math.max(0, Math.min(H - box.h, y));
      draw();
    }
    canvas.addEventListener("pointerdown", (e) => {
      const p = pos(e);
      if (p.x >= box.x && p.x <= box.x + box.w && p.y >= box.y && p.y <= box.y + box.h) {
        dragging = { dx: p.x - box.x, dy: p.y - box.y };
        canvas.setPointerCapture(e.pointerId);
      }
    });
    canvas.addEventListener("pointermove", (e) => {
      if (!dragging) return;
      const p = pos(e);
      moveTo(p.x - dragging.dx, p.y - dragging.dy);
    });
    canvas.addEventListener("pointerup", () => { dragging = null; });
    canvas.addEventListener("pointercancel", () => { dragging = null; });
    canvas.tabIndex = 0;
    canvas.setAttribute("aria-label", "Drag the blue box over the brown wall. Arrow keys also move it.");
    canvas.addEventListener("keydown", (e) => {
      const step = e.shiftKey ? 10 : 2;
      const m = { ArrowLeft: [-step, 0], ArrowRight: [step, 0], ArrowUp: [0, -step], ArrowDown: [0, step] }[e.key];
      if (m) { e.preventDefault(); moveTo(box.x + m[0], box.y + m[1]); }
    });
    root.append(el("div", { class: "demo-stage" }, canvas), el("div", { class: "demo-controls" }, toggle), info);
    draw();
  }

  /* ---------------------------------------------------------------------
     Camera following: a player wanders a world bigger than the screen
     --------------------------------------------------------------------- */
  function cameraFollow(root) {
    const W = 520, H = 300, WORLD = { w: 1600, h: 900 }, DEAD = { w: 160, h: 100 };
    const [canvas, ctx] = hiDpiCanvas(W, H);
    const info = el("pre", { class: "demo-code", "aria-live": "polite" });
    const reduce = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
    const st = { mode: "smooth", sharp: 6, look: false, zoom: 1, clamp: true, auto: !reduce };
    let seed = 11;
    const rnd = () => (seed = (seed * 16807) % 2147483647) / 2147483647;
    const props = [];
    for (let i = 0; i < 70; i++) props.push({ x: rnd() * WORLD.w, y: rnd() * WORLD.h, w: 24 + rnd() * 70, h: 24 + rnd() * 70, k: i % 3 });
    // Start where the autopilot's path begins, with the camera already on the player.
    const player = { x: 800, y: st.auto ? 450 + 360 * Math.sin(1) : 450, vx: 0, vy: 0 };
    const cam = { x: player.x, y: Math.min(player.y, WORLD.h - H / 2) };
    let pointer = null, t = 0, last = 0, running = false, keys = new Set();

    const [modeField, modeSel] = select("Follow", [["smooth", "Smooth: Follow(target, dt, sharpness)"], ["snap", "Snap: Position = target"], ["deadzone", "Dead zone: FollowDeadZone"]], () => { st.mode = modeSel.value; describe(); });
    const [sharpField, sharpIn, sharpOut] = slider("Sharpness", 1, 20, 1, st.sharp, () => { st.sharp = +sharpIn.value; describe(); });
    const [zoomField, zoomIn, zoomOut] = slider("Zoom", 0.5, 3, 0.25, st.zoom, () => { st.zoom = +zoomIn.value; describe(); });
    const check = (label, key) => {
      const box = el("input", { type: "checkbox" });
      box.checked = st[key];
      box.addEventListener("change", () => { st[key] = box.checked; describe(); if (key === "auto" && box.checked) start(); });
      return el("label", { class: "demo-field demo-check" }, box, el("span", {}, label));
    };

    function describe() {
      sharpOut.textContent = st.sharp;
      zoomOut.textContent = st.zoom.toFixed(2);
      sharpField.style.opacity = st.mode === "smooth" ? 1 : 0.45;
      const lines = [];
      lines.push(st.look ? "Vector2 target = player.Position + player.Velocity * 0.35f;" : "Vector2 target = player.Position;");
      if (st.mode === "smooth") lines.push(`camera.Follow(target, dt, sharpness: ${st.sharp}f);`);
      else if (st.mode === "snap") lines.push("camera.Position = target;");
      else lines.push(`camera.FollowDeadZone(target, new Vector2(${DEAD.w / st.zoom}f, ${DEAD.h / st.zoom}f));`);
      if (st.clamp) lines.push("camera.ClampTo(new Rectangle(0, 0, 1600, 900));");
      lines.push(`camera.Zoom = ${fmt(st.zoom)};`);
      info.textContent = lines.join("\n");
      if (!running) draw();
    }

    function update(dt) {
      const ox = player.x, oy = player.y;
      let mx = 0, my = 0;
      if (keys.has("ArrowLeft")) mx--;
      if (keys.has("ArrowRight")) mx++;
      if (keys.has("ArrowUp")) my--;
      if (keys.has("ArrowDown")) my++;
      if (mx || my) {
        const len = Math.hypot(mx, my);
        player.x += (mx / len) * 320 * dt; player.y += (my / len) * 320 * dt;
      } else if (pointer) {
        const tx = cam.x + (pointer.x - W / 2) / st.zoom, ty = cam.y + (pointer.y - H / 2) / st.zoom;   // ScreenToWorld
        const dx = tx - player.x, dy = ty - player.y, d = Math.hypot(dx, dy);
        if (d > 4) { player.x += (dx / d) * Math.min(d, 320 * dt); player.y += (dy / d) * Math.min(d, 320 * dt); }
      } else if (st.auto) {
        t += dt;
        player.x = 800 + 680 * Math.sin(t * 0.33);
        player.y = 450 + 360 * Math.sin(t * 0.57 + 1);
      }
      player.x = Math.max(10, Math.min(WORLD.w - 10, player.x));
      player.y = Math.max(10, Math.min(WORLD.h - 10, player.y));
      if (dt > 0) { player.vx = (player.x - ox) / dt; player.vy = (player.y - oy) / dt; }

      const tx = player.x + (st.look ? player.vx * 0.35 : 0), ty = player.y + (st.look ? player.vy * 0.35 : 0);
      if (st.mode === "snap") { cam.x = tx; cam.y = ty; }
      else if (st.mode === "smooth") {
        const k = 1 - Math.exp(-st.sharp * dt);
        cam.x += (tx - cam.x) * k; cam.y += (ty - cam.y) * k;
      } else {
        const hw = DEAD.w / 2 / st.zoom, hh = DEAD.h / 2 / st.zoom, ox2 = tx - cam.x, oy2 = ty - cam.y;
        if (ox2 > hw) cam.x += ox2 - hw; else if (ox2 < -hw) cam.x += ox2 + hw;
        if (oy2 > hh) cam.y += oy2 - hh; else if (oy2 < -hh) cam.y += oy2 + hh;
      }
      if (st.clamp) {
        const hw = W / 2 / st.zoom, hh = H / 2 / st.zoom;
        cam.x = WORLD.w <= hw * 2 ? WORLD.w / 2 : Math.max(hw, Math.min(WORLD.w - hw, cam.x));
        cam.y = WORLD.h <= hh * 2 ? WORLD.h / 2 : Math.max(hh, Math.min(WORLD.h - hh, cam.y));
      }
    }

    function draw() {
      ctx.fillStyle = "#1c2238";
      ctx.fillRect(0, 0, W, H);
      ctx.save();
      ctx.translate(W / 2, H / 2);
      ctx.scale(st.zoom, st.zoom);
      ctx.translate(-cam.x, -cam.y);
      ctx.fillStyle = "#8cc26b";
      ctx.fillRect(0, 0, WORLD.w, WORLD.h);
      ctx.strokeStyle = "rgba(40,70,30,.25)";
      ctx.lineWidth = 1 / st.zoom;
      ctx.beginPath();
      for (let x = 0; x <= WORLD.w; x += 100) { ctx.moveTo(x, 0); ctx.lineTo(x, WORLD.h); }
      for (let y = 0; y <= WORLD.h; y += 100) { ctx.moveTo(0, y); ctx.lineTo(WORLD.w, y); }
      ctx.stroke();
      const colors = ["#5b8a3c", "#c98d4b", "#8b9bb4"];
      for (const p of props) { ctx.fillStyle = colors[p.k]; ctx.fillRect(p.x - p.w / 2, p.y - p.h / 2, p.w, p.h); }
      ctx.fillStyle = "rgba(30,40,60,.85)";
      ctx.font = `${12}px system-ui, sans-serif`;
      for (let x = 0; x < WORLD.w; x += 400) for (let y = 0; y < WORLD.h; y += 300) ctx.fillText(`(${x}, ${y})`, x + 4, y + 14);
      ctx.strokeStyle = "#1b1f3a";
      ctx.lineWidth = 4 / st.zoom;
      ctx.strokeRect(0, 0, WORLD.w, WORLD.h);
      ctx.fillStyle = "#ff6347";
      ctx.beginPath(); ctx.arc(player.x, player.y, 11, 0, Math.PI * 2); ctx.fill();
      ctx.strokeStyle = "#fff"; ctx.lineWidth = 2.5; ctx.stroke();
      ctx.restore();

      ctx.fillStyle = "rgba(255,255,255,.9)";
      ctx.beginPath(); ctx.arc(W / 2, H / 2, 2.5, 0, Math.PI * 2); ctx.fill();
      if (st.mode === "deadzone") {
        ctx.strokeStyle = "rgba(255,255,255,.85)";
        ctx.setLineDash([5, 4]);
        ctx.strokeRect(W / 2 - DEAD.w / 2 + 0.5, H / 2 - DEAD.h / 2 + 0.5, DEAD.w, DEAD.h);
        ctx.setLineDash([]);
      }
      // Minimap: the whole world, the camera's view and the player.
      const mw = 128, mh = 72, mx = W - mw - 10, my = 10, s = mw / WORLD.w;
      ctx.fillStyle = "rgba(20,26,46,.75)";
      ctx.fillRect(mx - 3, my - 3, mw + 6, mh + 6);
      ctx.fillStyle = "#8cc26b";
      ctx.fillRect(mx, my, mw, mh);
      const vw = W / st.zoom, vh = H / st.zoom;
      ctx.strokeStyle = "#fff"; ctx.lineWidth = 1.5;
      ctx.strokeRect(mx + (cam.x - vw / 2) * s, my + (cam.y - vh / 2) * s, vw * s, vh * s);
      ctx.fillStyle = "#ff6347";
      ctx.fillRect(mx + player.x * s - 2, my + player.y * s - 2, 4, 4);
    }

    function frame(now) {
      const dt = last ? Math.min(0.05, (now - last) / 1000) : 0;
      last = now;
      update(dt);
      draw();
      if (running && (st.auto || keys.size || pointer)) requestAnimationFrame(frame);
      else { running = false; last = 0; }
    }
    function start() { if (!running) { running = true; last = 0; requestAnimationFrame(frame); } }

    const pos = (e) => { const r = canvas.getBoundingClientRect(); return { x: ((e.clientX - r.left) / r.width) * W, y: ((e.clientY - r.top) / r.height) * H }; };
    canvas.addEventListener("pointerdown", (e) => { pointer = pos(e); canvas.setPointerCapture(e.pointerId); start(); });
    canvas.addEventListener("pointermove", (e) => { if (pointer) pointer = pos(e); });
    canvas.addEventListener("pointerup", () => { pointer = null; });
    canvas.addEventListener("pointercancel", () => { pointer = null; });
    canvas.tabIndex = 0;
    canvas.setAttribute("aria-label", "A camera following a red player around a large world. Hold the mouse button or a finger on the view to walk there, or use the arrow keys.");
    canvas.addEventListener("keydown", (e) => { if (e.key.startsWith("Arrow")) { e.preventDefault(); keys.add(e.key); start(); } });
    canvas.addEventListener("keyup", (e) => keys.delete(e.key));
    canvas.addEventListener("blur", () => keys.clear());
    new IntersectionObserver((entries) => {
      for (const entry of entries) { if (entry.isIntersecting && st.auto) start(); else if (!entry.isIntersecting) running = false; }
    }).observe(canvas);

    root.append(el("div", { class: "demo-stage" }, canvas),
      el("div", { class: "demo-controls" }, modeField, sharpField, zoomField, check("Look ahead", "look"), check("Clamp to the world", "clamp"), check("Autopilot", "auto")),
      info);
    describe();
  }

  /* ---------------------------------------------------------------------
     Particle playground: MonoGame.Extended's particle emitter
     --------------------------------------------------------------------- */
  // The chapter's four effects. The "auto" ones trigger "rate" times a second, the others
  // when asked. Colours change in HSL, as in the library.
  const PARTICLE_PRESETS = {
    fire: { name: "fire", profile: "line", size: 26, dir: -90, spread: 25, auto: true, rate: 30, quantity: 4, life: 0.8, speed: [20, 120], gravity: -60, drag: 0, scale: [0.7, 0.1], opacity: 0.6, c0: "#e67828", c1: "#96140a", additive: true },
    smoke: { name: "smoke", profile: "spray", size: 10, dir: -90, spread: 30, auto: true, rate: 30, quantity: 1, life: 2.5, speed: [30, 60], gravity: 0, drag: 0.3, scale: [0.5, 1.6], opacity: 0.35, c0: "#9696a0", c1: "#5a5a64", additive: false },
    explosion: { name: "explosion", profile: "circle", size: 10, dir: -90, spread: 360, auto: false, rate: 2, quantity: 60, life: 0.6, speed: [20, 300], gravity: 0, drag: 3, scale: [0.9, 0.1], opacity: 0.8, c0: "#eb822d", c1: "#aa190a", additive: true },
    sparks: { name: "sparks", profile: "spray", size: 10, dir: -90, spread: 120, auto: false, rate: 2, quantity: 40, life: 0.7, speed: [120, 400], gravity: 700, drag: 0, scale: [0.35, 0.1], opacity: 1, c0: "#ffe68c", c1: "#ff7828", additive: true },
  };

  function particlePlayground(root) {
    const W = 520, H = 300, GLOW = 64, MAX = 2000, STEP = 1 / 60, SHADES = 16;
    const [canvas, ctx] = hiDpiCanvas(W, H);
    const info = el("pre", { class: "demo-code", "aria-live": "polite" });
    const reduce = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
    const lerp = (a, b, t) => a + (b - a) * t;
    const between = (r) => lerp(r[0], r[1], Math.random());
    const hex = (h) => [1, 3, 5].map((i) => parseInt(h.slice(i, i + 2), 16));
    let st = null, parts = [], next = 0, spare = 0, last = 0, running = false, visible = false;
    let sprites = [];
    const emitter = { x: W / 2, y: H * 0.7 };

    // Red, green and blue to hue (degrees), saturation and lightness.
    function hsl(h) {
      const [r, g, b] = hex(h).map((v) => v / 255), max = Math.max(r, g, b), min = Math.min(r, g, b);
      const l = (max + min) / 2, d = max - min;
      if (d === 0) return [0, 0, l];
      const hue = max === r ? (g - b) / d + (g < b ? 6 : 0) : max === g ? (b - r) / d + 2 : (r - g) / d + 4;
      return [hue * 60, d / (1 - Math.abs(2 * l - 1)), l];
    }

    // The glow texture: the same formula as the starter pack's glow.png. With additive
    // blending, premultiplied textures are multiplied by their alpha a second time.
    function glowTexture(power) {
      const c = document.createElement("canvas");
      c.width = c.height = GLOW;
      const g = c.getContext("2d"), img = g.createImageData(GLOW, GLOW);
      for (let y = 0; y < GLOW; y++) for (let x = 0; x < GLOW; x++) {
        const d = Math.hypot(x + 0.5 - GLOW / 2, y + 0.5 - GLOW / 2) / (GLOW / 2);
        const i = (y * GLOW + x) * 4;
        img.data[i] = img.data[i + 1] = img.data[i + 2] = 255;
        img.data[i + 3] = Math.round(255 * Math.pow(Math.max(0, 1 - d), 2.2 * power));
      }
      g.putImageData(img, 0, 0);
      return c;
    }
    const glowAlpha = glowTexture(1), glowAdditive = glowTexture(2);

    // Tinted copies of the glow, from the start colour to the end colour.
    function buildSprites() {
      const a = hsl(st.c0), b = hsl(st.c1);
      sprites = Array.from({ length: SHADES }, (_, k) => {
        const [h, s, l] = a.map((v, i) => lerp(v, b[i], k / (SHADES - 1)));
        const c = document.createElement("canvas");
        c.width = c.height = GLOW;
        const x = c.getContext("2d");
        x.fillStyle = `hsl(${h} ${s * 100}% ${l * 100}%)`;
        x.fillRect(0, 0, GLOW, GLOW);
        x.globalCompositeOperation = "destination-in";
        x.drawImage(st.additive ? glowAdditive : glowAlpha, 0, 0);
        return c;
      });
    }

    // What the library's profiles do: a starting offset and a direction.
    function release() {
      const any = Math.random() * Math.PI * 2, dir = st.dir * Math.PI / 180;
      let ox = 0, oy = 0, angle = any;
      if (st.profile === "spray") angle = dir + (Math.random() - 0.5) * st.spread * Math.PI / 180;
      else if (st.profile === "line") { ox = (Math.random() - 0.5) * st.size; angle = dir; }
      else if (st.profile !== "point") {
        const r = st.profile === "ring" ? st.size : Math.random() * st.size;
        ox = Math.cos(any) * r;
        oy = Math.sin(any) * r;
      }
      const speed = between(st.speed);
      return { x: emitter.x + ox, y: emitter.y + oy, vx: Math.cos(angle) * speed, vy: Math.sin(angle) * speed, age: 0 };
    }
    function trigger() { for (let i = 0; i < st.quantity && parts.length < MAX; i++) parts.push(release()); }

    function step() {
      if (st.auto || st.play) {
        next -= STEP;
        if (next <= 0) { trigger(); next += st.auto ? 1 / st.rate : 1.6; }
      }
      parts = parts.filter((p) => p.age < st.life);
      for (const p of parts) {
        p.age += STEP;
        p.x += p.vx * STEP;
        p.y += p.vy * STEP;
        const drag = 1 - st.drag * STEP;
        p.vx *= drag;
        p.vy = p.vy * drag + st.gravity * STEP;
      }
    }

    function draw() {
      ctx.setTransform(2, 0, 0, 2, 0, 0);
      ctx.globalCompositeOperation = "source-over";
      ctx.fillStyle = "#0f1220";
      ctx.fillRect(0, 0, W, H);
      ctx.globalCompositeOperation = st.additive ? "lighter" : "source-over";
      for (const p of parts) {
        const t = Math.min(1, p.age / st.life), scale = lerp(st.scale[0], st.scale[1], t);
        ctx.globalAlpha = st.opacity * (1 - t);
        const size = GLOW * scale;
        if (size > 0) ctx.drawImage(sprites[Math.round(t * (SHADES - 1))], p.x - size / 2, p.y - size / 2, size, size);
      }
      ctx.globalAlpha = 1;
      ctx.globalCompositeOperation = "source-over";
      ctx.strokeStyle = "rgba(255,255,255,.35)";
      ctx.lineWidth = 1;
      ctx.beginPath();
      if (st.profile === "line") { ctx.moveTo(emitter.x - st.size / 2, emitter.y); ctx.lineTo(emitter.x + st.size / 2, emitter.y); }
      else ctx.arc(emitter.x, emitter.y, st.profile === "circle" || st.profile === "ring" ? Math.max(4, st.size) : 4, 0, Math.PI * 2);
      ctx.stroke();
      ctx.fillStyle = "rgba(255,255,255,.75)";
      ctx.font = "13px system-ui, sans-serif";
      ctx.fillText(`${parts.length} particles`, 10, H - 10);
    }

    function frame(now) {
      spare += last ? Math.min(0.05, (now - last) / 1000) : 0;
      last = now;
      while (spare >= STEP) { step(); spare -= STEP; }
      draw();
      if (running && visible && st.play) requestAnimationFrame(frame);
      else { running = false; last = 0; }
    }
    function start() { if (!running && visible && st.play) { running = true; last = 0; requestAnimationFrame(frame); } }

    // Simulate a moment so the effect is already going when it appears.
    function warmUp() {
      parts = []; next = 0;
      const steps = st.auto ? Math.round(Math.min(3, st.life) * 60) : 9;
      if (!st.auto) { trigger(); next = 1.6; }
      for (let i = 0; i < steps; i++) step();
      draw();
    }

    // Controls.
    const [presetField, presetSel] = select("Preset", [["fire", "Fire"], ["smoke", "Smoke"], ["explosion", "Explosion"], ["sparks", "Sparks"]], () => load(presetSel.value));
    const [profileField, profileSel] = select("Profile", [["spray", "Spray: a cone"], ["point", "Point: every direction"], ["circle", "Circle: from inside, outwards"], ["ring", "Ring: from the edge, outwards"], ["line", "Line: side by side"]], () => { st.profile = profileSel.value; refresh(); });
    const fields = {};
    const add = (key, label, min, max, by, get, set, show = (v) => v) => {
      const [f, input, out] = slider(label, min, max, by, 0, () => { set(+input.value); refresh(); });
      fields[key] = { f, input, get, show, out };
    };
    add("size", "Radius or width", 1, 100, 1, () => st.size, (v) => (st.size = v));
    add("dir", "Direction (degrees)", -180, 180, 5, () => st.dir, (v) => (st.dir = v));
    add("spread", "Spread (degrees)", 0, 360, 5, () => st.spread, (v) => (st.spread = v));
    add("rate", "Triggers per second", 1, 60, 1, () => st.rate, (v) => (st.rate = v));
    add("quantity", "Particles per trigger", 1, 150, 1, () => st.quantity, (v) => (st.quantity = v));
    add("life", "Life span (seconds)", 0.1, 4, 0.1, () => st.life, (v) => (st.life = v), (v) => v.toFixed(1));
    add("speed0", "Speed (min)", 0, 600, 10, () => st.speed[0], (v) => (st.speed = [v, Math.max(v, st.speed[1])]));
    add("speed1", "Speed (max)", 0, 600, 10, () => st.speed[1], (v) => (st.speed = [Math.min(v, st.speed[0]), v]));
    add("gravity", "Gravity (down)", -800, 800, 20, () => st.gravity, (v) => (st.gravity = v));
    add("drag", "Drag", 0, 6, 0.1, () => st.drag, (v) => (st.drag = v), (v) => v.toFixed(1));
    add("scale0", "Scale at the start", 0, 1.5, 0.05, () => st.scale[0], (v) => (st.scale[0] = v), (v) => v.toFixed(2));
    add("scale1", "Scale at the end", 0, 2, 0.05, () => st.scale[1], (v) => (st.scale[1] = v), (v) => v.toFixed(2));
    add("opacity", "Opacity at the start", 0.05, 1, 0.05, () => st.opacity, (v) => (st.opacity = v), (v) => v.toFixed(2));

    const colorField = (label, key) => {
      const id = "d" + Math.random().toString(36).slice(2, 8);
      const input = el("input", { type: "color", id });
      input.addEventListener("input", () => { st[key] = input.value; buildSprites(); refresh(); });
      return [el("label", { class: "demo-field", for: id }, el("span", {}, label), input), input];
    };
    const [c0Field, c0In] = colorField("Start colour", "c0");
    const [c1Field, c1In] = colorField("End colour", "c1");
    const checks = {};
    const check = (label, key, after) => {
      const box = el("input", { type: "checkbox" });
      box.addEventListener("change", () => { st[key] = box.checked; if (after) after(); refresh(); });
      checks[key] = box;
      return el("label", { class: "demo-field demo-check" }, box, el("span", {}, label));
    };
    const burstBtn = el("button", { type: "button", class: "demo-btn" }, "Trigger()");
    burstBtn.addEventListener("click", () => { trigger(); if (!st.play) { for (let i = 0; i < 9; i++) step(); draw(); } start(); });

    function refresh() {
      for (const { input, get, show, out } of Object.values(fields)) {
        input.value = get();
        out.textContent = show(get());
      }
      const used = { size: ["circle", "ring", "line"], dir: ["spray", "line"], spread: ["spray"] };
      for (const [key, profiles] of Object.entries(used)) fields[key].f.hidden = !profiles.includes(st.profile);
      fields.rate.f.hidden = !st.auto;
      profileSel.value = st.profile;
      c0In.value = st.c0;
      c1In.value = st.c1;
      for (const [key, box] of Object.entries(checks)) box.checked = st[key];
      describe();
      if (!running) draw();
      start();
    }

    function load(name) {
      st = JSON.parse(JSON.stringify(PARTICLE_PRESETS[name]));
      st.play = !reduce;
      buildSprites();
      warmUp();
      refresh();
    }

    // The same effect as C# for MonoGame.Extended.
    function describe() {
      const vector = (deg) => {
        const known = { 0: "Vector2.UnitX", 90: "Vector2.UnitY", "-90": "-Vector2.UnitY", 180: "-Vector2.UnitX", "-180": "-Vector2.UnitX" }[deg];
        const a = deg * Math.PI / 180;
        return known || `new Vector2(${fmt(Math.cos(a))}, ${fmt(Math.sin(a))})`;
      };
      const color = (h) => `HslColor.FromRgb(new Color(${hex(h).join(", ")}))`;
      const profile = {
        spray: [`Profile.Spray(${vector(st.dir)}, MathHelper.ToRadians(${fmt(st.spread)})),`],
        point: ["Profile.Point(),"],
        circle: [`Profile.Circle(${fmt(st.size)}, CircleRadiation.Out),`],
        ring: [`Profile.Ring(${fmt(st.size)}, CircleRadiation.Out),`],
        line: [`Profile.Line(Vector2.UnitX, ${fmt(st.size)}, LineRadiation.Directional,`, `    ${vector(st.dir)}),`],
      }[st.profile];
      const alive = st.auto ? Math.ceil(st.rate * st.quantity * st.life) : st.quantity * 5;
      const capacity = Math.max(50, Math.ceil(alive * 1.2 / 50) * 50);
      const out = [`var effect = new ParticleEffect("${st.name}")`, "{"];
      out.push(st.auto ? `    AutoTriggerFrequency = 1f / ${fmt(st.rate)},` : "    AutoTrigger = false,");
      out.push("    Emitters =", "    {", `        new ParticleEmitter(${capacity})`, "        {");
      const put = (indent, ...lines) => { for (const l of lines) out.push(" ".repeat(indent) + l); };
      put(12, "TextureRegion = new Texture2DRegion(glow),", `LifeSpan = ${fmt(st.life)},`);
      put(12, `Profile = ${profile[0]}`, ...profile.slice(1));
      put(12, "Parameters = new ParticleReleaseParameters", "{");
      put(16, `Quantity = new ParticleInt32Parameter(${st.quantity}),`, `Speed = new ParticleFloatParameter(${fmt(st.speed[0])}, ${fmt(st.speed[1])}),`);
      put(12, "},", "Modifiers =", "{");
      if (st.drag) put(16, `new DragModifier { DragCoefficient = ${fmt(st.drag)}, Density = 1f },`);
      if (st.gravity) put(16, "new LinearGravityModifier", `    { Direction = ${st.gravity < 0 ? "-" : ""}Vector2.UnitY, Strength = ${fmt(Math.abs(st.gravity))} },`);
      put(16, "new AgeModifier", "{", "    Interpolators =", "    {");
      put(24, "new ColorInterpolator", "{", `    StartValue = ${color(st.c0)},`, `    EndValue = ${color(st.c1)},`, "},");
      put(24, "new ScaleInterpolator", "{", `    StartValue = new Vector2(${fmt(st.scale[0])}),`, `    EndValue = new Vector2(${fmt(st.scale[1])}),`, "},");
      put(24, `new OpacityInterpolator { StartValue = ${fmt(st.opacity)}, EndValue = 0f },`);
      put(16, "    },", "},");
      put(12, "},");
      out.push("        },", "    },", "};");
      out.push("", `// Draw it with BlendState.${st.additive ? "Additive" : "AlphaBlend"}.`);
      if (!st.auto) out.push("// effect.Trigger(position) sets it off.");
      info.textContent = out.join("\n");
    }

    // Drag the emitter around; click or tap to trigger.
    const pos = (e) => { const r = canvas.getBoundingClientRect(); return { x: ((e.clientX - r.left) / r.width) * W, y: ((e.clientY - r.top) / r.height) * H }; };
    let dragging = false;
    canvas.addEventListener("pointerdown", (e) => { dragging = true; Object.assign(emitter, pos(e)); canvas.setPointerCapture(e.pointerId); if (!st.auto) trigger(); if (!running) draw(); start(); });
    canvas.addEventListener("pointermove", (e) => { if (dragging) { Object.assign(emitter, pos(e)); if (!running) draw(); } });
    canvas.addEventListener("pointerup", () => { dragging = false; });
    canvas.addEventListener("pointercancel", () => { dragging = false; });
    canvas.tabIndex = 0;
    canvas.setAttribute("aria-label", "A particle emitter on a dark background. Drag to move the emitter; click, tap, Enter or Space to trigger it; arrow keys move it.");
    canvas.addEventListener("keydown", (e) => {
      const moves = { ArrowLeft: [-10, 0], ArrowRight: [10, 0], ArrowUp: [0, -10], ArrowDown: [0, 10] };
      if (moves[e.key]) { e.preventDefault(); emitter.x = Math.max(0, Math.min(W, emitter.x + moves[e.key][0])); emitter.y = Math.max(0, Math.min(H, emitter.y + moves[e.key][1])); if (!running) draw(); }
      else if (e.key === "Enter" || e.key === " ") { e.preventDefault(); trigger(); if (!running) draw(); start(); }
    });
    new IntersectionObserver((entries) => {
      for (const entry of entries) { visible = entry.isIntersecting; if (visible) start(); }
    }).observe(canvas);

    const controls = el("div", { class: "demo-controls" }, presetField, profileField);
    for (const { f } of Object.values(fields)) controls.append(f);
    controls.append(c0Field, c1Field, check("Trigger automatically", "auto", () => { st.rate = Math.max(st.rate, 1); warmUp(); }), check("Additive (glow)", "additive", buildSprites), check("Animate", "play"), burstBtn);
    root.append(el("div", { class: "demo-stage" }, canvas), controls, info);
    load("fire");
  }

  const demos = { "sprite-draw": spriteDraw, easing, aabb, camera: cameraFollow, particles: particlePlayground };
  document.querySelectorAll("[data-demo]").forEach((root) => {
    const fn = demos[root.dataset.demo];
    if (fn) { root.classList.add("demo", "demo-ready"); fn(root); }
  });
})();
