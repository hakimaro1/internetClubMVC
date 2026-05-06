using InternetClub.MVC.Models;

namespace InternetClub.MVC.Data;

public static class SeedData
{
    public static void Initialize(InternetClubContext context)
    {
        if (context.Clients.Any())
        {
            RepairMojibake(context);
            return;
        }

        var clients = new[]
        {
            new Client
            {
                LastName = "Иванов",
                FirstName = "Иван",
                Phone = "+7 900 000-00-01",
                Email = "ivanov@example.com",
                RegistrationDate = new DateOnly(2026, 4, 1),
                Balance = 500.00m
            },
            new Client
            {
                LastName = "Петрова",
                FirstName = "Анна",
                Phone = "+7 900 000-00-02",
                Email = "petrova@example.com",
                RegistrationDate = new DateOnly(2026, 4, 5),
                Balance = 250.00m
            }
        };

        var services = new[]
        {
            new Service { Title = "ПК (поминутно)", PriceMinutes = 2.5m },
            new Service { Title = "Название тарифа", PriceMinutes = 1m }
        };

        var stuff = new[]
        {
            new Stuff { FullName = "Сидоров Сергей", Enum = 1 },
            new Stuff { FullName = "Кузнецова Мария", Enum = 2 }
        };

        context.Clients.AddRange(clients);
        context.Services.AddRange(services);
        context.Stuff.AddRange(stuff);
        context.SaveChanges();

        var visits = new[]
        {
            new Visit
            {
                ClientId = clients[0].Id,
                ServiceId = services[0].Id,
                StuffId = stuff[0].Id,
                StartDateTime = new TimeOnly(10, 0),
                Duration = 60,
                TotalPrice = 150m
            },
            new Visit
            {
                ClientId = clients[1].Id,
                ServiceId = services[0].Id,
                StuffId = stuff[1].Id,
                StartDateTime = new TimeOnly(12, 30),
                Duration = 30,
                TotalPrice = 75m
            }
        };

        context.Visits.AddRange(visits);
        context.SaveChanges();
    }

    private static void RepairMojibake(InternetClubContext context)
    {
        static bool LooksBroken(string? s) =>
            !string.IsNullOrWhiteSpace(s) && (s.Contains('Р') || s.Contains('С'));

        var changed = false;

        foreach (var c in context.Clients)
        {
            if (c.LastName == "РРІР°РЅРѕРІ") { c.LastName = "Иванов"; changed = true; }
            if (c.FirstName == "РРІР°РЅ") { c.FirstName = "Иван"; changed = true; }
            if (c.LastName == "РџРµС‚СЂРѕРІР°") { c.LastName = "Петрова"; changed = true; }
            if (c.FirstName == "РђРЅРЅР°") { c.FirstName = "Анна"; changed = true; }

            if (LooksBroken(c.LastName) || LooksBroken(c.FirstName))
            {
                // No generic mapping beyond known seeded values.
            }
        }

        foreach (var s in context.Services)
        {
            if (s.Title == "РџРљ (РїРѕРјРёРЅСѓС‚РЅРѕ)") { s.Title = "ПК (поминутно)"; changed = true; }
            if (s.Title == "РќР°Р·РІР°РЅРёРµ С‚Р°СЂРёС„Р°") { s.Title = "Название тарифа"; changed = true; }
        }

        foreach (var st in context.Stuff)
        {
            if (st.FullName == "РЎРёРґРѕСЂРѕРІ РЎРµСЂРіРµР№") { st.FullName = "Сидоров Сергей"; changed = true; }
            if (st.FullName == "РљСѓР·РЅРµС†РѕРІР° РњР°СЂРёСЏ") { st.FullName = "Кузнецова Мария"; changed = true; }
        }

        if (changed)
        {
            context.SaveChanges();
        }
    }
}