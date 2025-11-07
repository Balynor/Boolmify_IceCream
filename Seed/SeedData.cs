using Bogus;
using Boolmify.Data;
using Boolmify.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Boolmify;

public class SeedData
{
    public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<AppUser>>();
        var config = serviceProvider.GetRequiredService<IConfiguration>();

        string[] roleNames = { "User", "Admin" };
        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole<int>(roleName));
            }
        }

        var adminIdentifier = config["Admin:Identifier"];
        var adminEmail = config["Admin:Email"];
        var adminPassword = config["Admin:Password"];

        if (string.IsNullOrEmpty(adminIdentifier) || string.IsNullOrEmpty(adminEmail) || string.IsNullOrEmpty(adminPassword))
        {
            throw new Exception("⚠️ Admin credentials not configured in secrets!");
        }

        var adminUser = await userManager.Users.FirstOrDefaultAsync(u => u.Identifier == adminIdentifier);
        if (adminUser == null)
        {
            var newAdmin = new AppUser
            {
                UserName = adminIdentifier,
                Email = adminEmail,
                Identifier = adminIdentifier,
                Role = UserRole.Admin,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(newAdmin, adminPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(newAdmin, "Admin");
            }
        }
        else if (string.IsNullOrEmpty(adminUser.Identifier))
        {
            adminUser.Identifier = adminIdentifier;
            await userManager.UpdateAsync(adminUser);
        }
    }

    public static async Task SeedFakeDataAsync(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<ApplicationDBContext>();

        if (await context.Products.AnyAsync())
        {
            return;
        }

        var faker = new Faker("fa");

        var categories = await context.Categories.ToListAsync();
        if (!categories.Any())
        {
            var categoryNames = new[]
            {
                "دسته گل عاشقانه",
                "باکس گل لوکس",
                "گیاهان آپارتمانی",
                "سوپرایز تولد",
                "ترکیب گل و شکلات",
                "گل‌آرایی مینیمال"
            };

            categories = categoryNames
                .Select((name, index) => new Category
                {
                    Name = name,
                    Description = faker.Lorem.Sentence(),
                    IconUrl = $"https://dummyimage.com/96x96/ff8fb1/ffffff&text={index + 1}",
                    ImageUrl = $"https://picsum.photos/seed/category-{index}/600/400"
                })
                .ToList();

            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();
        }

        var occasions = await context.Occasions.ToListAsync();
        if (!occasions.Any())
        {
            var occasionNames = new[]
            {
                "تولد",
                "سالگرد",
                "عشق و رمانتیک",
                "قدردانی",
                "بهبود و عیادت",
                "فارغ‌التحصیلی"
            };

            occasions = occasionNames
                .Select((name, index) => new Occasion
                {
                    Name = name,
                    Description = faker.Lorem.Sentence(),
                    IconUrl = $"https://dummyimage.com/80x80/cba7ff/ffffff&text={index + 1}",
                    ImageUrl = $"https://picsum.photos/seed/occasion-{index}/500/300"
                })
                .ToList();

            await context.Occasions.AddRangeAsync(occasions);
            await context.SaveChangesAsync();
        }

        var addOns = await context.ProductAddOns.ToListAsync();
        if (!addOns.Any())
        {
            var addOnNames = new[]
            {
                "کارت دست‌نویس",
                "شکلات تلخ لوکس",
                "روبان مخملی",
                "شمع معطر کوچک",
                "بادکنک هلیومی",
                "گلدان سرامیکی خاص"
            };

            addOns = addOnNames
                .Select(name => new ProductAddOn
                {
                    ProductAddOnsName = name,
                    Price = faker.Random.Decimal(50000, 350000),
                    Stock = faker.Random.Int(5, 40)
                })
                .ToList();

            await context.ProductAddOns.AddRangeAsync(addOns);
            await context.SaveChangesAsync();
        }

        var categoryIds = categories.Select(c => c.CategoryId).ToList();
        var arrangementTypes = Enum.GetValues<ArrangementType>();
        var productTitles = new[]
        {
            "رزهای یاقوتی",
            "باکس نقره‌ای مهربانی",
            "سوپرایز صبحگاهی",
            "گل‌های گرمسیری",
            "لحظه‌های طلایی",
            "راز شکوفه‌ها",
            "مهرخ گلستان",
            "شکوفه‌های بهار"
        };

        var productFaker = new Faker<Product>("fa")
            .RuleFor(p => p.CategoryId, f => f.PickRandom(categoryIds))
            .RuleFor(p => p.ProductName, f => $"{f.PickRandom(productTitles)} {f.Random.Number(1, 90)}")
            .RuleFor(p => p.Description, f => string.Join(Environment.NewLine, f.Lorem.Paragraphs(2)))
            .RuleFor(p => p.Price, f => f.Random.Decimal(350000, 4500000))
            .RuleFor(p => p.DiscountPrice, (f, p) => f.Random.Bool(0.65f) ? p.Price - f.Random.Decimal(50000, 200000) : null)
            .RuleFor(p => p.StockQuantity, f => f.Random.Int(5, 60))
            .RuleFor(p => p.ArrangementType, f => f.PickRandom(arrangementTypes))
            .RuleFor(p => p.IsActive, f => f.Random.Bool(0.9f))
            .RuleFor(p => p.ViewsCount, f => f.Random.Long(50, 1500))
            .RuleFor(p => p.SalesCount, f => f.Random.Long(10, 400))
            .RuleFor(p => p.Images, (f, p) => new List<ProductImage>
            {
                new()
                {
                    ImageUrl = $"https://picsum.photos/seed/{p.ProductName.Replace(" ", "-")}-primary/900/900",
                    IsPrimary = true,
                    SortOrder = 0
                },
                new()
                {
                    ImageUrl = $"https://picsum.photos/seed/{p.ProductName.Replace(" ", "-")}-alt/900/900",
                    IsPrimary = false,
                    SortOrder = 1
                }
            });

        var products = productFaker.Generate(24);
        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();

        var productAddOnMaps = new List<ProductAddOnMap>();
        var productOccasionMaps = new List<ProductOccasion>();

        foreach (var product in products)
        {
            var addOnSample = faker.Random.Shuffle(addOns).Take(faker.Random.Int(1, 3));
            foreach (var addOn in addOnSample)
            {
                productAddOnMaps.Add(new ProductAddOnMap
                {
                    ProductId = product.ProductId,
                    ProductAddOnId = addOn.ProductAddOnId
                });
            }

            var occasionSample = faker.Random.Shuffle(occasions).Take(faker.Random.Int(1, 2));
            foreach (var occasion in occasionSample)
            {
                productOccasionMaps.Add(new ProductOccasion
                {
                    ProductId = product.ProductId,
                    OccasionId = occasion.OccasionId
                });
            }
        }

        if (productAddOnMaps.Any())
        {
            await context.ProductAddOnMaps.AddRangeAsync(productAddOnMaps);
        }

        if (productOccasionMaps.Any())
        {
            await context.ProductOccasions.AddRangeAsync(productOccasionMaps);
        }

        if (!await context.Banners.AnyAsync())
        {
            var bannerTitles = new[]
            {
                "پیشنهاد ویژه یلدا",
                "ارسال رایگان آخر هفته",
                "کلکسیون گل‌های تازه"
            };

            var banners = bannerTitles
                .Select((title, index) => new Banner
                {
                    Title = title,
                    ImageUrl = $"https://picsum.photos/seed/banner-{index}/1200/400",
                    LinkUrl = "https://boolmify.example/promo",
                    IsActive = true
                })
                .ToList();

            await context.Banners.AddRangeAsync(banners);
        }

        if (!await context.FAQs.AnyAsync())
        {
            var faqPairs = new (string Question, string Answer)[]
            {
                ("چطور می‌توانم سفارش بدهم؟", faker.Lorem.Sentence(12)),
                ("آیا امکان زمان‌بندی ارسال وجود دارد؟", faker.Lorem.Sentence(10)),
                ("محصولات چگونه بسته‌بندی می‌شوند؟", faker.Lorem.Sentence(14))
            };

            var faqs = faqPairs
                .Select(pair => new FAQ
                {
                    Question = pair.Question,
                    Answer = pair.Answer,
                    IsActive = true
                })
                .ToList();

            await context.FAQs.AddRangeAsync(faqs);
        }

        await context.SaveChangesAsync();
    }
}
