using Microsoft.EntityFrameworkCore;
using RecruiterPortal.Models;

namespace RecruiterPortal.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<CandidateSubmission> CandidateSubmissions => Set<CandidateSubmission>();
    }
}