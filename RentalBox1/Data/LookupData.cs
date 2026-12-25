using RentalBox1.Models;

namespace RentalBox1.Data
{
    public static class LookupData
    {
        public static void Seed(UygulamaDbContext context)
        {
            if (!context.YakitTurleri.Any())
            {
                context.YakitTurleri.AddRange(
                    new YakitTuru { Ad = "Benzin" },
                    new YakitTuru { Ad = "Dizel" },
                    new YakitTuru { Ad = "LPG" },
                    new YakitTuru { Ad = "Hibrit" },
                    new YakitTuru { Ad = "Elektrik" }
                );
            }

            if (!context.VitesTurleri.Any())
            {
                context.VitesTurleri.AddRange(
                    new VitesTuru { Ad = "Manuel" },
                    new VitesTuru { Ad = "Otomatik" }
                );
            }

            if (!context.KasaTipleri.Any())
            {
                context.KasaTipleri.AddRange(
                    new KasaTipi { Ad = "Sedan" },
                    new KasaTipi { Ad = "Hatchback" },
                    new KasaTipi { Ad = "SUV" },
                    new KasaTipi { Ad = "Station Wagon" },
                    new KasaTipi { Ad = "Coupe" }
                );
            }

            context.SaveChanges();
            if (!context.KiralamaDurumlari.Any())
            {
                context.KiralamaDurumlari.AddRange(
                    new KiralamaDurumu { Ad = "Beklemede" },
                    new KiralamaDurumu { Ad = "Onaylandı" },
                    new KiralamaDurumu { Ad = "Reddedildi" },
                    new KiralamaDurumu { Ad = "Tamamlandı" },
                    new KiralamaDurumu { Ad = "İptal Edildi" }
                );
            }
        }
    }
}