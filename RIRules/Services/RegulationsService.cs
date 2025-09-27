using System.Text.Json;
using HtmlAgilityPack; 
using RIRules.Models;

namespace RIRules.Services
{
    public class RegulationsService : IRegulationsService
    {
        private readonly HttpClient _http;
        public RegulationsService(HttpClient http) => _http = http;

        public async Task<List<RegulationResultVm>> SearchAsync(RegulationSearchInput input, CancellationToken ct = default)
        {
            var list = new List<RegulationResultVm>();

            
            if (!string.IsNullOrWhiteSpace(input.Keyword))
            {
                Console.WriteLine("Keyword detected skipping JSON API and using HTML fallback");
                return await FallbackHtmlSearchAsync(input, ct);
            }

            
            var basePath = $"regulations/api_get_rules_by_org_id_and_keyword/{input.Type}/{input.OrganizationId}";

            Console.WriteLine("Requesting API: " + _http.BaseAddress + basePath);

            try
            {
                using var req = new HttpRequestMessage(HttpMethod.Get, basePath);
                req.Headers.Accept.ParseAdd("application/json");

                using var res = await _http.SendAsync(req, ct);
                var body = await res.Content.ReadAsStringAsync(ct);

                Console.WriteLine("RAW response snippet:");
                Console.WriteLine(body.Substring(0, Math.Min(800, body.Length)));

                if (res.Content.Headers.ContentType?.MediaType == "application/json")
                {
                    
                    using var doc = JsonDocument.Parse(body);
                    if (doc.RootElement.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var el in doc.RootElement.EnumerateArray())
                        {
                            list.Add(ParseJsonElement(el));
                        }
                    }
                    return list;
                }
                else
                {
                    Console.WriteLine(" API returned non-JSON. Falling back to HTML parsing...");
                    return await FallbackHtmlSearchAsync(input, ct);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(" API call failed: " + ex.Message);
                return await FallbackHtmlSearchAsync(input, ct);
            }
        }

        
        private static RegulationResultVm ParseJsonElement(JsonElement el)
        {
            string id = Get(el, "id", "ruleId", "RuleId");

            
            if (string.IsNullOrWhiteSpace(id))
            {
                id = Guid.NewGuid().ToString();
            }

            string title = Get(el, "title", "name", "Title", "Name");
            string? url = GetOrNull(el, "url", "link", "Url", "Link");
            string? agency = GetOrNull(el, "agency", "Agency", "department", "Department");
            string? citation = GetOrNull(el, "citation", "Citation");

            return new RegulationResultVm
            {
                RegulationId = id,
                Title = string.IsNullOrWhiteSpace(title) ? "(no title)" : title,
                Url = url,
                Agency = agency,
                Citation = citation,
                OrganizationName = GetOrNull(el, "org_name", "OrganizationName"),
                OrganizationWebsite = GetOrNull(el, "org_website", "OrganizationWebsite"),
                Chapter = GetOrNull(el, "chapter"),
                ChapterName = GetOrNull(el, "chapter_name", "ChapterName"),
                Subchapter = GetOrNull(el, "subchapter"),
                SubchapterName = GetOrNull(el, "subchapter_name", "SubchapterName")
            };
        }

        
        private async Task<List<RegulationResultVm>> FallbackHtmlSearchAsync(RegulationSearchInput input, CancellationToken ct)
        {
            var url = $"https://rules.sos.ri.gov/regulations/index/{input.Type}?agencies={input.OrganizationId}";
            if (!string.IsNullOrWhiteSpace(input.Keyword))
                url += $"&keywords={Uri.EscapeDataString(input.Keyword)}";

            Console.WriteLine("Scraping HTML fallback: " + url);

            var html = await _http.GetStringAsync(url, ct);
            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            var results = new List<RegulationResultVm>();

            
            var nodes = doc.DocumentNode.SelectNodes("//a[contains(., 'View Regulation')]");
            if (nodes != null)
            {
                foreach (var link in nodes)
                {
                    var parentText = link.ParentNode.InnerText.Trim();

                    results.Add(new RegulationResultVm
                    {
                        RegulationId = Guid.NewGuid().ToString(), 
                        Title = ExtractTitle(parentText),
                        Url = link.GetAttributeValue("href", ""),
                        Agency = "",
                        Citation = ExtractRicr(parentText),

                        
                        OrganizationName = null,
                        OrganizationWebsite = null,
                        Chapter = null,
                        ChapterName = null,
                        Subchapter = null,
                        SubchapterName = null
                    });
                }
            }

            return results;
        }

        
        private static string ExtractTitle(string text)
        {
            var lines = text.Split('\n')
                            .Select(l => l.Trim())
                            .Where(l => l.Length > 0)
                            .ToArray();
            return lines.FirstOrDefault(l => !l.Contains("RICR", StringComparison.OrdinalIgnoreCase))
                   ?? "(untitled)";
        }

        private static string ExtractRicr(string text)
        {
            var m = System.Text.RegularExpressions.Regex.Match(text, @"\d+-RICR-\d+-\d+-\d+");
            return m.Success ? m.Value : "";
        }

        private static string Get(JsonElement el, params string[] keys)
        {
            foreach (var k in keys)
                if (el.TryGetProperty(k, out var p)) return p.ToString();
            return "";
        }

        private static string? GetOrNull(JsonElement el, params string[] keys)
        {
            foreach (var k in keys)
                if (el.TryGetProperty(k, out var p)) return p.ToString();
            return null;
        }
    }
}
