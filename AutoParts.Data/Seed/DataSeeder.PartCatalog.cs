using AutoParts.Core.Entities.Localization;
using AutoParts.Core.Entities.Parts;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Data.Seed;

/// <summary>
/// Part catalog master seed: top-level categories, subcategories, AZ/RU/EN
/// name translations (DB-driven via EntityTranslations, never frontend
/// resource files), and search aliases including common translit spellings.
/// Subcategory slugs are globally unique in this dataset so re-running the
/// seed updates names/parents in place without duplicating rows.
/// </summary>
public partial class DataSeeder
{
    private sealed record CategorySeed(string Slug, string Az, string Ru, string En, int Order);

    private sealed record SubCategorySeed(
        string CategorySlug,
        string Slug,
        string Az,
        string Ru,
        string En,
        string[] AzAliases,
        string[] RuAliases,
        string[] EnAliases);

    private async Task SeedPartCatalogAsync(CancellationToken cancellationToken)
    {
        var categories = await SeedPartCategoriesAsync(cancellationToken);
        var subCategories = await SeedPartSubCategoriesAsync(categories, cancellationToken);
        await SeedPartCatalogTranslationsAsync(categories, subCategories, cancellationToken);
        await SeedPartAliasesAsync(subCategories, cancellationToken);
    }

    private async Task<Dictionary<string, PartCategory>> SeedPartCategoriesAsync(CancellationToken cancellationToken)
    {
        var existing = await _context.PartCategories
            .ToDictionaryAsync(category => category.Slug, cancellationToken);

        foreach (var seed in CategorySeeds())
        {
            if (existing.TryGetValue(seed.Slug, out var category))
            {
                category.Name = seed.Az;
                category.DisplayOrder = seed.Order;
                category.IsActive = true;
                continue;
            }

            var created = new PartCategory
            {
                Name = seed.Az,
                Slug = seed.Slug,
                DisplayOrder = seed.Order,
                IsActive = true
            };

            await _context.PartCategories.AddAsync(created, cancellationToken);
            existing[seed.Slug] = created;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return existing;
    }

    private async Task<Dictionary<string, PartSubCategory>> SeedPartSubCategoriesAsync(
        IReadOnlyDictionary<string, PartCategory> categories,
        CancellationToken cancellationToken)
    {
        // Subcategories are matched by slug globally. When the canonical parent
        // category changes between seed versions (e.g. "far" moved from body to
        // lighting), the existing row is re-parented instead of duplicated.
        var existing = new Dictionary<string, PartSubCategory>();
        foreach (var subCategory in await _context.PartSubCategories.ToListAsync(cancellationToken))
            existing.TryAdd(subCategory.Slug, subCategory);

        var order = new Dictionary<string, int>();

        foreach (var seed in SubCategorySeeds())
        {
            if (!categories.TryGetValue(seed.CategorySlug, out var category))
                continue;

            order[seed.CategorySlug] = order.TryGetValue(seed.CategorySlug, out var current) ? current + 1 : 1;

            if (existing.TryGetValue(seed.Slug, out var subCategory))
            {
                subCategory.PartCategoryId = category.Id;
                subCategory.Name = seed.Az;
                subCategory.DisplayOrder = order[seed.CategorySlug];
                subCategory.IsActive = true;
                continue;
            }

            var created = new PartSubCategory
            {
                PartCategoryId = category.Id,
                Name = seed.Az,
                Slug = seed.Slug,
                DisplayOrder = order[seed.CategorySlug],
                IsActive = true
            };

            await _context.PartSubCategories.AddAsync(created, cancellationToken);
            existing[seed.Slug] = created;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return existing;
    }

    private async Task SeedPartCatalogTranslationsAsync(
        IReadOnlyDictionary<string, PartCategory> categories,
        IReadOnlyDictionary<string, PartSubCategory> subCategories,
        CancellationToken cancellationToken)
    {
        var languages = await _context.Languages
            .Where(language => language.IsActive)
            .ToDictionaryAsync(language => language.Code, cancellationToken);

        foreach (var seed in CategorySeeds())
        {
            if (!categories.TryGetValue(seed.Slug, out var category))
                continue;

            await EnsureEntityTranslationAsync(languages, nameof(PartCategory), category.Id, "Name", "az", seed.Az, cancellationToken);
            await EnsureEntityTranslationAsync(languages, nameof(PartCategory), category.Id, "Name", "ru", seed.Ru, cancellationToken);
            await EnsureEntityTranslationAsync(languages, nameof(PartCategory), category.Id, "Name", "en", seed.En, cancellationToken);
        }

        foreach (var seed in SubCategorySeeds())
        {
            if (!subCategories.TryGetValue(seed.Slug, out var subCategory))
                continue;

            await EnsureEntityTranslationAsync(languages, nameof(PartSubCategory), subCategory.Id, "Name", "az", seed.Az, cancellationToken);
            await EnsureEntityTranslationAsync(languages, nameof(PartSubCategory), subCategory.Id, "Name", "ru", seed.Ru, cancellationToken);
            await EnsureEntityTranslationAsync(languages, nameof(PartSubCategory), subCategory.Id, "Name", "en", seed.En, cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedPartAliasesAsync(
        IReadOnlyDictionary<string, PartSubCategory> subCategories,
        CancellationToken cancellationToken)
    {
        var existingAliases = await _context.PartAliases
            .Where(alias => alias.PartSubCategoryId != null)
            .ToListAsync(cancellationToken);

        var existingKeys = existingAliases
            .Select(alias => (alias.PartSubCategoryId!.Value, alias.LanguageCode, alias.NormalizedKeyword))
            .ToHashSet();

        foreach (var seed in SubCategorySeeds())
        {
            if (!subCategories.TryGetValue(seed.Slug, out var subCategory))
                continue;

            var keywords = new List<(string Language, string Keyword)>
            {
                ("az", seed.Az),
                ("ru", seed.Ru),
                ("en", seed.En)
            };

            keywords.AddRange(seed.AzAliases.Select(alias => ("az", alias)));
            keywords.AddRange(seed.RuAliases.Select(alias => ("ru", alias)));
            keywords.AddRange(seed.EnAliases.Select(alias => ("en", alias)));

            foreach (var (language, keyword) in keywords)
            {
                var normalized = NormalizeCatalogKeyword(keyword);
                if (normalized.Length == 0)
                    continue;

                if (!existingKeys.Add((subCategory.Id, language, normalized)))
                    continue;

                await _context.PartAliases.AddAsync(
                    new PartAlias
                    {
                        PartCategoryId = subCategory.PartCategoryId,
                        PartSubCategoryId = subCategory.Id,
                        Keyword = keyword,
                        NormalizedKeyword = normalized,
                        LanguageCode = language,
                        IsActive = true
                    },
                    cancellationToken);
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    private static CategorySeed[] CategorySeeds()
    {
        return new[]
        {
            new CategorySeed("muherrik", "Mühərrik hissələri", "Детали двигателя", "Engine parts", 1),
            new CategorySeed("suretler-qutusu", "Sürətlər qutusu", "Трансмиссия", "Transmission", 2),
            new CategorySeed("asqi", "Asqı sistemi", "Подвеска", "Suspension", 3),
            new CategorySeed("eylec", "Əyləc sistemi", "Тормозная система", "Brake system", 4),
            new CategorySeed("sukan-sistemi", "Sükan sistemi", "Рулевое управление", "Steering system", 5),
            new CategorySeed("elektrik", "Elektrik sistemi", "Электрика", "Electrical system", 6),
            new CategorySeed("isiqlandirma", "İşıqlandırma", "Освещение", "Lighting", 7),
            new CategorySeed("kuzov", "Kuzov hissələri", "Кузовные детали", "Body parts", 8),
            new CategorySeed("salon-hisseleri", "Salon hissələri", "Детали салона", "Interior parts", 9),
            new CategorySeed("soyutma-sistemi", "Soyutma sistemi", "Система охлаждения", "Cooling system", 10),
            new CategorySeed("yanacaq-sistemi", "Yanacaq sistemi", "Топливная система", "Fuel system", 11),
            new CategorySeed("egzoz-sistemi", "Egzoz sistemi", "Выхлопная система", "Exhaust system", 12),
            new CategorySeed("filtrler-ve-yaglar", "Filtrlər və yağlar", "Фильтры и масла", "Filters and oils", 13),
            new CategorySeed("teker-ve-diskler", "Təkər və disklər", "Колеса и шины", "Wheels and tires", 14),
            new CategorySeed("suse-ve-guzguler", "Şüşə və güzgülər", "Стекла и зеркала", "Glass and mirrors", 15),
            new CategorySeed("kondisioner-sistemi", "Kondisioner sistemi", "Кондиционер", "Air conditioning", 16),
            new CategorySeed("tehlukesizlik-sistemleri", "Təhlükəsizlik sistemləri", "Системы безопасности", "Safety systems", 17),
            new CategorySeed("aksesuarlar", "Aksesuarlar", "Аксессуары", "Universal accessories", 18)
        };
    }

    private static SubCategorySeed[] SubCategorySeeds()
    {
        static string[] Az(params string[] values) => values;
        static string[] Ru(params string[] values) => values;
        static string[] En(params string[] values) => values;
        var none = Array.Empty<string>();

        return new[]
        {
            // Engine parts
            new SubCategorySeed("muherrik", "porshen", "Porşen", "Поршень", "Piston", Az("porshen"), none, none),
            new SubCategorySeed("muherrik", "porshen-halqalari", "Porşen halqaları", "Поршневые кольца", "Piston rings", Az("porshen halqasi"), Ru("кольца"), none),
            new SubCategorySeed("muherrik", "krank-mili", "Krank mili", "Коленвал", "Crankshaft", Az("kolenval"), Ru("коленчатый вал"), none),
            new SubCategorySeed("muherrik", "paylayici-val", "Paylayıcı val", "Распредвал", "Camshaft", Az("raspredval"), none, none),
            new SubCategorySeed("muherrik", "qrm-zenciri", "QRM zənciri", "Цепь ГРМ", "Timing chain", Az("qrm zencir", "tsep"), Ru("цепь"), none),
            new SubCategorySeed("muherrik", "qrm-remeni", "QRM remeni", "Ремень ГРМ", "Timing belt", Az("remen", "qrm kayisi"), Ru("ремень"), none),
            new SubCategorySeed("muherrik", "muherrik-yastigi", "Mühərrik yastığı", "Подушка двигателя", "Engine mount", Az("padushka"), Ru("подушка"), none),
            new SubCategorySeed("muherrik", "turbo", "Turbo", "Турбина", "Turbocharger", Az("turbina"), none, En("turbo")),
            new SubCategorySeed("muherrik", "silindr-basligi", "Silindr başlığı", "ГБЦ", "Cylinder head", Az("qalofka", "golovka"), Ru("головка блока"), none),
            new SubCategorySeed("muherrik", "klapan-qapagi", "Klapan qapağı", "Клапанная крышка", "Valve cover", Az("klapan"), none, none),

            // Transmission
            new SubCategorySeed("suretler-qutusu", "avtomat-qutu", "Avtomat sürətlər qutusu", "АКПП", "Automatic transmission", Az("karopka", "avtomat karopka"), Ru("коробка"), En("gearbox")),
            new SubCategorySeed("suretler-qutusu", "mexaniki-qutu", "Mexaniki sürətlər qutusu", "МКПП", "Manual transmission", Az("mexanika"), none, none),
            new SubCategorySeed("suretler-qutusu", "ilisme-desti", "İlişmə dəsti", "Комплект сцепления", "Clutch kit", Az("sepleniya", "stseplenie"), Ru("сцепление"), En("clutch")),
            new SubCategorySeed("suretler-qutusu", "hidrotransformator", "Hidrotransformator", "Гидротрансформатор", "Torque converter", Az("bublik"), none, none),
            new SubCategorySeed("suretler-qutusu", "kardan-vali", "Kardan valı", "Карданный вал", "Driveshaft", Az("kardan"), Ru("кардан"), none),
            new SubCategorySeed("suretler-qutusu", "yarimox", "Yarımox", "Полуось", "Axle shaft", Az("privod", "qranat"), Ru("привод", "шрус"), En("cv axle")),

            // Suspension
            new SubCategorySeed("asqi", "amortizator", "Amortizator", "Амортизатор", "Shock absorber", Az("amartizator"), none, none),
            new SubCategorySeed("asqi", "yay", "Yay", "Пружина", "Spring", Az("prujina"), none, none),
            new SubCategorySeed("asqi", "ricaq", "Rıçaq", "Рычаг", "Control arm", Az("richaq"), none, none),
            new SubCategorySeed("asqi", "saravoy", "Şaravoy", "Шаровая", "Ball joint", Az("sharavoy"), Ru("шаровая опора"), none),
            new SubCategorySeed("asqi", "stabilizator-linki", "Stabilizator linki", "Стойка стабилизатора", "Stabilizer link", Az("linka"), Ru("стойка"), none),
            new SubCategorySeed("asqi", "rezin-vtulka", "Rezin vtulka", "Сайлентблок", "Bushing", Az("saylentblok"), none, none),

            // Brake system
            new SubCategorySeed("eylec", "eylec-qelibi", "Əyləc qəlibi", "Тормозные колодки", "Brake pads", Az("nakladka", "naklatka", "kolodka"), Ru("накладка", "колодки"), En("brake pad")),
            new SubCategorySeed("eylec", "eylec-diski", "Əyləc diski", "Тормозной диск", "Brake disc", Az("tormoz diski"), Ru("диск тормозной"), En("brake rotor")),
            new SubCategorySeed("eylec", "eylec-supportu", "Əyləc supportu", "Суппорт", "Brake caliper", Az("support"), none, none),
            new SubCategorySeed("eylec", "bas-eylec-silindri", "Baş əyləc silindri", "Главный тормозной цилиндр", "Brake master cylinder", none, none, none),
            new SubCategorySeed("eylec", "abs-blok", "ABS blok", "Блок ABS", "ABS module", Az("abs blok", "blok abs"), Ru("блок абс"), none),

            // Steering
            new SubCategorySeed("sukan-sistemi", "sukan-reykasi", "Sükan reykası", "Рулевая рейка", "Steering rack", Az("rulevaya reyka", "rulevoy reyka"), Ru("рейка"), none),
            new SubCategorySeed("sukan-sistemi", "sukan-tyagasi", "Sükan tyagası", "Рулевая тяга", "Tie rod", Az("rulevoy tyaga", "tyaga"), none, none),
            new SubCategorySeed("sukan-sistemi", "nakonechnik", "Nakoneçnik", "Наконечник", "Tie rod end", Az("nakonechnik"), none, none),
            new SubCategorySeed("sukan-sistemi", "hidravlik-nasos", "Hidravlik nasos", "Насос ГУР", "Power steering pump", Az("qur nasosu"), Ru("гур"), none),

            // Electrical
            new SubCategorySeed("elektrik", "starter", "Starter", "Стартер", "Starter", none, none, none),
            new SubCategorySeed("elektrik", "generator", "Generator", "Генератор", "Alternator", none, none, En("generator")),
            new SubCategorySeed("elektrik", "bobin", "Bobin", "Катушка зажигания", "Ignition coil", Az("katushka"), Ru("катушка"), none),
            new SubCategorySeed("elektrik", "akkumulyator", "Akkumulyator", "Аккумулятор", "Battery", Az("akumlyator", "akkumlyator"), none, none),
            new SubCategorySeed("elektrik", "qoruyucu-blok", "Qoruyucu blok", "Блок предохранителей", "Fuse box", Az("predoxranitel"), none, none),
            new SubCategorySeed("elektrik", "sensor", "Sensor", "Датчик", "Sensor", none, none, none),

            // Lighting
            new SubCategorySeed("isiqlandirma", "far", "Far", "Фара", "Headlight", Az("fara", "faralar"), Ru("фары"), En("headlights")),
            new SubCategorySeed("isiqlandirma", "arxa-stop", "Arxa stop", "Задний фонарь", "Tail light", Az("stop"), Ru("стоп", "фонарь"), none),
            new SubCategorySeed("isiqlandirma", "duman-farasi", "Duman farası", "Противотуманка", "Fog light", Az("tuman farasi"), Ru("птф", "противотуманная фара"), none),
            new SubCategorySeed("isiqlandirma", "donme-isigi", "Dönmə işığı", "Поворотник", "Signal lamp", Az("povorotnik"), Ru("указатель поворота"), none),

            // Body parts
            new SubCategorySeed("kuzov", "on-bamper", "Ön bamper", "Передний бампер", "Front bumper", Az("bamper"), Ru("бампер"), En("bumper")),
            new SubCategorySeed("kuzov", "arxa-bamper", "Arxa bamper", "Задний бампер", "Rear bumper", Az("bamper"), Ru("бампер"), none),
            new SubCategorySeed("kuzov", "kapot", "Kapot", "Капот", "Hood", Az("kapot"), none, En("bonnet")),
            new SubCategorySeed("kuzov", "krilo", "Krılo", "Крыло", "Fender", Az("krilo", "qanad"), none, En("wing")),
            new SubCategorySeed("kuzov", "qapi", "Qapı", "Дверь", "Door", Az("dver"), none, none),
            new SubCategorySeed("kuzov", "baqaj-qapagi", "Baqaj qapağı", "Крышка багажника", "Trunk lid", Az("baqaj"), Ru("багажник"), none),
            new SubCategorySeed("kuzov", "radiator-barmaqligi", "Radiator barmaqlığı", "Решетка радиатора", "Grille", Az("ablisovka", "reshotka"), Ru("решетка"), none),

            // Interior
            new SubCategorySeed("salon-hisseleri", "oturacaq", "Oturacaq", "Сиденье", "Seat", Az("sidenye"), none, none),
            new SubCategorySeed("salon-hisseleri", "torpedo", "Panel (torpedo)", "Торпедо", "Dashboard", Az("torpedo"), Ru("панель приборов"), none),
            new SubCategorySeed("salon-hisseleri", "sukan-carxi", "Sükan çarxı", "Руль", "Steering wheel", Az("rul"), none, none),

            // Cooling
            new SubCategorySeed("soyutma-sistemi", "radiator", "Radiator", "Радиатор", "Radiator", none, none, none),
            new SubCategorySeed("soyutma-sistemi", "su-nasosu", "Su nasosu", "Помпа", "Water pump", Az("pompa"), Ru("насос охлаждения"), none),
            new SubCategorySeed("soyutma-sistemi", "termostat", "Termostat", "Термостат", "Thermostat", none, none, none),
            new SubCategorySeed("soyutma-sistemi", "ventilyator", "Ventilyator", "Вентилятор", "Cooling fan", none, none, En("fan")),
            new SubCategorySeed("soyutma-sistemi", "interkuler", "İnterkuler", "Интеркулер", "Intercooler", Az("intercooler"), none, none),

            // Fuel system
            new SubCategorySeed("yanacaq-sistemi", "yanacaq-nasosu", "Yanacaq nasosu", "Топливный насос", "Fuel pump", Az("benzonasos"), Ru("бензонасос"), none),
            new SubCategorySeed("yanacaq-sistemi", "forsunka", "Forsunka", "Форсунка", "Injector", none, none, En("fuel injector")),
            new SubCategorySeed("yanacaq-sistemi", "drossel", "Drossel", "Дроссель", "Throttle body", none, Ru("дроссельная заслонка"), none),

            // Exhaust
            new SubCategorySeed("egzoz-sistemi", "seskesen", "Səskəsən", "Глушитель", "Muffler", Az("qlushitel"), none, En("silencer")),
            new SubCategorySeed("egzoz-sistemi", "katalizator", "Katalizator", "Катализатор", "Catalytic converter", none, none, En("catalyst")),
            new SubCategorySeed("egzoz-sistemi", "lambda-zond", "Lambda zond", "Лямбда-зонд", "Oxygen sensor", Az("lyambda"), Ru("лямбда"), none),

            // Filters and oils
            new SubCategorySeed("filtrler-ve-yaglar", "yag-filtri", "Yağ filtri", "Масляный фильтр", "Oil filter", none, none, none),
            new SubCategorySeed("filtrler-ve-yaglar", "hava-filtri", "Hava filtri", "Воздушный фильтр", "Air filter", none, none, none),
            new SubCategorySeed("filtrler-ve-yaglar", "salon-filtri", "Salon filtri", "Салонный фильтр", "Cabin filter", none, none, none),
            new SubCategorySeed("filtrler-ve-yaglar", "yanacaq-filtri", "Yanacaq filtri", "Топливный фильтр", "Fuel filter", none, none, none),
            new SubCategorySeed("filtrler-ve-yaglar", "muherrik-yagi", "Mühərrik yağı", "Моторное масло", "Engine oil", Az("motor yagi"), Ru("масло"), none),

            // Wheels and tires
            new SubCategorySeed("teker-ve-diskler", "teker", "Təkər", "Шина", "Tire", Az("shin", "pakrishka"), Ru("покрышка", "резина"), En("tyre")),
            new SubCategorySeed("teker-ve-diskler", "disk", "Disk", "Диск", "Wheel rim", none, Ru("диски"), En("rim")),
            new SubCategorySeed("teker-ve-diskler", "kalpak", "Kalpak", "Колпак", "Hubcap", none, none, none),

            // Glass and mirrors
            new SubCategorySeed("suse-ve-guzguler", "on-suse", "Ön şüşə", "Лобовое стекло", "Windshield", Az("labavoy"), Ru("лобовое"), En("windscreen")),
            new SubCategorySeed("suse-ve-guzguler", "yan-suse", "Yan şüşə", "Боковое стекло", "Side window", none, none, none),
            new SubCategorySeed("suse-ve-guzguler", "yan-guzgu", "Yan güzgü", "Боковое зеркало", "Side mirror", Az("zerkala"), Ru("зеркало"), none),

            // Air conditioning
            new SubCategorySeed("kondisioner-sistemi", "kondisioner-kompressoru", "Kondisioner kompressoru", "Компрессор кондиционера", "AC compressor", Az("kompressor"), none, none),
            new SubCategorySeed("kondisioner-sistemi", "kondisioner-radiatoru", "Kondisioner radiatoru", "Радиатор кондиционера", "AC condenser", Az("kondey radiatoru"), none, En("ac radiator")),
            new SubCategorySeed("kondisioner-sistemi", "pec-motoru", "Peç motoru", "Мотор печки", "Cabin blower", Az("pechka"), Ru("печка"), none),

            // Safety
            new SubCategorySeed("tehlukesizlik-sistemleri", "airbag", "Airbag", "Подушка безопасности", "Airbag", Az("padushka bezopasnosti"), Ru("аирбаг"), none),
            new SubCategorySeed("tehlukesizlik-sistemleri", "tehlukesizlik-kemeri", "Təhlükəsizlik kəməri", "Ремень безопасности", "Seat belt", Az("kemer"), none, none),
            new SubCategorySeed("tehlukesizlik-sistemleri", "abs-sensor", "ABS sensor", "Датчик ABS", "ABS sensor", none, Ru("датчик абс"), none),

            // Accessories
            new SubCategorySeed("aksesuarlar", "ayaqalti", "Ayaqaltı", "Коврики", "Floor mats", Az("kovrik"), Ru("коврик"), none),
            new SubCategorySeed("aksesuarlar", "cexol", "Çexol", "Чехлы", "Seat covers", Az("cexol"), Ru("чехол"), none),
            new SubCategorySeed("aksesuarlar", "videoqeydiyyatci", "Videoqeydiyyatçı", "Видеорегистратор", "Dash cam", Az("registrator"), Ru("регистратор"), none)
        };
    }
}
