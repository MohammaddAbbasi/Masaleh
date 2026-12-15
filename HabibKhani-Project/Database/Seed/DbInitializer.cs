using CoreApp.Entities;
using CoreApp.Enums;
using CoreApp.Interfaces;
using Database.Context;
using Microsoft.EntityFrameworkCore;

namespace Database.Seed;

public static class DbInitializer
{
    public static async Task InitializeAsync(MasalehDbContext context, IPasswordHasher passwordHasher, CancellationToken ct = default)
    {
        await context.Database.EnsureCreatedAsync(ct);
        await SeedUsersAsync(context, passwordHasher, ct);
        await SeedCategoriesAndProductsAsync(context, ct);
        await SeedEstimationFormulasAsync(context, ct);
        await SeedSampleOrderAsync(context, ct);
    }

    private static async Task SeedUsersAsync(MasalehDbContext context, IPasswordHasher passwordHasher, CancellationToken ct)
    {
        if (await context.Users.AnyAsync(ct))
        {
            return;
        }

        DateTime now = DateTime.UtcNow;

        User admin = new()
        {
            FullName = "مدیر سامانه حبیب‌خانی",
            Email = "admin@masaleh.ir",
            PhoneNumber = "09120000001",
            PasswordHash = passwordHasher.Hash("Admin@1234"),
            Role = UserRole.Admin,
            DefaultAddress = "دفتر مرکزی فروش مصالح ساختمانی حبیب‌خانی",
            IsActive = true,
            CreatedAt = now
        };

        User customer = new()
        {
            FullName = "علی محمدی",
            Email = "user@masaleh.ir",
            PhoneNumber = "09123456789",
            PasswordHash = passwordHasher.Hash("User@1234"),
            Role = UserRole.Customer,
            DefaultAddress = "تهران، خیابان آزادی، کوچه مهر، پلاک ۱۴",
            IsActive = true,
            CreatedAt = now
        };

        context.Users.AddRange(admin, customer);
        await context.SaveChangesAsync(ct);
    }

    private static async Task SeedCategoriesAndProductsAsync(MasalehDbContext context, CancellationToken ct)
    {
        if (!await context.Categories.AnyAsync(ct))
        {
            List<Category> categories = new()
            {
                new Category
                {
                    Name = "سیمان و پودرها",
                    Slug = "cement",
                    Description = "انواع سیمان پرتلند تیپ ۲ و سفید برای بتن‌ریزی، ملات و نما",
                    IconName = "cement",
                    DisplayOrder = 1,
                    IsActive = true
                },
                new Category
                {
                    Name = "آجر و بلوک",
                    Slug = "brick-block",
                    Description = "آجر سفال تیغه، آجر فشاری و بلوک‌های سیمانی سبک پوکه‌ای",
                    IconName = "brick",
                    DisplayOrder = 2,
                    IsActive = true
                },
                new Category
                {
                    Name = "شن و ماسه",
                    Slug = "sand-gravel",
                    Description = "ماسه شسته دوبار شور و شن بادامی استاندارد برای بتن و ملات",
                    IconName = "aggregate",
                    DisplayOrder = 3,
                    IsActive = true
                },
                new Category
                {
                    Name = "گچ و ملات",
                    Slug = "plaster",
                    Description = "گچ سفید میکرونیزه و گچ و خاک آماده برای سفیدکاری و نازک‌کاری",
                    IconName = "plaster",
                    DisplayOrder = 4,
                    IsActive = true
                },
                new Category
                {
                    Name = "کاشی و سرامیک",
                    Slug = "tiles",
                    Description = "سرامیک کف و دیوار به همراه چسب پودری و پودر بندکشی",
                    IconName = "tile",
                    DisplayOrder = 5,
                    IsActive = true
                },
                new Category
                {
                    Name = "آهن‌آلات و میلگرد",
                    Slug = "steel",
                    Description = "میلگرد آجدار استاندارد A3 برای پروژه‌های بتن مسلح",
                    IconName = "steel",
                    DisplayOrder = 6,
                    IsActive = true
                }
            };

            context.Categories.AddRange(categories);
            await context.SaveChangesAsync(ct);
        }

        if (await context.Products.AnyAsync(ct))
        {
            return;
        }

        Dictionary<string, int> cat = await context.Categories
            .AsNoTracking()
            .ToDictionaryAsync(c => c.Slug, c => c.Id, ct);

        DateTime now = DateTime.UtcNow;

        List<Product> products = new()
        {
            CreateProduct(cat["cement"], "CEM-T2-50", "سیمان پرتلند تیپ ۲ تهران", "سیمان تهران", "کیسه ۵۰ کیلویی",
                148_000m, 420, 40, 50m,
                "مناسب برای بتن‌ریزی معمولی، دیوارچینی، سیمان‌کاری و فونداسیون‌های نیمه‌مقاوم در برابر سولفات.",
                "سیمان پرتلند تیپ ۲ تولید کارخانه سیمان تهران مطابق با استاندارد ملی ایران ISIRI 389، دارای حرارت هیدراتاسیون متوسط و مقاومت فشاری بالا در ۲۸ روز.",
                "images/products/cement-type2.svg", true, now,
                ("استاندارد", "ISIRI 389", null),
                ("رده مقاومت", "425-1", "kg/cm²"),
                ("وزن هر کیسه", "50", "کیلوگرم"),
                ("مقاومت ۲۸ روزه", "حداقل 42.5", "MPa")),

            CreateProduct(cat["cement"], "CEM-T2A-50", "سیمان پرتلند تیپ ۲ آبیک", "سیمان آبیک", "کیسه ۵۰ کیلویی",
                142_000m, 310, 40, 50m,
                "سیمان تیپ ۲ اقتصادی و باکیفیت مناسب اسکلت بتنی، ملات‌سازی و پروژه‌های ساختمانی.",
                "سیمان آبیک تیپ ۲ یکی از پرمصرف‌ترین سیمان‌های ساختمانی کشور با گیرش یکنواخت و کارایی مناسب در شرایط آب‌وهوایی معتدل.",
                "images/products/cement-abyek.svg", false, now,
                ("استاندارد", "ISIRI 389", null),
                ("رده مقاومت", "325-1", "kg/cm²"),
                ("وزن هر کیسه", "50", "کیلوگرم"),
                ("مقاومت ۲۸ روزه", "حداقل 32.5", "MPa")),

            CreateProduct(cat["cement"], "CEM-WH-50", "سیمان سفید ممتاز ساوه", "سیمان ساوه", "کیسه ۵۰ کیلویی",
                265_000m, 18, 25, 50m,
                "درجه سفیدی بالا مناسب نماشسته، بندکشی، موزاییک‌سازی و سنگ مصنوعی.",
                "سیمان پرتلند سفید با میزان اکسید آهن بسیار ناچیز و درجه روشنایی بالای ۹۰ درصد جهت کاربردهای تزئینی و نما.",
                "images/products/cement-white.svg", false, now,
                ("استاندارد", "ISIRI 2930", null),
                ("درجه سفیدی", "90+", "درصد"),
                ("وزن هر کیسه", "50", "کیلوگرم"),
                ("مقاومت ۲۸ روزه", "حداقل 40", "MPa")),

            CreateProduct(cat["brick-block"], "BRK-SF10", "آجر سفال تیغه ۱۰×۲۰×۲۰", "سفال اصفهان", "عدد",
                4_200m, 8_500, 1_000, 2.1m,
                "تیغه سفالی سوراخ‌دار درجه یک مناسب دیوارهای جداکننده داخلی ساختمان.",
                "تولیدشده از خاک رس تصفیه‌شده در کوره هافمن، با وزن سبک، ابعاد منظم و چسبندگی مناسب با ملات ماسه‌سیمان و گچ.",
                "images/products/brick-clay10.svg", true, now,
                ("ابعاد", "20 × 20 × 10", "سانتی‌متر"),
                ("استاندارد", "ISIRI 7", null),
                ("وزن تقریبی", "2.1", "کیلوگرم"),
                ("جذب آب", "12 - 16", "درصد")),

            CreateProduct(cat["brick-block"], "BRK-SF15", "آجر سفال تیغه ۱۵×۲۰×۲۰", "سفال اصفهان", "عدد",
                5_900m, 6_000, 800, 3.0m,
                "تیغه سفالی ۱۵ سانتی‌متری مناسب دیوارهای پیرامونی با عایق حرارتی و صوتی بهتر.",
                "سفال دیواری ۱۵ سانتی‌متری مقاوم با سطح شیاردار جهت افزایش درگیری ملات و کاهش انتقال صوت و حرارت.",
                "images/products/brick-clay15.svg", false, now,
                ("ابعاد", "20 × 20 × 15", "سانتی‌متر"),
                ("استاندارد", "ISIRI 7", null),
                ("وزن تقریبی", "3.0", "کیلوگرم"),
                ("جذب آب", "12 - 16", "درصد")),

            CreateProduct(cat["brick-block"], "BRK-FSH", "آجر فشاری درجه یک", "آجر یزد", "عدد",
                3_600m, 12_000, 1_500, 2.3m,
                "آجر رسی فشاری زرد مناسب دیوارهای باربر، کرسی‌چینی و تیغه‌های مقاوم.",
                "آجر فشاری توپر و مقاوم در برابر فشار، پخته‌شده به صورت یکنواخت بدون شوره، مناسب سفت‌کاری و طاق‌زنی.",
                "images/products/brick-solid.svg", false, now,
                ("ابعاد", "21.5 × 10 × 5.5", "سانتی‌متر"),
                ("استاندارد", "ISIRI 7", null),
                ("مقاومت فشاری", "حداقل 10", "MPa"),
                ("نوع", "توپر (گری)", null)),

            CreateProduct(cat["brick-block"], "BLK-CM10", "بلوک سیمانی سبک پوکه‌ای ۱۰", "بلوک سازان البرز", "عدد",
                14_500m, 3_200, 400, 6.2m,
                "بلوک سبک معدنی ۱۰×۲۰×۴۰ مناسب تیغه‌چینی سریع و کاهش بار مرده سازه.",
                "بلوک سیمانی دو جداره ساخته‌شده با پوکه معدنی قروه، سبک، عایق صوت و حرارت و مناسب کاهش مصرف ملات.",
                "images/products/block-10.svg", false, now,
                ("ابعاد", "40 × 20 × 10", "سانتی‌متر"),
                ("استاندارد", "ISIRI 70", null),
                ("وزن تقریبی", "6.2", "کیلوگرم"),
                ("تعداد در مترمربع", "12.5", "عدد")),

            CreateProduct(cat["brick-block"], "BLK-CM15", "بلوک سیمانی سبک پوکه‌ای ۱۵", "بلوک سازان البرز", "عدد",
                19_000m, 2_400, 300, 8.8m,
                "بلوک سیمانی سبک ۱۵ سانتی‌متری مناسب دیوارهای بین واحدها و پیرامونی.",
                "بلوک سبک سه‌جداره با پوکه معدنی، مقاوم در برابر آتش‌سوزی و دارای ابعاد دقیق جهت سرعت بالا در اجرا.",
                "images/products/block-15.svg", true, now,
                ("ابعاد", "40 × 20 × 15", "سانتی‌متر"),
                ("استاندارد", "ISIRI 70", null),
                ("وزن تقریبی", "8.8", "کیلوگرم"),
                ("تعداد در مترمربع", "12.5", "عدد")),

            CreateProduct(cat["brick-block"], "BLK-CM20", "بلوک سیمانی سبک پوکه‌ای ۲۰", "بلوک سازان البرز", "عدد",
                24_500m, 180, 250, 11.4m,
                "بلوک ۲۰ سانتی‌متری مقاوم مناسب محوطه‌سازی، دیوار حیاط و پارکینگ.",
                "بلوک سبک معدنی ۲۰ سانتی‌متری با استحکام بالا و عایق مناسب، ایده‌آل برای دیوارچینی ضخیم و حصارکشی.",
                "images/products/block-20.svg", false, now,
                ("ابعاد", "40 × 20 × 20", "سانتی‌متر"),
                ("استاندارد", "ISIRI 70", null),
                ("وزن تقریبی", "11.4", "کیلوگرم"),
                ("تعداد در مترمربع", "12.5", "عدد")),

            CreateProduct(cat["sand-gravel"], "SND-WSH", "ماسه شسته دوبار شور ۰۶", "معادن شهریار", "متر مکعب",
                480_000m, 95, 15, 1600m,
                "ماسه شسته فاقد خاک رس مناسب تولید بتن استاندارد، سیمان‌کاری و ملات دیوارچینی.",
                "ماسه رودخانه‌ای دانه‌بندی‌شده ۰ تا ۶ میلی‌متر، دوبار شسته‌شده برای کاهش حداکثری لای و افزایش چسبندگی ملات و بتن.",
                "images/products/sand-washed.svg", true, now,
                ("دانه‌بندی", "0 - 6", "میلی‌متر"),
                ("ارزش ماسه‌ای (SE)", "78+", "درصد"),
                ("چگالی ظاهری", "1600", "kg/m³"),
                ("استاندارد", "ISIRI 302", null)),

            CreateProduct(cat["sand-gravel"], "GRV-BDM", "شن بادامی شسته استاندارد", "معادن شهریار", "متر مکعب",
                440_000m, 80, 15, 1550m,
                "شن بادامی شکسته و شسته مناسب ساخت بتن سازه‌ای، فونداسیون و کف‌سازی.",
                "شن بادامی با دانه‌بندی ۱۲ تا ۲۵ میلی‌متر، تمیز و مقاوم در برابر سایش مطابق استاندارد سنگدانه‌های بتن.",
                "images/products/gravel-almond.svg", false, now,
                ("دانه‌بندی", "12 - 25", "میلی‌متر"),
                ("جذب آب", "کمتر از 2", "درصد"),
                ("چگالی ظاهری", "1550", "kg/m³"),
                ("استاندارد", "ISIRI 302", null)),

            CreateProduct(cat["plaster"], "PLS-WHT-40", "گچ سفید میکرونیزه ممتاز", "گچ سمنان", "کیسه ۴۰ کیلویی",
                96_000m, 260, 30, 40m,
                "گچ سفید بسیار نرم و خوش‌کار مناسب سفیدکاری نهایی، ابزارزنی و گچ‌بری.",
                "تولیدشده از سنگ گچ خالص سمنان با دانه‌بندی میکرونیزه (مش بالا)، زمان گیرش مناسب و سطح نهایی کاملاً صاف و سفید.",
                "images/products/plaster-white.svg", false, now,
                ("استاندارد", "ISIRI 269", null),
                ("وزن هر کیسه", "40", "کیلوگرم"),
                ("زمان گیرش اولیه", "8 - 12", "دقیقه"),
                ("مقاومت فشاری", "حداقل 5", "MPa")),

            CreateProduct(cat["plaster"], "PLS-SOL-40", "گچ و خاک آماده ممتاز", "گچ سمنان", "کیسه ۴۰ کیلویی",
                78_000m, 340, 30, 40m,
                "ترکیب استاندارد گچ و خاک رس الک‌شده مناسب زیرسازی گچ‌کاری و شمشه.",
                "مخلوط همگن کارخانه‌ای با نسبت بهینه گچ و خاک رس جهت افزایش زمان کارپذیری، جلوگیری از ترک‌خوردگی و زیرسازی سریع.",
                "images/products/plaster-soil.svg", false, now,
                ("استاندارد", "ISIRI 269", null),
                ("وزن هر کیسه", "40", "کیلوگرم"),
                ("زمان گیرش اولیه", "18 - 25", "دقیقه"),
                ("کاربرد", "آستر و زیرسازی", null)),

            CreateProduct(cat["tiles"], "TIL-CRM-60", "سرامیک کف مات ۶۰×۶۰ طرح بتن", "کاشی الوند", "متر مربع",
                390_000m, 210, 25, 19m,
                "سرامیک پرسلان رکتیفای درجه یک با سطح مات و مقاومت سایشی بالا.",
                "سرامیک کف مدرن طرح بتن روشن، مناسب فضاهای مسکونی، اداری و تجاری با جذب آب بسیار پایین و لبه‌های برش لیزری.",
                "images/products/tile-ceramic.svg", true, now,
                ("ابعاد", "60 × 60", "سانتی‌متر"),
                ("جنس بدنه", "پرسلان لعاب‌دار", null),
                ("درجه کیفی", "درجه 1", null),
                ("جذب آب", "کمتر از 0.5", "درصد")),

            CreateProduct(cat["tiles"], "TIL-GL-20", "چسب پودری کاشی و سرامیک پرقدرت", "پارس شیمی", "کیسه ۲۰ کیلویی",
                215_000m, 140, 20, 20m,
                "چسب پایه سیمانی تقویت‌شده با پلیمر مناسب نصب پرسلان و سرامیک روی کف و دیوار.",
                "چسب پودری C2TE مقاوم در برابر رطوبت و لغزش، با قدرت چسبندگی بسیار بالا مناسب محیط‌های داخلی و سرویس‌های بهداشتی.",
                "images/products/tile-adhesive.svg", false, now,
                ("استاندارد", "EN 12004 (C2TE)", null),
                ("وزن هر کیسه", "20", "کیلوگرم"),
                ("زمان باز ماندن", "30", "دقیقه"),
                ("مصرف تقریبی", "4 - 5", "kg/m²")),

            CreateProduct(cat["tiles"], "TIL-GR-05", "پودر بندکشی ضدآب سفید", "پارس شیمی", "کیسه ۵ کیلویی",
                85_000m, 8, 15, 5m,
                "پودر بندکشی آنتی‌باکتریال و آب‌گریز مناسب درزهای ۲ تا ۶ میلی‌متر.",
                "پودر بندکشی پلیمری مقاوم در برابر شست‌وشو، تغییر رنگ و رشد قارچ، مناسب سرویس‌های بهداشتی، آشپزخانه و کف.",
                "images/products/tile-grout.svg", false, now,
                ("وزن هر کیسه", "5", "کیلوگرم"),
                ("عرض درز مجاز", "2 - 6", "میلی‌متر"),
                ("خاصیت", "ضدآب و ضدشوره", null),
                ("رنگ", "سفید", null)),

            CreateProduct(cat["steel"], "STL-RB14", "میلگرد آجدار A3 سایز ۱۴ ذوب‌آهن", "ذوب‌آهن اصفهان", "شاخه ۱۲ متری",
                565_000m, 150, 25, 14.5m,
                "میلگرد آجدار جناقی سایز ۱۴ استاندارد مناسب تیر، ستون و فونداسیون.",
                "میلگرد آجدار A3 (آج ۴۰۰) تولید کارخانه ذوب‌آهن اصفهان با طول استاندارد ۱۲ متر، استحکام تسلیم بالا و جوش‌پذیری کنترل‌شده.",
                "images/products/rebar-14.svg", true, now,
                ("استاندارد", "ISIRI 3132 (آج 400)", null),
                ("قطر اسمی", "14", "میلی‌متر"),
                ("طول شاخه", "12", "متر"),
                ("وزن تقریبی شاخه", "14.5", "کیلوگرم")),

            CreateProduct(cat["steel"], "STL-RB16", "میلگرد آجدار A3 سایز ۱۶ فولاد", "فولاد کویر", "شاخه ۱۲ متری",
                740_000m, 0, 20, 19.0m,
                "میلگرد آجدار A3 سایز ۱۶ مناسب اعضای سازه‌ای تحت بارهای سنگین.",
                "میلگرد آجدار سایز ۱۶ استاندارد ملی، با تنش تسلیم ۴۰۰ مگاپاسکال و کیفیت سطحی ممتاز مناسب سازه‌های بتنی.",
                "images/products/rebar-16.svg", false, now,
                ("استاندارد", "ISIRI 3132 (آج 400)", null),
                ("قطر اسمی", "16", "میلی‌متر"),
                ("طول شاخه", "12", "متر"),
                ("وزن تقریبی شاخه", "19.0", "کیلوگرم"))
        };

        context.Products.AddRange(products);
        await context.SaveChangesAsync(ct);
    }

    private static Product CreateProduct(
        int categoryId,
        string sku,
        string name,
        string brand,
        string unit,
        decimal price,
        int stock,
        int minAlert,
        decimal? weightKg,
        string shortDesc,
        string desc,
        string imageUrl,
        bool isFeatured,
        DateTime now,
        params (string Name, string Value, string? Unit)[] specs)
    {
        Product product = new()
        {
            CategoryId = categoryId,
            Sku = sku,
            Name = name,
            Brand = brand,
            Unit = unit,
            Price = price,
            StockQuantity = stock,
            MinStockAlert = minAlert,
            WeightKg = weightKg,
            ShortDescription = shortDesc,
            Description = desc,
            ImageUrl = imageUrl,
            IsFeatured = isFeatured,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now
        };

        int order = 0;
        foreach ((string sName, string sVal, string? sUnit) in specs)
        {
            product.Specifications.Add(new ProductSpecification
            {
                Name = sName,
                Value = sVal,
                Unit = sUnit,
                DisplayOrder = ++order
            });
        }

        return product;
    }

    private static async Task SeedEstimationFormulasAsync(MasalehDbContext context, CancellationToken ct)
    {
        if (await context.EstimationFormulas.AnyAsync(ct))
        {
            return;
        }

        Dictionary<string, int> prod = await context.Products
            .AsNoTracking()
            .ToDictionaryAsync(p => p.Sku, p => p.Id, ct);

        int? Ref(string sku) => prod.TryGetValue(sku, out int id) ? id : null;

        List<EstimationFormula> formulas = new()
        {
            // 1. دیوارچینی آجری
            F("brick_wall", "دیوارچینی آجری", "t10", "تیغه سفالی ۱۰ سانتی‌متری", "آجر سفال تیغه ۱۰×۲۰×۲۰", "عدد", 25m, "m2", false, 7m, Ref("BRK-SF10"), "حدود ۲۵ عدد در هر مترمربع"),
            F("brick_wall", "دیوارچینی آجری", "t10", "تیغه سفالی ۱۰ سانتی‌متری", "سیمان پرتلند تیپ ۲", "کیسه ۵۰ کیلویی", 0.16m, "m2", false, 7m, Ref("CEM-T2-50"), "معادل ~۸ کیلوگرم در مترمربع"),
            F("brick_wall", "دیوارچینی آجری", "t10", "تیغه سفالی ۱۰ سانتی‌متری", "ماسه شسته", "متر مکعب", 0.025m, "m2", false, 7m, Ref("SND-WSH"), "برای ملات ماسه‌سیمان ۱:۵"),

            F("brick_wall", "دیوارچینی آجری", "t15", "دیوار سفالی ۱۵ سانتی‌متری", "آجر سفال تیغه ۱۵×۲۰×۲۰", "عدد", 25m, "m2", false, 7m, Ref("BRK-SF15"), "حدود ۲۵ عدد در هر مترمربع"),
            F("brick_wall", "دیوارچینی آجری", "t15", "دیوار سفالی ۱۵ سانتی‌متری", "سیمان پرتلند تیپ ۲", "کیسه ۵۰ کیلویی", 0.24m, "m2", false, 7m, Ref("CEM-T2-50"), "معادل ~۱۲ کیلوگرم در مترمربع"),
            F("brick_wall", "دیوارچینی آجری", "t15", "دیوار سفالی ۱۵ سانتی‌متری", "ماسه شسته", "متر مکعب", 0.038m, "m2", false, 7m, Ref("SND-WSH"), "برای ملات ماسه‌سیمان"),

            F("brick_wall", "دیوارچینی آجری", "t20", "دیوار ۲۰ سانتی‌متری آجر فشاری", "آجر فشاری درجه یک", "عدد", 95m, "m2", false, 8m, Ref("BRK-FSH"), "دیوار یک‌آجره (حدود ۹۵ عدد/m²)"),
            F("brick_wall", "دیوارچینی آجری", "t20", "دیوار ۲۰ سانتی‌متری آجر فشاری", "سیمان پرتلند تیپ ۲", "کیسه ۵۰ کیلویی", 0.45m, "m2", false, 8m, Ref("CEM-T2-50"), "معادل ~۲۲.۵ کیلوگرم در مترمربع"),
            F("brick_wall", "دیوارچینی آجری", "t20", "دیوار ۲۰ سانتی‌متری آجر فشاری", "ماسه شسته", "متر مکعب", 0.070m, "m2", false, 8m, Ref("SND-WSH"), "ملات بندکشی و بستر"),

            // 2. دیوارچینی بلوک سیمانی
            F("block_wall", "دیوارچینی بلوک سیمانی", "b10", "بلوک سبک ۱۰×۲۰×۴۰", "بلوک سیمانی سبک ۱۰", "عدد", 12.5m, "m2", false, 5m, Ref("BLK-CM10"), "۱۲.۵ عدد در هر مترمربع"),
            F("block_wall", "دیوارچینی بلوک سیمانی", "b10", "بلوک سبک ۱۰×۲۰×۴۰", "سیمان پرتلند تیپ ۲", "کیسه ۵۰ کیلویی", 0.15m, "m2", false, 5m, Ref("CEM-T2-50"), "معادل ~۷.۵ کیلوگرم در مترمربع"),
            F("block_wall", "دیوارچینی بلوک سیمانی", "b10", "بلوک سبک ۱۰×۲۰×۴۰", "ماسه شسته", "متر مکعب", 0.024m, "m2", false, 5m, Ref("SND-WSH"), null),

            F("block_wall", "دیوارچینی بلوک سیمانی", "b15", "بلوک سبک ۱۵×۲۰×۴۰", "بلوک سیمانی سبک ۱۵", "عدد", 12.5m, "m2", false, 5m, Ref("BLK-CM15"), "۱۲.۵ عدد در هر مترمربع"),
            F("block_wall", "دیوارچینی بلوک سیمانی", "b15", "بلوک سبک ۱۵×۲۰×۴۰", "سیمان پرتلند تیپ ۲", "کیسه ۵۰ کیلویی", 0.22m, "m2", false, 5m, Ref("CEM-T2-50"), "معادل ~۱۱ کیلوگرم در مترمربع"),
            F("block_wall", "دیوارچینی بلوک سیمانی", "b15", "بلوک سبک ۱۵×۲۰×۴۰", "ماسه شسته", "متر مکعب", 0.035m, "m2", false, 5m, Ref("SND-WSH"), null),

            F("block_wall", "دیوارچینی بلوک سیمانی", "b20", "بلوک سبک ۲۰×۲۰×۴۰", "بلوک سیمانی سبک ۲۰", "عدد", 12.5m, "m2", false, 5m, Ref("BLK-CM20"), "۱۲.۵ عدد در هر مترمربع"),
            F("block_wall", "دیوارچینی بلوک سیمانی", "b20", "بلوک سبک ۲۰×۲۰×۴۰", "سیمان پرتلند تیپ ۲", "کیسه ۵۰ کیلویی", 0.28m, "m2", false, 5m, Ref("CEM-T2-50"), "معادل ~۱۴ کیلوگرم در مترمربع"),
            F("block_wall", "دیوارچینی بلوک سیمانی", "b20", "بلوک سبک ۲۰×۲۰×۴۰", "ماسه شسته", "متر مکعب", 0.045m, "m2", false, 5m, Ref("SND-WSH"), null),

            // 3. بتن‌ریزی (بر حسب ۱ متر مکعب)
            F("concrete", "بتن‌ریزی", "g250", "عیار ۲۵۰ (بتن مگر / غیرسازه‌ای)", "سیمان پرتلند تیپ ۲", "کیسه ۵۰ کیلویی", 5.0m, "m3", false, 5m, Ref("CEM-T2-50"), "۲۵۰ کیلوگرم در مترمکعب"),
            F("concrete", "بتن‌ریزی", "g250", "عیار ۲۵۰ (بتن مگر / غیرسازه‌ای)", "ماسه شسته", "متر مکعب", 0.55m, "m3", false, 5m, Ref("SND-WSH"), null),
            F("concrete", "بتن‌ریزی", "g250", "عیار ۲۵۰ (بتن مگر / غیرسازه‌ای)", "شن بادامی شسته", "متر مکعب", 0.78m, "m3", false, 5m, Ref("GRV-BDM"), null),

            F("concrete", "بتن‌ریزی", "g300", "عیار ۳۰۰ (معمولی)", "سیمان پرتلند تیپ ۲", "کیسه ۵۰ کیلویی", 6.0m, "m3", false, 5m, Ref("CEM-T2-50"), "۳۰۰ کیلوگرم در مترمکعب"),
            F("concrete", "بتن‌ریزی", "g300", "عیار ۳۰۰ (معمولی)", "ماسه شسته", "متر مکعب", 0.52m, "m3", false, 5m, Ref("SND-WSH"), null),
            F("concrete", "بتن‌ریزی", "g300", "عیار ۳۰۰ (معمولی)", "شن بادامی شسته", "متر مکعب", 0.76m, "m3", false, 5m, Ref("GRV-BDM"), null),

            F("concrete", "بتن‌ریزی", "g350", "عیار ۳۵۰ (سازه‌ای)", "سیمان پرتلند تیپ ۲", "کیسه ۵۰ کیلویی", 7.0m, "m3", false, 5m, Ref("CEM-T2-50"), "۳۵۰ کیلوگرم در مترمکعب"),
            F("concrete", "بتن‌ریزی", "g350", "عیار ۳۵۰ (سازه‌ای)", "ماسه شسته", "متر مکعب", 0.48m, "m3", false, 5m, Ref("SND-WSH"), null),
            F("concrete", "بتن‌ریزی", "g350", "عیار ۳۵۰ (سازه‌ای)", "شن بادامی شسته", "متر مکعب", 0.74m, "m3", false, 5m, Ref("GRV-BDM"), null),

            F("concrete", "بتن‌ریزی", "g400", "عیار ۴۰۰ (پرمقاومت)", "سیمان پرتلند تیپ ۲", "کیسه ۵۰ کیلویی", 8.0m, "m3", false, 5m, Ref("CEM-T2-50"), "۴۰۰ کیلوگرم در مترمکعب"),
            F("concrete", "بتن‌ریزی", "g400", "عیار ۴۰۰ (پرمقاومت)", "ماسه شسته", "متر مکعب", 0.45m, "m3", false, 5m, Ref("SND-WSH"), null),
            F("concrete", "بتن‌ریزی", "g400", "عیار ۴۰۰ (پرمقاومت)", "شن بادامی شسته", "متر مکعب", 0.72m, "m3", false, 5m, Ref("GRV-BDM"), null),

            // 4. گچ و خاک و سفیدکاری (بر حسب m² × cm ضخامت)
            F("plaster", "گچ‌کاری (گچ و خاک + سفید)", "standard", "اجرای کامل آستر و رویه", "گچ و خاک آماده", "کیسه ۴۰ کیلویی", 0.20m, "m2", true, 8m, Ref("PLS-SOL-40"), "ضریب به ازای هر مترمربع و هر ۱ سانتی‌متر ضخامت"),
            F("plaster", "گچ‌کاری (گچ و خاک + سفید)", "standard", "اجرای کامل آستر و رویه", "گچ سفید میکرونیزه", "کیسه ۴۰ کیلویی", 0.06m, "m2", true, 8m, Ref("PLS-WHT-40"), "لایه رویه سفیدکاری"),

            // 5. سیمان‌کاری (بر حسب m² × cm ضخامت)
            F("cement_render", "سیمان‌کاری (آستر و رویه)", "standard", "ملات ماسه‌سیمان استاندارد", "سیمان پرتلند تیپ ۲", "کیسه ۵۰ کیلویی", 0.10m, "m2", true, 7m, Ref("CEM-T2-50"), "معادل ~۵ کیلوگرم در هر m²·cm"),
            F("cement_render", "سیمان‌کاری (آستر و رویه)", "standard", "ملات ماسه‌سیمان استاندارد", "ماسه شسته", "متر مکعب", 0.012m, "m2", true, 7m, Ref("SND-WSH"), "به ازای هر m²·cm ضخامت"),

            // 6. کاشی و سرامیک‌کاری
            F("tiling", "کاشی و سرامیک‌کاری", "glue", "نصب با چسب پودری", "سرامیک / کاشی", "متر مربع", 1.00m, "m2", false, 10m, Ref("TIL-CRM-60"), "پیشنهاد پرت برشکاری ۱۰٪"),
            F("tiling", "کاشی و سرامیک‌کاری", "glue", "نصب با چسب پودری", "چسب پودری سرامیک", "کیسه ۲۰ کیلویی", 0.25m, "m2", false, 10m, Ref("TIL-GL-20"), "حدود ۵ کیلوگرم در مترمربع"),
            F("tiling", "کاشی و سرامیک‌کاری", "glue", "نصب با چسب پودری", "پودر بندکشی ضدآب", "کیسه ۵ کیلویی", 0.10m, "m2", false, 10m, Ref("TIL-GR-05"), "حدود ۰.۵ کیلوگرم در مترمربع"),

            F("tiling", "کاشی و سرامیک‌کاری", "mortar", "نصب با ملات ماسه‌سیمان", "سرامیک / کاشی", "متر مربع", 1.00m, "m2", false, 10m, Ref("TIL-CRM-60"), "پیشنهاد پرت برشکاری ۱۰٪"),
            F("tiling", "کاشی و سرامیک‌کاری", "mortar", "نصب با ملات ماسه‌سیمان", "سیمان پرتلند تیپ ۲", "کیسه ۵۰ کیلویی", 0.24m, "m2", false, 10m, Ref("CEM-T2-50"), "معادل ~۱۲ کیلوگرم در مترمربع"),
            F("tiling", "کاشی و سرامیک‌کاری", "mortar", "نصب با ملات ماسه‌سیمان", "ماسه شسته", "متر مکعب", 0.04m, "m2", false, 10m, Ref("SND-WSH"), "برای بستر ملات ~۳ تا ۴ سانت"),
            F("tiling", "کاشی و سرامیک‌کاری", "mortar", "نصب با ملات ماسه‌سیمان", "پودر بندکشی ضدآب", "کیسه ۵ کیلویی", 0.10m, "m2", false, 10m, Ref("TIL-GR-05"), "حدود ۰.۵ کیلوگرم در مترمربع")
        };

        context.EstimationFormulas.AddRange(formulas);
        await context.SaveChangesAsync(ct);
    }

    private static EstimationFormula F(
        string opCode,
        string opTitle,
        string variantKey,
        string variantLabel,
        string materialName,
        string unit,
        decimal qtyPerUnit,
        string baseInputUnit,
        bool scalesWithThickness,
        decimal defaultWaste,
        int? productId,
        string? notes) => new()
    {
        OperationCode = opCode,
        OperationTitle = opTitle,
        VariantKey = variantKey,
        VariantLabel = variantLabel,
        MaterialName = materialName,
        Unit = unit,
        QuantityPerUnit = qtyPerUnit,
        BaseInputUnit = baseInputUnit,
        ScalesWithThickness = scalesWithThickness,
        DefaultWastePercent = defaultWaste,
        ProductId = productId,
        Notes = notes,
        IsActive = true
    };

    private static async Task SeedSampleOrderAsync(MasalehDbContext context, CancellationToken ct)
    {
        if (await context.Orders.AnyAsync(ct))
        {
            return;
        }

        User? customer = await context.Users.FirstOrDefaultAsync(u => u.Email == "user@masaleh.ir", ct);
        Product? cement = await context.Products.FirstOrDefaultAsync(p => p.Sku == "CEM-T2-50", ct);
        Product? brick = await context.Products.FirstOrDefaultAsync(p => p.Sku == "BRK-SF10", ct);

        if (customer is null || cement is null || brick is null)
        {
            return;
        }

        DateTime created = DateTime.UtcNow.AddDays(-2);
        decimal line1 = cement.Price * 20;
        decimal line2 = brick.Price * 500;
        decimal subTotal = line1 + line2;
        decimal shipping = 450_000m;

        Order sample = new()
        {
            OrderNumber = "MSL-1405-1001",
            UserId = customer.Id,
            Status = OrderStatus.Confirmed,
            PaymentMethod = PaymentMethod.CashOnDelivery,
            SubTotal = subTotal,
            ShippingCost = shipping,
            TotalAmount = subTotal + shipping,
            ReceiverName = customer.FullName,
            ReceiverPhone = customer.PhoneNumber,
            Province = "تهران",
            City = "تهران",
            ShippingAddress = customer.DefaultAddress ?? "تهران، خیابان آزادی، پلاک ۱۴",
            PostalCode = "1458812345",
            CustomerNote = "لطفاً هماهنگی تخلیه در نوبت صبح انجام شود.",
            AdminNote = "سفارش نمونه برای آزمایش سامانه.",
            CreatedAt = created,
            UpdatedAt = created.AddHours(2),
            Items = new List<OrderItem>
            {
                new()
                {
                    ProductId = cement.Id,
                    ProductName = cement.Name,
                    ProductSku = cement.Sku,
                    Unit = cement.Unit,
                    UnitPrice = cement.Price,
                    Quantity = 20,
                    LineTotal = line1
                },
                new()
                {
                    ProductId = brick.Id,
                    ProductName = brick.Name,
                    ProductSku = brick.Sku,
                    Unit = brick.Unit,
                    UnitPrice = brick.Price,
                    Quantity = 500,
                    LineTotal = line2
                }
            }
        };

        context.Orders.Add(sample);
        await context.SaveChangesAsync(ct);
    }
}
