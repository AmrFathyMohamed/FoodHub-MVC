// S6: أدوات مشتركة لكل الصفحات (window.FoodHub)
window.FoodHub = (() => {
    const badge = document.getElementById("cart-count");

    // Cart badge بيتجاب بالـ AJAX — مش من السيرفر في الـ Layout
    // ليه؟ الصفحات المتكيّشة (Output Cache) هتعرض عدد كارت زائر تاني! (Donut-hole caching)
    function setCartCount(count) {
        if (!badge) return;
        badge.textContent = count;
        badge.classList.toggle("d-none", !count);
    }

    async function refreshCart() {
        try {
            const res = await fetch("/cart/summary", { headers: { "X-Requested-With": "XMLHttpRequest" } });
            if (res.ok) setCartCount((await res.json()).count);
        } catch { /* مش مشكلة لو فشل */ }
    }

    function toast(message) {
        const el = document.getElementById("fh-toast");
        if (!el) return alert(message);
        el.querySelector(".toast-body").textContent = message;
        bootstrap.Toast.getOrCreateInstance(el).show();
    }

    // الـ Anti-Forgery Token من أي hidden input في الصفحة (@Html.AntiForgeryToken أو أي <form method=post>)
    function antiForgeryToken() {
        return document.querySelector("input[name=__RequestVerificationToken]")?.value ?? "";
    }

    refreshCart();
    return { setCartCount, refreshCart, toast, antiForgeryToken };
})();
