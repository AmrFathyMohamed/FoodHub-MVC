// S7: العميل بيتابع الأوردر لحظياً (SignalR)
(async () => {
    const badge = document.getElementById("order-status");
    if (!badge) return;
    const orderId = Number(badge.dataset.orderId);

    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/hubs/orders")              // نفس الـ Cookie بتاعة Login بتتبعت تلقائياً
        .withAutomaticReconnect()
        .build();

    // السيرفر بيبعت "StatusChanged" → الـ handler ده بيشتغل
    connection.on("StatusChanged", e => {
        if (e.id !== orderId) return;
        badge.textContent = e.status;
        badge.classList.add("fh-pulse");
        setTimeout(() => badge.classList.remove("fh-pulse"), 1500);
        FoodHub.toast(`Your order is now: ${e.status}`);
    });

    // بعد أي reconnect الـ Groups بتضيع → لازم ننضم تاني
    connection.onreconnected(() => connection.invoke("JoinOrder", orderId));

    try {
        await connection.start();
        await connection.invoke("JoinOrder", orderId);
    } catch (err) {
        console.warn("Live tracking unavailable", err);
    }
})();
