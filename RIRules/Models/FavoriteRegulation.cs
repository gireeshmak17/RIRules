using System;

namespace RIRules.Models
{
    public class FavoriteRegulation
    {
        public string RegulationId { get; set; } = "";
        public string Title { get; set; } = "";

        public string? Agency { get; set; }
        public string? Citation { get; set; }
        public string? Url { get; set; }

        public int OrganizationId { get; set; }
        public string? OrganizationName { get; set; }
        public string? OrganizationWebsite { get; set; }
        public string? Chapter { get; set; }
        public string? ChapterName { get; set; }
        public string? Subchapter { get; set; }
        public string? SubchapterName { get; set; }

        public DateTime SavedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
