using AutoParts.Core.Entities.Vehicle;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Data.Seed;

/// <summary>
/// Vehicle catalog master seed: Azerbaijan-market brand list, popular models,
/// key generations, body codes, and engine codes. The list is a curated
/// internal dataset (inspired by local marketplace coverage) — nothing is
/// scraped and no external counts are stored. Matching is by slug/code so the
/// seed can run repeatedly without duplicating rows.
/// </summary>
public partial class DataSeeder
{
    private sealed record GenerationSeed(
        string Name,
        string? MainCode,
        int? YearFrom,
        int? YearTo,
        int Order,
        string[] BodyCodes);

    private sealed record EngineSeed(
        string Code,
        string? FuelType,
        string? Displacement);

    private async Task SeedVehicleCatalogAsync(CancellationToken cancellationToken)
    {
        var brands = await SeedVehicleBrandsAsync(cancellationToken);
        var models = await SeedVehicleModelsAsync(brands, cancellationToken);
        await SeedVehicleGenerationsAsync(models, cancellationToken);
        await SeedVehicleEngineCodesAsync(models, cancellationToken);
    }

    private async Task<Dictionary<string, Brand>> SeedVehicleBrandsAsync(CancellationToken cancellationToken)
    {
        // Popular Azerbaijan-market makes first, remaining makes alphabetical.
        var popular = new (string Name, string Slug)[]
        {
            ("Mercedes-Benz", "mercedes-benz"),
            ("BMW", "bmw"),
            ("Toyota", "toyota"),
            ("Hyundai", "hyundai"),
            ("Kia", "kia"),
            ("LADA (VAZ)", "lada"),
            ("Opel", "opel"),
            ("Ford", "ford"),
            ("Volkswagen", "volkswagen"),
            ("Nissan", "nissan"),
            ("Chevrolet", "chevrolet"),
            ("Lexus", "lexus"),
            ("Audi", "audi"),
            ("Renault", "renault"),
            ("Honda", "honda"),
            ("Mazda", "mazda"),
            ("Mitsubishi", "mitsubishi"),
            ("Daewoo", "daewoo"),
            ("BYD", "byd"),
            ("Changan", "changan"),
            ("Chery", "chery"),
            ("Geely", "geely"),
            ("Haval", "haval"),
            ("Land Rover", "land-rover"),
            ("Porsche", "porsche")
        };

        var others = new (string Name, string Slug)[]
        {
            ("Abarth", "abarth"),
            ("Acura", "acura"),
            ("Alfa Romeo", "alfa-romeo"),
            ("Aston Martin", "aston-martin"),
            ("Avatr", "avatr"),
            ("Baic", "baic"),
            ("Bentley", "bentley"),
            ("Bestune", "bestune"),
            ("Cadillac", "cadillac"),
            ("Chrysler", "chrysler"),
            ("Citroen", "citroen"),
            ("Dacia", "dacia"),
            ("Daihatsu", "daihatsu"),
            ("Dodge", "dodge"),
            ("DongFeng", "dongfeng"),
            ("FAW", "faw"),
            ("Fiat", "fiat"),
            ("GAC", "gac"),
            ("GAZ", "gaz"),
            ("Genesis", "genesis"),
            ("GMC", "gmc"),
            ("GWM", "gwm"),
            ("Hongqi", "hongqi"),
            ("Infiniti", "infiniti"),
            ("Isuzu", "isuzu"),
            ("Iveco", "iveco"),
            ("JAC", "jac"),
            ("Jaguar", "jaguar"),
            ("Jeep", "jeep"),
            ("Jetour", "jetour"),
            ("Li Auto", "li-auto"),
            ("Lincoln", "lincoln"),
            ("MAN", "man"),
            ("Maserati", "maserati"),
            ("MG", "mg"),
            ("Mini", "mini"),
            ("Moskvich", "moskvich"),
            ("Peugeot", "peugeot"),
            ("Rover", "rover"),
            ("Saab", "saab"),
            ("Seat", "seat"),
            ("Skoda", "skoda"),
            ("Smart", "smart"),
            ("Subaru", "subaru"),
            ("Suzuki", "suzuki"),
            ("Tesla", "tesla"),
            ("UAZ", "uaz"),
            ("Volvo", "volvo"),
            ("Voyah", "voyah"),
            ("Zeekr", "zeekr"),
            ("ZAZ", "zaz")
        };

        var seeds = popular
            .Select((brand, index) => (brand.Name, brand.Slug, Order: index + 1))
            .Concat(others.Select((brand, index) => (brand.Name, brand.Slug, Order: 100 + index)))
            .ToList();

        var existing = await _context.Brands
            .ToDictionaryAsync(brand => brand.Slug, cancellationToken);

        foreach (var (name, slug, order) in seeds)
        {
            if (existing.TryGetValue(slug, out var brand))
            {
                brand.Name = name;
                brand.DisplayOrder = order;
                brand.IsActive = true;
                continue;
            }

            var created = new Brand { Name = name, Slug = slug, DisplayOrder = order, IsActive = true };
            await _context.Brands.AddAsync(created, cancellationToken);
            existing[slug] = created;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return existing;
    }

    private async Task<Dictionary<(string BrandSlug, string ModelSlug), CarModel>> SeedVehicleModelsAsync(
        IReadOnlyDictionary<string, Brand> brands,
        CancellationToken cancellationToken)
    {
        var modelsByBrand = ModelSeeds();

        var brandIdToSlug = brands.Values.ToDictionary(brand => brand.Id, brand => brand.Slug);
        var existingModels = await _context.CarModels.ToListAsync(cancellationToken);
        var models = new Dictionary<(string, string), CarModel>();

        foreach (var model in existingModels)
        {
            if (brandIdToSlug.TryGetValue(model.BrandId, out var brandSlug))
                models[(brandSlug, model.Slug)] = model;
        }

        foreach (var (brandSlug, names) in modelsByBrand)
        {
            if (!brands.TryGetValue(brandSlug, out var brand))
                continue;

            var order = 0;
            foreach (var name in names)
            {
                order++;
                var slug = ToModelSlug(name);

                if (models.TryGetValue((brandSlug, slug), out var existing))
                {
                    existing.Name = name;
                    existing.DisplayOrder = order;
                    existing.IsActive = true;
                    continue;
                }

                var created = new CarModel
                {
                    BrandId = brand.Id,
                    Name = name,
                    Slug = slug,
                    DisplayName = $"{brand.Name} {name}",
                    DisplayOrder = order,
                    IsActive = true
                };

                await _context.CarModels.AddAsync(created, cancellationToken);
                models[(brandSlug, slug)] = created;
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
        return models;
    }

    private async Task SeedVehicleGenerationsAsync(
        IReadOnlyDictionary<(string BrandSlug, string ModelSlug), CarModel> models,
        CancellationToken cancellationToken)
    {
        var generationSeeds = GenerationSeeds();

        foreach (var ((brandSlug, modelSlug), seeds) in generationSeeds)
        {
            if (!models.TryGetValue((brandSlug, modelSlug), out var model))
                continue;

            var existingGenerations = await _context.CarGenerations
                .Where(generation => generation.CarModelId == model.Id)
                .ToDictionaryAsync(generation => generation.Name, cancellationToken);

            var existingBodyCodes = await _context.BodyCodes
                .Where(bodyCode => bodyCode.CarModelId == model.Id)
                .ToDictionaryAsync(bodyCode => bodyCode.Code, cancellationToken);

            foreach (var seed in seeds)
            {
                if (!existingGenerations.TryGetValue(seed.Name, out var generation))
                {
                    generation = new CarGeneration
                    {
                        CarModelId = model.Id,
                        Name = seed.Name,
                        MainCode = seed.MainCode,
                        YearFrom = seed.YearFrom,
                        YearTo = seed.YearTo,
                        DisplayOrder = seed.Order,
                        IsActive = true
                    };

                    await _context.CarGenerations.AddAsync(generation, cancellationToken);
                    await _context.SaveChangesAsync(cancellationToken);
                    existingGenerations[seed.Name] = generation;
                }
                else
                {
                    generation.MainCode = seed.MainCode;
                    generation.YearFrom = seed.YearFrom;
                    generation.YearTo = seed.YearTo;
                    generation.DisplayOrder = seed.Order;
                    generation.IsActive = true;
                }

                var bodyOrder = 0;
                foreach (var code in seed.BodyCodes)
                {
                    bodyOrder++;

                    if (existingBodyCodes.TryGetValue(code, out var bodyCode))
                    {
                        bodyCode.CarGenerationId = generation.Id;
                        bodyCode.YearFrom = seed.YearFrom;
                        bodyCode.YearTo = seed.YearTo;
                        bodyCode.IsActive = true;
                        continue;
                    }

                    var createdBodyCode = new BodyCode
                    {
                        CarModelId = model.Id,
                        CarGenerationId = generation.Id,
                        Code = code,
                        YearFrom = seed.YearFrom,
                        YearTo = seed.YearTo,
                        DisplayOrder = seed.Order * 10 + bodyOrder,
                        IsActive = true
                    };

                    await _context.BodyCodes.AddAsync(createdBodyCode, cancellationToken);
                    existingBodyCodes[code] = createdBodyCode;
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task SeedVehicleEngineCodesAsync(
        IReadOnlyDictionary<(string BrandSlug, string ModelSlug), CarModel> models,
        CancellationToken cancellationToken)
    {
        var engineSeeds = EngineSeeds();

        foreach (var ((brandSlug, modelSlug), seeds) in engineSeeds)
        {
            if (!models.TryGetValue((brandSlug, modelSlug), out var model))
                continue;

            var existingEngines = await _context.EngineCodes
                .Where(engine => engine.CarModelId == model.Id)
                .ToDictionaryAsync(engine => engine.Code, cancellationToken);

            foreach (var seed in seeds)
            {
                if (existingEngines.TryGetValue(seed.Code, out var engine))
                {
                    engine.FuelTypeName = seed.FuelType;
                    engine.Displacement = seed.Displacement;
                    engine.IsActive = true;
                    continue;
                }

                await _context.EngineCodes.AddAsync(
                    new EngineCode
                    {
                        CarModelId = model.Id,
                        Code = seed.Code,
                        FuelTypeName = seed.FuelType,
                        Displacement = seed.Displacement,
                        IsActive = true
                    },
                    cancellationToken);
            }

            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    private static string ToModelSlug(string name)
    {
        var slug = name.Trim().ToLowerInvariant()
            .Replace(" ", "-")
            .Replace("/", "-")
            .Replace(".", "-");

        while (slug.Contains("--"))
            slug = slug.Replace("--", "-");

        return slug;
    }

    private static Dictionary<string, string[]> ModelSeeds()
    {
        return new Dictionary<string, string[]>
        {
            ["hyundai"] = new[]
            {
                "Accent", "Avante", "Azera", "Coupe", "Creta", "Elantra", "Getz",
                "Grandeur", "H-1", "H100", "i10", "i20", "i30", "ix35", "Kona",
                "Matrix", "Santa Fe", "Sonata", "Tucson", "Venue", "Veracruz"
            },
            ["kia"] = new[]
            {
                "Rio", "Cerato", "Optima", "K5", "K3", "Sportage", "Sorento",
                "Picanto", "Ceed", "Carens", "Carnival", "Soul", "Stinger",
                "Telluride", "Seltos"
            },
            ["toyota"] = new[]
            {
                "Corolla", "Camry", "Prius", "RAV4", "Land Cruiser", "Prado",
                "Highlander", "Yaris", "Avalon", "C-HR", "Hilux", "Fortuner",
                "Avensis"
            },
            ["mercedes-benz"] = new[]
            {
                "C-Class", "E-Class", "S-Class", "A-Class", "B-Class", "G-Class",
                "GLC", "GLE", "GLS", "Vito", "Viano", "Sprinter", "ML", "CLA", "CLS"
            },
            ["bmw"] = new[]
            {
                "1 Series", "3 Series", "5 Series", "7 Series", "X1", "X3", "X5",
                "X6", "X7", "E30", "E36", "E46", "E60", "E90", "F10", "F30",
                "G30", "G20"
            },
            ["chevrolet"] = new[]
            {
                "Aveo", "Cruze", "Malibu", "Cobalt", "Lacetti", "Captiva", "Spark",
                "Niva", "Orlando", "Tahoe", "Camaro", "Silverado"
            },
            ["nissan"] = new[]
            {
                "Sunny", "Tiida", "Note", "Juke", "X-Trail", "Qashqai",
                "Pathfinder", "Patrol", "Maxima", "Altima", "Teana", "Navara",
                "Murano"
            },
            ["lada"] = new[]
            {
                "2101", "2103", "2104", "2105", "2106", "2107", "2108", "2109",
                "2110", "2111", "2112", "Priora", "Granta", "Kalina", "Niva",
                "Vesta", "Largus"
            },
            ["opel"] = new[]
            {
                "Astra", "Vectra", "Omega", "Corsa", "Insignia", "Zafira",
                "Meriva", "Frontera"
            },
            ["volkswagen"] = new[]
            {
                "Golf", "Passat", "Jetta", "Polo", "Touareg", "Tiguan", "Touran",
                "Transporter", "Caddy", "Sharan"
            },
            ["audi"] = new[]
            {
                "A3", "A4", "A5", "A6", "A7", "A8", "Q3", "Q5", "Q7", "Q8", "TT"
            },
            ["ford"] = new[]
            {
                "Focus", "Fusion", "Fiesta", "Mondeo", "Transit", "Escape",
                "Explorer", "Mustang", "Ranger", "F-150"
            },
            ["renault"] = new[]
            {
                "Logan", "Megane", "Fluence", "Scenic", "Duster", "Sandero",
                "Kangoo", "Koleos"
            },
            ["lexus"] = new[]
            {
                "RX", "LX", "GX", "ES", "IS", "GS", "NX", "LS"
            },
            ["honda"] = new[]
            {
                "Civic", "Accord", "CR-V", "HR-V", "Pilot", "Fit", "Insight"
            },
            ["mazda"] = new[]
            {
                "3", "6", "CX-3", "CX-5", "CX-7", "CX-9", "Demio", "Premacy"
            },
            ["mitsubishi"] = new[]
            {
                "Lancer", "Pajero", "Outlander", "ASX", "Galant", "Colt", "L200"
            },
            ["subaru"] = new[]
            {
                "Forester", "Legacy", "Outback", "Impreza", "XV", "Tribeca"
            },
            ["suzuki"] = new[]
            {
                "Swift", "Grand Vitara", "Vitara", "SX4", "Jimny", "Baleno"
            },
            ["daewoo"] = new[]
            {
                "Nexia", "Matiz", "Gentra", "Lanos", "Leganza"
            },
            ["byd"] = new[]
            {
                "Qin Plus", "Song Plus", "Seal", "Han", "Tang", "Dolphin",
                "Destroyer 05", "Yuan Plus"
            },
            ["changan"] = new[]
            {
                "CS35", "CS55", "CS75", "UNI-T", "UNI-K", "Eado"
            },
            ["chery"] = new[]
            {
                "Tiggo 2", "Tiggo 4", "Tiggo 7", "Tiggo 8", "Arrizo"
            },
            ["geely"] = new[]
            {
                "Emgrand", "Coolray", "Atlas", "Tugella", "Monjaro"
            },
            ["haval"] = new[]
            {
                "H2", "H6", "Jolion", "Dargo"
            },
            ["gwm"] = new[]
            {
                "Tank 300", "Poer"
            },
            ["jetour"] = new[]
            {
                "X70", "X90", "Dashing"
            },
            ["zeekr"] = new[]
            {
                "001", "X", "007"
            }
        };
    }

    private static Dictionary<(string BrandSlug, string ModelSlug), GenerationSeed[]> GenerationSeeds()
    {
        return new Dictionary<(string, string), GenerationSeed[]>
        {
            [("bmw", "3-series")] = new[]
            {
                new GenerationSeed("E30", "E30", 1982, 1994, 1, new[] { "E30" }),
                new GenerationSeed("E36", "E36", 1990, 2000, 2, new[] { "E36" }),
                new GenerationSeed("E46", "E46", 1998, 2006, 3, new[] { "E46" }),
                new GenerationSeed("E90/E91/E92/E93", "E90", 2004, 2013, 4, new[] { "E90", "E91", "E92", "E93" }),
                new GenerationSeed("F30/F31/F34", "F30", 2011, 2019, 5, new[] { "F30", "F31", "F34" }),
                new GenerationSeed("G20/G21", "G20", 2018, null, 6, new[] { "G20", "G21" })
            },
            [("bmw", "5-series")] = new[]
            {
                new GenerationSeed("E39", "E39", 1995, 2004, 1, new[] { "E39" }),
                new GenerationSeed("E60/E61", "E60", 2003, 2010, 2, new[] { "E60", "E61" }),
                new GenerationSeed("F10/F11", "F10", 2010, 2017, 3, new[] { "F10", "F11" }),
                new GenerationSeed("G30/G31", "G30", 2016, 2024, 4, new[] { "G30", "G31" })
            },
            [("mercedes-benz", "c-class")] = new[]
            {
                new GenerationSeed("W203", "W203", 2000, 2007, 1, new[] { "W203" }),
                new GenerationSeed("W204", "W204", 2007, 2014, 2, new[] { "W204" }),
                new GenerationSeed("W205", "W205", 2014, 2021, 3, new[] { "W205" }),
                new GenerationSeed("W206", "W206", 2021, null, 4, new[] { "W206" })
            },
            [("mercedes-benz", "e-class")] = new[]
            {
                new GenerationSeed("W210", "W210", 1995, 2002, 1, new[] { "W210" }),
                new GenerationSeed("W211", "W211", 2002, 2009, 2, new[] { "W211" }),
                new GenerationSeed("W212", "W212", 2009, 2016, 3, new[] { "W212" }),
                new GenerationSeed("W213", "W213", 2016, 2023, 4, new[] { "W213" }),
                new GenerationSeed("W214", "W214", 2023, null, 5, new[] { "W214" })
            },
            [("hyundai", "sonata")] = new[]
            {
                new GenerationSeed("NF", "NF", 2004, 2010, 1, new[] { "NF" }),
                new GenerationSeed("YF", "YF", 2009, 2014, 2, new[] { "YF" }),
                new GenerationSeed("LF", "LF", 2014, 2019, 3, new[] { "LF" }),
                new GenerationSeed("DN8", "DN8", 2019, null, 4, new[] { "DN8" })
            },
            [("hyundai", "elantra")] = new[]
            {
                new GenerationSeed("HD", "HD", 2006, 2010, 1, new[] { "HD" }),
                new GenerationSeed("MD", "MD", 2010, 2015, 2, new[] { "MD" }),
                new GenerationSeed("AD", "AD", 2015, 2020, 3, new[] { "AD" }),
                new GenerationSeed("CN7", "CN7", 2020, null, 4, new[] { "CN7" })
            },
            [("kia", "rio")] = new[]
            {
                new GenerationSeed("JB", "JB", 2005, 2011, 1, new[] { "JB" }),
                new GenerationSeed("UB", "UB", 2011, 2017, 2, new[] { "UB" }),
                new GenerationSeed("YB", "YB", 2017, null, 3, new[] { "YB" })
            },
            [("kia", "optima")] = new[]
            {
                new GenerationSeed("TF", "TF", 2010, 2015, 1, new[] { "TF" }),
                new GenerationSeed("JF", "JF", 2015, 2019, 2, new[] { "JF" })
            },
            [("kia", "k5")] = new[]
            {
                new GenerationSeed("DL3", "DL3", 2019, null, 1, new[] { "DL3" })
            },
            [("toyota", "corolla")] = new[]
            {
                new GenerationSeed("E120", "E120", 2000, 2007, 1, new[] { "E120" }),
                new GenerationSeed("E140/E150", "E150", 2006, 2013, 2, new[] { "E140", "E150" }),
                new GenerationSeed("E170", "E170", 2013, 2019, 3, new[] { "E170" }),
                new GenerationSeed("E210", "E210", 2018, null, 4, new[] { "E210" })
            },
            [("toyota", "camry")] = new[]
            {
                new GenerationSeed("XV30", "XV30", 2001, 2006, 1, new[] { "XV30" }),
                new GenerationSeed("XV40", "XV40", 2006, 2011, 2, new[] { "XV40" }),
                new GenerationSeed("XV50", "XV50", 2011, 2017, 3, new[] { "XV50" }),
                new GenerationSeed("XV70", "XV70", 2017, null, 4, new[] { "XV70" })
            },
            [("nissan", "x-trail")] = new[]
            {
                new GenerationSeed("T30", "T30", 2000, 2007, 1, new[] { "T30" }),
                new GenerationSeed("T31", "T31", 2007, 2014, 2, new[] { "T31" }),
                new GenerationSeed("T32", "T32", 2013, 2022, 3, new[] { "T32" }),
                new GenerationSeed("T33", "T33", 2021, null, 4, new[] { "T33" })
            },
            [("volkswagen", "passat")] = new[]
            {
                new GenerationSeed("B5", "B5", 1996, 2005, 1, new[] { "B5" }),
                new GenerationSeed("B6", "B6", 2005, 2010, 2, new[] { "B6" }),
                new GenerationSeed("B7", "B7", 2010, 2015, 3, new[] { "B7" }),
                new GenerationSeed("B8", "B8", 2014, 2023, 4, new[] { "B8" })
            },
            [("audi", "a4")] = new[]
            {
                new GenerationSeed("B6", "B6", 2000, 2006, 1, new[] { "B6" }),
                new GenerationSeed("B7", "B7", 2004, 2008, 2, new[] { "B7" }),
                new GenerationSeed("B8", "B8", 2007, 2015, 3, new[] { "B8" }),
                new GenerationSeed("B9", "B9", 2015, null, 4, new[] { "B9" })
            },
            [("opel", "astra")] = new[]
            {
                new GenerationSeed("G", "G", 1998, 2009, 1, new[] { "G" }),
                new GenerationSeed("H", "H", 2004, 2014, 2, new[] { "H" }),
                new GenerationSeed("J", "J", 2009, 2018, 3, new[] { "J" }),
                new GenerationSeed("K", "K", 2015, 2021, 4, new[] { "K" })
            }
        };
    }

    private static Dictionary<(string BrandSlug, string ModelSlug), EngineSeed[]> EngineSeeds()
    {
        return new Dictionary<(string, string), EngineSeed[]>
        {
            [("bmw", "3-series")] = new[]
            {
                new EngineSeed("N46", "Petrol", "2.0"),
                new EngineSeed("N52", "Petrol", "2.5/3.0"),
                new EngineSeed("B48", "Petrol", "2.0"),
                new EngineSeed("N47", "Diesel", "2.0"),
                new EngineSeed("B47", "Diesel", "2.0")
            },
            [("bmw", "5-series")] = new[]
            {
                new EngineSeed("N53", "Petrol", "3.0"),
                new EngineSeed("N54", "Petrol", "3.0"),
                new EngineSeed("N55", "Petrol", "3.0"),
                new EngineSeed("B58", "Petrol", "3.0"),
                new EngineSeed("M57", "Diesel", "3.0")
            },
            [("mercedes-benz", "c-class")] = new[]
            {
                new EngineSeed("M111", "Petrol", "2.0"),
                new EngineSeed("M271", "Petrol", "1.8"),
                new EngineSeed("M274", "Petrol", "2.0"),
                new EngineSeed("OM646", "Diesel", "2.2")
            },
            [("mercedes-benz", "e-class")] = new[]
            {
                new EngineSeed("M112", "Petrol", "3.2"),
                new EngineSeed("M272", "Petrol", "3.5"),
                new EngineSeed("OM651", "Diesel", "2.1")
            },
            [("hyundai", "accent")] = new[]
            {
                new EngineSeed("G4FA", "Petrol", "1.4"),
                new EngineSeed("G4FC", "Petrol", "1.6")
            },
            [("hyundai", "elantra")] = new[]
            {
                new EngineSeed("G4FG", "Petrol", "1.6")
            },
            [("hyundai", "sonata")] = new[]
            {
                new EngineSeed("G4KD", "Petrol", "2.0"),
                new EngineSeed("G4NA", "Petrol", "2.0")
            },
            [("hyundai", "h-1")] = new[]
            {
                new EngineSeed("D4CB", "Diesel", "2.5")
            },
            [("toyota", "corolla")] = new[]
            {
                new EngineSeed("1NZ-FE", "Petrol", "1.5"),
                new EngineSeed("1ZR-FE", "Petrol", "1.6"),
                new EngineSeed("2ZR-FE", "Petrol", "1.8")
            },
            [("toyota", "camry")] = new[]
            {
                new EngineSeed("2AZ-FE", "Petrol", "2.4"),
                new EngineSeed("2AR-FE", "Petrol", "2.5")
            },
            [("toyota", "prado")] = new[]
            {
                new EngineSeed("1GR-FE", "Petrol", "4.0")
            },
            [("nissan", "tiida")] = new[]
            {
                new EngineSeed("HR16DE", "Petrol", "1.6")
            },
            [("nissan", "qashqai")] = new[]
            {
                new EngineSeed("MR20DE", "Petrol", "2.0")
            },
            [("nissan", "x-trail")] = new[]
            {
                new EngineSeed("QR20DE", "Petrol", "2.0"),
                new EngineSeed("QR25DE", "Petrol", "2.5")
            },
            [("nissan", "murano")] = new[]
            {
                new EngineSeed("VQ35DE", "Petrol", "3.5")
            },
            [("volkswagen", "golf")] = new[]
            {
                new EngineSeed("BSE", "Petrol", "1.6"),
                new EngineSeed("CAXA", "Petrol", "1.4 TSI")
            },
            [("volkswagen", "passat")] = new[]
            {
                new EngineSeed("CDAA", "Petrol", "1.8 TSI"),
                new EngineSeed("CDAB", "Petrol", "1.8 TSI"),
                new EngineSeed("CFFB", "Diesel", "2.0 TDI"),
                new EngineSeed("CJSA", "Petrol", "1.8 TSI"),
                new EngineSeed("EA888", "Petrol", "1.8/2.0 TSI")
            },
            [("opel", "astra")] = new[]
            {
                new EngineSeed("Z16XER", "Petrol", "1.6"),
                new EngineSeed("Z18XER", "Petrol", "1.8"),
                new EngineSeed("A14NET", "Petrol", "1.4 Turbo")
            },
            [("opel", "vectra")] = new[]
            {
                new EngineSeed("Y20DTH", "Diesel", "2.0")
            },
            [("lada", "2103")] = new[]
            {
                new EngineSeed("2103", "Petrol", "1.5")
            },
            [("lada", "2106")] = new[]
            {
                new EngineSeed("2106", "Petrol", "1.6")
            },
            [("lada", "2110")] = new[]
            {
                new EngineSeed("21114", "Petrol", "1.6")
            },
            [("lada", "priora")] = new[]
            {
                new EngineSeed("21126", "Petrol", "1.6")
            },
            [("lada", "vesta")] = new[]
            {
                new EngineSeed("21129", "Petrol", "1.6")
            }
        };
    }
}
