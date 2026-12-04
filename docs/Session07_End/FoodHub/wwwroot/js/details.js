// Session 5 + 6: Load more reviews + Post review + Add to cart
(() => {
    const reviews = document.getElementById("reviews");
    const form = document.getElementById("review-form");       // ممكن يكون null لو مش عامل Login
    const errors = document.getElementById("review-errors");
    const count = document.getElementById("review-count");

    // (1) Load more reviews
    reviews.addEventListener("click", async e => {
        const btn = e.target.closest(".js-more-reviews");
        if (!btn) return;
        btn.disabled = true;
        const res = await fetch(btn.dataset.url, { headers: { "X-Requested-With": "XMLHttpRequest" } });
        btn.outerHTML = res.ok ? await res.text() : '<div class="text-danger">Could not load reviews.</div>';
    });

    // (2) Post review (FormData → فيه __RequestVerificationToken تلقائي)
    form?.addEventListener("submit", async e => {
        e.preventDefault();
        errors.textContent = "";
        const button = form.querySelector("button[type=submit]");
        button.disabled = true;

        try {
            const res = await fetch(form.action, {
                method: "POST",
                body: new FormData(form),
                headers: { "X-Requested-With": "XMLHttpRequest" }      // عشان الـ 401 بدل redirect
            });

            if (res.ok) {
                reviews.insertAdjacentHTML("afterbegin", await res.text());
                count.textContent = Number(count.textContent) + 1;
                form.reset();
            } else if (res.status === 400) {
                const problem = await res.json();
                errors.textContent = Object.values(problem.errors ?? {}).flat().join(" ");
            } else if (res.status === 401) {
                location.href = `/account/login?returnUrl=${encodeURIComponent(location.pathname)}`;
            } else {
                errors.textContent = `Something went wrong (${res.status}).`;
            }
        } finally {
            button.disabled = false;
        }
    });

    // (3) Add to cart — JSON body + Anti-Forgery في Header
    document.addEventListener("click", async e => {
        const btn = e.target.closest(".js-add-to-cart");
        if (!btn) return;
        btn.disabled = true;
        try {
            await addToCart(Number(btn.dataset.id), false);
        } finally {
            btn.disabled = false;
        }
    });

    async function addToCart(menuItemId, replace) {
        const res = await fetch("/cart/add", {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
                "X-Requested-With": "XMLHttpRequest",
                "RequestVerificationToken": FoodHub.antiForgeryToken()   // ← AutoValidateAntiforgeryToken بيدوّر هنا
            },
            body: JSON.stringify({ menuItemId, quantity: 1, replace })
        });
        const data = await res.json().catch(() => ({}));

        if (res.ok) {
            FoodHub.setCartCount(data.count);
            FoodHub.toast(data.message);
        } else if (res.status === 409 && confirm(data.message)) {          // كارت من مطعم تاني
            await addToCart(menuItemId, true);
        } else if (res.status !== 409) {
            FoodHub.toast(data.message ?? `Error ${res.status}`);
        }
    }
})();
