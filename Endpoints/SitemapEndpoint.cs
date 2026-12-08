using System.Xml.Linq;
using FoodHub.Data;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.Endpoints;

// Endpoint بيرجّع XML مش HTML — البديل الحديث لـ HTTP Handler (.ashx)
// GET /sitemap.xml → Google بيقراه عشان يعرف كل صفحات الموقع (SEO — Phase 1)
public static class SitemapEndpoint
{
    private static readonly XNamespace Ns = "http://www.sitemaps.org/schemas/sitemap/0.9";

    // الـ parameters بتتحقن تلقائي (HttpContext + DbContext + LinkGenerator من الـ DI)
    public static async Task<IResult> HandleAsync(HttpContext http, AppDbContext db, LinkGenerator links)
    {
        var categories = await db.Categories.AsNoTracking().OrderBy(c => c.Id).Select(c => c.Slug).ToListAsync();
        var restaurants = await db.Restaurants.AsNoTracking().OrderBy(r => r.Id).Select(r => r.Slug).ToListAsync();

        string Absolute(string? path) => $"{http.Request.Scheme}://{http.Request.Host}{path}";

        // LinkGenerator بيبني الـ URLs من نفس الـ routes → لو غيّرنا /r/ بكرة الـ sitemap يتغير لوحده
        var urls = new List<string>
        {
            Absolute("/"),
            Absolute(links.GetPathByAction("Index", "Restaurants", new { area = "" }))
        };
        urls.AddRange(categories.Select(c => Absolute(links.GetPathByAction("Index", "Restaurants", new { area = "", category = c }))));
        urls.AddRange(restaurants.Select(s => Absolute(links.GetPathByAction("Details", "Restaurants", new { area = "", slug = s }))));

        var xml = new XDocument(
            new XDeclaration("1.0", "utf-8", null),
            new XElement(Ns + "urlset", urls.Select(u => new XElement(Ns + "url", new XElement(Ns + "loc", u)))));

        return Results.Content(xml.Declaration + Environment.NewLine + xml.Root, "application/xml");
    }
}
