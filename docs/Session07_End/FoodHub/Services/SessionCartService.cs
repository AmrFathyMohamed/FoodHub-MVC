using FoodHub.Extensions;
using FoodHub.Models;

namespace FoodHub.Services;

// State Management: الكارت عايش في الـ Session (على السيرفر) — والمتصفح معاه Cookie فيها الـ Session Id بس
public class SessionCartService : ICartService
{
    private const string Key = "cart";
    private readonly IHttpContextAccessor _accessor;

    public SessionCartService(IHttpContextAccessor accessor)
    {
        _accessor = accessor;
    }

    private ISession Session => _accessor.HttpContext?.Session
        ?? throw new InvalidOperationException("Session is not available. Did you call app.UseSession()?");

    public Cart Get() => Session.GetObject<Cart>(Key) ?? new Cart();

    public void Save(Cart cart) => Session.SetObject(Key, cart);

    public void Clear() => Session.Remove(Key);
}
