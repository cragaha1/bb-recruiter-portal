using System;
using System.ComponentModel.DataAnnotations;

namespace RecruiterPortal.Models
{
    public class CandidateSubmission
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string CandidateName { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string Phone { get; set; } = string.Empty;
        [StringLength(150)]
        public string? Role { get; set; }

        [StringLength(150)]
        public string? EmployerName { get; set; }

        [EmailAddress]
        [StringLength(150)]
        public string? Email { get; set; }

        [StringLength(255)]
        public string? ResumeFileName { get; set; }

        [StringLength(255)]
        public string? StoredFileName { get; set; }

        [StringLength(500)]
        public string? ResumeFilePath { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}