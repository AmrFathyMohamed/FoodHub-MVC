// S7: لوحة المطبخ — أوردر جديد يظهر فوراً
(async () => {
    const status = document.getElementById("hub-status");

    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/hubs/orders")
        .withAutomaticReconnect()
        .build();

    connection.on("OrderPlaced", o => {
        FoodHub.toast(`🔔 New order ${o.orderNumber} — ${o.restaurant} — ${o.total} EGP`);
        setTimeout(() => location.reload(), 2500);    // أبسط حل: نعيد تحميل الجدول
    });

    connection.onreconnecting(() => { status.textContent = "reconnecting…"; status.className = "badge bg-warning"; });
    connection.onreconnected(async () => {
        await connection.invoke("JoinKitchen");        // بعد reconnect الـ Groups بتضيع → ننضم تاني
        status.textContent = "live"; status.className = "badge bg-success";
    });

    try {
        await connection.start();
        await connection.invoke("JoinKitchen");
        status.textContent = "live"; status.className = "badge bg-success";
    } catch (err) {
        status.textContent = "offline"; status.className = "badge bg-secondary";
        console.warn(err);
    }
})();
