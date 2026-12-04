using FoodHub.Models;

namespace FoodHub.Services;

public interface ICartService
{
    Cart Get();
    void Save(Cart cart);
    void Clear();
}
