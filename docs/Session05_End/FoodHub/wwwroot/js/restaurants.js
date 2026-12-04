// Session 5: Live search + Quick menu (fetch API — نفس اللي اتعلمناه في كورس JavaScript)
(() => {
    const form = document.getElementById("search-form");
    const grid = document.getElementById("restaurant-grid");
    const spinner = document.getElementById("search-spinner");
    if (!form || !grid) return;

    const input = form.querySelector("input[name=q]");
    const category = form.querySelector("input[name=category]").value;
    let timer;
    let controller;              // AbortController: نلغي الـ request القديم لو المستخدم كمّل كتابة

    // (1) Live search — Partial Page Update
    input.addEventListener("input", () => {
        clearTimeout(timer);
        timer = setTimeout(search, 300);       // Debounce: استنى 300ms بعد آخر حرف
    });

    form.addEventListener("submit", e => {     // Enter → نفس البحث من غير reload
        e.preventDefault();
        search();
    });

    async function search() {
        controller?.abort();
        controller = new AbortController();

        const params = new URLSearchParams({ q: input.value.trim() });
        if (category) params.set("category", category);

        spinner.classList.remove("d-none");
        try {
            const res = await fetch(`${form.dataset.searchUrl}?${params}`, {
                headers: { "X-Requested-With": "XMLHttpRequest" },
                signal: controller.signal
            });
            if (!res.ok) throw new Error(res.status);
            grid.innerHTML = await res.text();                        // HTML جاهز من السيرفر (Partial View)
            history.replaceState(null, "", `?${params}`);            // الـ URL يفضل قابل للمشاركة
        } catch (err) {
            if (err.name !== "AbortError") grid.innerHTML = '<div class="alert alert-danger">Search failed.</div>';
        } finally {
            spinner.classList.add("d-none");
        }
    }

    // (2) Quick menu — JSON من الـ Web API، والـ JS هو اللي بيبني الـ HTML
    const modalEl = document.getElementById("quick-menu");
    const list = document.getElementById("quick-menu-list");
    const modal = new bootstrap.Modal(modalEl);

    // Event Delegation: الكروت بتتغيّر مع البحث، فبنسمع على الـ grid نفسه
    grid.addEventListener("click", async e => {
        const btn = e.target.closest(".js-quick-menu");
        if (!btn) return;

        modalEl.querySelector(".modal-title").textContent = btn.dataset.name;
        list.innerHTML = '<li class="list-group-item">Loading...</li>';
        modal.show();

        const res = await fetch(`/api/restaurants/${btn.dataset.id}/menu`);
        const items = res.ok ? await res.json() : [];

        list.replaceChildren(...items.map(item => {
            const li = document.createElement("li");
            li.className = "list-group-item d-flex justify-content-between";
            const name = document.createElement("span");
            name.textContent = (item.isPopular ? "🔥 " : "") + item.name;   // textContent مش innerHTML → آمن من XSS
            const price = document.createElement("strong");
            price.textContent = `${item.price} EGP`;
            li.append(name, price);
            return li;
        }));
        if (items.length === 0) list.innerHTML = '<li class="list-group-item">No items.</li>';
    });
})();
