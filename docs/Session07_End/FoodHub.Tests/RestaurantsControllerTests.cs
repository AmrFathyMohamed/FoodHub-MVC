using FoodHub.Controllers;
using FoodHub.Interfaces;
using FoodHub.Models;
using FoodHub.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace FoodHub.Tests;

// Unit Tests للـ Controller: بنديله Test Doubles (Mocks) بدل الـ Repository الحقيقي
public class RestaurantsControllerTests
{
    private readonly Mock<IRestaurantRepository> _repo = new();
    private readonly Mock<ICurrencyService> _currency = new();

    private RestaurantsController CreateController()
    {
        _currency
            .Setup(c => c.GetEgpToUsdRateAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(0.02m);

        // "Specifying the correct context": الـ Controller بيستخدم HttpContext.RequestAborted
        // في الـ Test مفيش request حقيقي → نديله DefaultHttpContext
        return new RestaurantsController(_repo.Object, _currency.Object)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };
    }

    [Fact]
    public async Task Details_UnknownSlug_ReturnsNotFound()
    {
        _repo.Setup(r => r.GetBySlugAsync("nope", It.IsAny<CancellationToken>()))
             .ReturnsAsync((Restaurant?)null);
        var controller = CreateController();

        var result = await controller.Details("nope");

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Details_ExistingSlug_ReturnsViewWithRestaurantAndUsdRate()
    {
        var restaurant = new Restaurant { Id = 2, Name = "Pizza Corner", Slug = "pizza-corner" };
        _repo.Setup(r => r.GetBySlugAsync("pizza-corner", It.IsAny<CancellationToken>()))
             .ReturnsAsync(restaurant);
        var controller = CreateController();

        var result = await controller.Details("pizza-corner");

        var view = Assert.IsType<ViewResult>(result);
        Assert.Same(restaurant, view.Model);
        Assert.Equal(0.02m, view.ViewData["UsdRate"]);
    }

    [Fact]
    public async Task Index_PassesTheFiltersToTheRepository()
    {
        _repo.Setup(r => r.GetCategoriesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new List<Category>());
        _repo.Setup(r => r.FilterAsync(It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
             .ReturnsAsync(new List<Restaurant>());
        var controller = CreateController();

        await controller.Index("pizza", "corner");

        // Verify: اتأكد إن الـ Controller نادى الـ Repository بالقيم الصح مرة واحدة
        _repo.Verify(r => r.FilterAsync("pizza", "corner", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Search_ReturnsTheGridPartialOnly()
    {
        _repo.Setup(r => r.FilterAsync(null, "piz", It.IsAny<CancellationToken>()))
             .ReturnsAsync(new List<Restaurant> { new() { Name = "Pizza Corner" } });
        var controller = CreateController();

        var result = await controller.Search(null, "piz");

        var partial = Assert.IsType<PartialViewResult>(result);
        Assert.Equal("_RestaurantGrid", partial.ViewName);
        Assert.Single(Assert.IsAssignableFrom<List<Restaurant>>(partial.Model));
    }
}
