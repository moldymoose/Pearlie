using System.Net.Http;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Pearlie.Models;

namespace Pearlie.Data
{
    public static class PlanSeeder
    {
        public static async Task SeedPlansAsync(AppDbContext db)
        {
            // Skip if plans already exist
            if (await db.Plans.AnyAsync())
            {
                return;
            }

            using var http = new HttpClient();

            // Download index json
            var indexJson = await http.GetStringAsync("https://fl-d4h.dentaltotalhealth.com/healthcare-data/FL/cms-data-index.json");

            using var indexDoc = JsonDocument.Parse(indexJson);
            // Lambda expression that reads all strings from plan_urls and returns them as a list
            var planUrls = indexDoc.RootElement.GetProperty("plan_urls").EnumerateArray().Select(x => x.GetString()).Where(u => !string.IsNullOrEmpty(u)).ToList();

            // Cache for network tiers to avoid duplicates
            var networkTierCache = db.NetworkTiers.ToDictionary(n => n.NetworkTierName, n => n);

            foreach (var planUrl in planUrls)
            {
                // Gets json from url
                var planJson = await http.GetStringAsync(planUrl);

                // Reads plans from json into DTOS
                var planDtos = JsonSerializer.Deserialize<List<PlanDto>>(planJson, new JsonSerializerOptions {PropertyNameCaseInsensitive = true});

                // skip if there are no objects read from the plan url
                if (planDtos == null) continue;

                foreach (var dto in planDtos)
                {
                    // If plan already exists in database or change tracker, skip plan
                    if (await db.Plans.AnyAsync(p => p.PlanId == dto.PlanId) || db.Plans.Local.Any(p => p.PlanId == dto.PlanId))
                        continue;

                    var plan = new Plan
                    {
                        PlanId = dto.PlanId,
                        PlanIdType = dto.PlanIdType,
                        MarketingName = dto.MarketingName,
                        SummaryUrl = dto.SummaryUrl,
                        MarketingUrl = dto.MarketingUrl,
                        PlanContact = dto.PlanContact,
                        LastUpdatedOn = string.IsNullOrEmpty(dto.LastUpdatedOn) ? DateTime.MinValue : DateTime.Parse(dto.LastUpdatedOn)
                    };

                    if (dto.Formulary != null)
                    {
                        plan.Formulary = new Formulary
                        {
                            PlanId = plan.PlanId,
                            DrugTier = dto.Formulary.DrugTier,
                            MailOrder = dto.Formulary.MailOrder
                        };
                    }

                    if (dto.Years != null)
                    {
                        plan.Years = dto.Years.Select(y => new PlanYear
                        {
                            Year = y,
                            PlanId = plan.PlanId
                        }).ToList();
                    }

                    if (dto.Network != null)
                    {
                        foreach (var n in dto.Network)
                        {
                            if (!networkTierCache.TryGetValue(n.NetworkTier, out var existingTier))
                            {
                                existingTier = new NetworkTier { NetworkTierName = n.NetworkTier };
                                networkTierCache[n.NetworkTier] = existingTier;
                                db.NetworkTiers.Add(existingTier);
                            }
                            plan.NetworkTiers.Add(existingTier);
                        }
                    }

                    db.Plans.Add(plan);
                }
            }

            await db.SaveChangesAsync();
        }
    }

    // Data transfer objects
    public class PlanDto
    {
        public string PlanIdType { get; set; } = "";
        public string PlanId { get; set; } = "";
        public string MarketingName { get; set; } = "";
        public string SummaryUrl { get; set; } = "";
        public string MarketingUrl { get; set; } = "";
        public string PlanContact { get; set; } = "";
        public string LastUpdatedOn { get; set; } = "";

        public List<NetworkDto>? Network { get; set; }
        public FormularyDto? Formulary { get; set; }
        public List<int>? Years { get; set; }
    }

    public class NetworkDto
    {
        public string NetworkTier { get; set; } = "";
    }

    public class FormularyDto
    {
        public string DrugTier { get; set; } = "";
        public bool MailOrder { get; set; }
    }
}