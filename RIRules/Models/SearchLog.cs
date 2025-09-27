using System;
using System.ComponentModel.DataAnnotations;

namespace RIRules.Models
{
    public class SearchLog
    {
        public int Id { get; set; }

        [Required] public string Type { get; set; } = "";   // active/proposed/emergency/inactive
        [Required] public int OrganizationId { get; set; }

        public string? Keyword { get; set; }

        public DateTime SearchedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
