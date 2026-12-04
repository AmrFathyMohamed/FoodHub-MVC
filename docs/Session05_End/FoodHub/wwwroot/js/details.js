// Session 5: Load more reviews + Post review بالـ AJAX
(() => {
    const reviews = document.getElementById("reviews");
    const form = document.getElementById("review-form");
    const errors = document.getElementById("review-errors");
    const count = document.getElementById("review-count");

    // (1) Load more: الزرار بيتشال والصفحة الجاية بتتحط مكانه
    reviews.addEventListener("click", async e => {
        const btn = e.target.closest(".js-more-reviews");
        if (!btn) return;
        btn.disabled = true;
        const res = await fetch(btn.dataset.url, { headers: { "X-Requested-With": "XMLHttpRequest" } });
        btn.outerHTML = res.ok ? await res.text() : '<div class="text-danger">Could not load reviews.</div>';
    });

    // (2) Post review: FormData بياخد كل الحقول + __RequestVerificationToken تلقائي
    form.addEventListener("submit", async e => {
        e.preventDefault();
        errors.textContent = "";
        const button = form.querySelector("button[type=submit]");
        button.disabled = true;

        try {
            const res = await fetch(form.action, { method: "POST", body: new FormData(form) });

            if (res.ok) {
                reviews.insertAdjacentHTML("afterbegin", await res.text());   // التقييم الجديد فوق
                count.textContent = Number(count.textContent) + 1;
                form.reset();
            } else if (res.status === 400) {
                const problem = await res.json();                            // ValidationProblemDetails
                errors.textContent = Object.values(problem.errors ?? {}).flat().join(" ");
            } else {
                errors.textContent = `Something went wrong (${res.status}).`;
            }
        } finally {
            button.disabled = false;
        }
    });
})();
