using System.ComponentModel.DataAnnotations;

namespace RIRules.Models
{
    
    public class RegulationsViewModel
    {
        [Required(ErrorMessage = "Organization Id is required")]
        [Range(108, 108, ErrorMessage = "Only Organization Id 108 is allowed")]
        public int? OrganizationId { get; set; }

        [Required(ErrorMessage = "Type is required")]
        public string Type { get; set; } = "active";

        public string? Keyword { get; set; }
    }

    
    public class RegulationSearchInput
    {
        public string Type { get; set; } = "active";  
        public int OrganizationId { get; set; } = 108;
        public string? Keyword { get; set; }
    }

    
    public class RegulationResultVm
    {
        public string RegulationId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Agency { get; set; }
        public string? Citation { get; set; }
        public string? Url { get; set; }

        
        public string? OrganizationName { get; set; }
        public string? OrganizationWebsite { get; set; }
        public string? Chapter { get; set; }
        public string? ChapterName { get; set; }
        public string? Subchapter { get; set; }
        public string? SubchapterName { get; set; }
    }

    
    public class RegulationsSearchResultVm
    {
        public RegulationSearchInput Input { get; set; } = new();
        public List<RegulationResultVm> Results { get; set; } = new();
    }
}
