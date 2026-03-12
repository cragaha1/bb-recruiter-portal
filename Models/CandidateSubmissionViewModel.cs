using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace RecruiterPortal.Models
{
    public class CandidateSubmissionViewModel
    {
        [Required]
        [Display(Name = "Candidate Name")]
        public string CandidateName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Phone")]
        public string Phone { get; set; } = string.Empty;
        [Display(Name = "Role")]
        public string? Role { get; set; }

        [Display(Name = "Employer Name (Optional)")]
        public string? EmployerName { get; set; }

        [EmailAddress]
        [Display(Name = "Email (Optional)")]
        public string? Email { get; set; }

        [Required]
        [Display(Name = "Resume")]
        public IFormFile? ResumeFile { get; set; }
    }
}