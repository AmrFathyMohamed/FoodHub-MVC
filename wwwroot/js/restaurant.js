(() => {
    const form = document.getElementById("search-form");
    const grid = document.getElementById("restaurant-grid");
    const spinner = document.getElementById("search-spinner");
    if (!form || !grid) {
        return;
    }
    const input = form.querySelector("input[name=q]");
    const category = form.querySelector("input[name=category]").value;
    let timer;
    let controller;

    input.addEventListener("input", () => {
        clearTimeout(timer);
        timer = setTimeout(search, 300);
    });

    form.addEventListener("submit", e => {
        e.preventDefault();
        search();
    });

    async function search() {
        controller?.abort();
        controller = new AbortController();

        const params = new URLSearchParams({ q: input.value.trim() });
        if (category) {
            params.set({ "category": category });
        }

        spinner.classList.remove("d-none");

        try {
            const res = await fetch(
                `${form.dataset.searchUrl}?${params}`, {
                headers: { "X-Requested-With": "XMLHttpResquest" },
                signal: controller.signal
            });
            if (!res.ok) throw new Error(res.status);
            grid.innerHTML = await res.text();
            history.replaceState(null, "", `?${params}`);
        } catch (err) {
            if (err.name !== "AbourtError") {
                grid.innerHTML = '<div class="alert alert-danger">Search Failed</div>';
            }
        } finally {
            spinner.classList.add("d-none");
        }
    }
})();