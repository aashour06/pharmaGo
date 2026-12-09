using Microsoft.AspNetCore.Mvc;
using El_project.Models;

namespace El_project.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var products = new List<Home>
            {
                new Home
                {
                    Id = 1,
                    Name = "Vitamin C 1000mg",
                    CategorySlug = "vitamins",
                    CategoryDisplay = "VITAMINS",
                    Price = 12.50m,
                    BadgeText = "BESTSELLER",
                    BadgeClass = "",
                    ImageBgClass = "vitamin-art",
                    ArtHtml = "<div class='pack vitamin-pack'><small>DAILY HEALTH</small><strong>VITAMIN C</strong><span>1000 mg</span><small>60 TABLETS</small></div>",
                    Stars = "★★★★★",
                    ReviewsCount = 124
                },
                new Home
                {
                    Id = 2,
                    Name = "Daily Care Moisturizer",
                    CategorySlug = "personal-care",
                    CategoryDisplay = "PERSONAL CARE",
                    Price = 18.00m,
                    BadgeText = "NEW",
                    BadgeClass = "new-badge",
                    ImageBgClass = "care-art",
                    ArtHtml = "<div class='bottle'><span>MEDICARE</span><strong>DAILY<br />CARE</strong><small>MOISTURIZER</small></div>",
                    Stars = "★★★★★",
                    ReviewsCount = 86
                },
                new Home
                {
                    Id = 3,
                    Name = "Digital Thermometer",
                    CategorySlug = "medical",
                    CategoryDisplay = "MEDICAL DEVICES",
                    Price = 15.99m,
                    BadgeText = "",
                    BadgeClass = "",
                    ImageBgClass = "medical-art",
                    ArtHtml = "<div class='device'><div class='device-screen'>36.6°</div><div class='device-tip'></div></div>",
                    Stars = "★★★★☆",
                    ReviewsCount = 53
                },
                new Home
                {
                    Id = 4,
                    Name = "Omega 3 Capsules",
                    CategorySlug = "vitamins",
                    CategoryDisplay = "VITAMINS",
                    Price = 22.00m,
                    BadgeText = "",
                    BadgeClass = "",
                    ImageBgClass = "omega-art",
                    ArtHtml = "<div class='pack omega-pack'><small>HEALTH & WELLNESS</small><strong>OMEGA 3</strong><span>1000 mg</span><small>SOFTGELS</small></div>",
                    Stars = "★★★★★",
                    ReviewsCount = 97
                },
                new Home
                {
                    Id = 5,
                    Name = "Hand Sanitizer",
                    CategorySlug = "personal-care",
                    CategoryDisplay = "PERSONAL CARE",
                    Price = 6.50m,
                    BadgeText = "",
                    BadgeClass = "",
                    ImageBgClass = "sanitizer-art",
                    ArtHtml = "<div class='sanitizer-bottle'><span>MEDICARE</span><strong>HAND<br />SANITIZER</strong><small>100 ML</small></div>",
                    Stars = "★★★★☆",
                    ReviewsCount = 42
                },
                new Home
                {
                    Id = 6,
                    Name = "Blood Pressure Monitor",
                    CategorySlug = "medical",
                    CategoryDisplay = "MEDICAL DEVICES",
                    Price = 45.00m,
                    BadgeText = "",
                    BadgeClass = "",
                    ImageBgClass = "pressure-art",
                    ArtHtml = "<div class='monitor'><div class='monitor-screen'><small>SYS</small><strong>120</strong><small>mmHg</small></div><div class='monitor-button'></div></div>",
                    Stars = "★★★★★",
                    ReviewsCount = 68
                }
            };

            return View(products);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}