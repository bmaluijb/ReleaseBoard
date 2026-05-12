using Microsoft.EntityFrameworkCore;
using ReleaseBoard.Domain.Entities;

namespace ReleaseBoard.Infrastructure.Data;

public sealed class ReleaseBoardDbContext(DbContextOptions<ReleaseBoardDbContext> options) : DbContext(options)
{
    public DbSet<ReleaseTrain> ReleaseTrains => Set<ReleaseTrain>();
    public DbSet<ReleaseCandidate> ReleaseCandidates => Set<ReleaseCandidate>();
    public DbSet<WorkItem> WorkItems => Set<WorkItem>();
    public DbSet<DeploymentEnvironment> DeploymentEnvironments => Set<DeploymentEnvironment>();
    public DbSet<Approval> Approvals => Set<Approval>();
    public DbSet<Incident> Incidents => Set<Incident>();
    public DbSet<TimelineEvent> TimelineEvents => Set<TimelineEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ReleaseTrain>(entity =>
        {
            entity.Property(train => train.Name).HasMaxLength(120);
            entity.Property(train => train.TeamName).HasMaxLength(120);
            entity.Property(train => train.ProgramIncrement).HasMaxLength(40);
        });

        modelBuilder.Entity<ReleaseCandidate>(entity =>
        {
            entity.Property(candidate => candidate.Name).HasMaxLength(160);
            entity.Property(candidate => candidate.Version).HasMaxLength(40);
            entity.Property(candidate => candidate.Owner).HasMaxLength(120);
            entity.Property(candidate => candidate.Summary).HasMaxLength(600);
            entity.HasMany(candidate => candidate.WorkItems).WithOne(item => item.ReleaseCandidate).HasForeignKey(item => item.ReleaseCandidateId).OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(candidate => candidate.Environments).WithOne(environment => environment.ReleaseCandidate).HasForeignKey(environment => environment.ReleaseCandidateId).OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(candidate => candidate.Approvals).WithOne(approval => approval.ReleaseCandidate).HasForeignKey(approval => approval.ReleaseCandidateId).OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(candidate => candidate.Incidents).WithOne(incident => incident.ReleaseCandidate).HasForeignKey(incident => incident.ReleaseCandidateId).OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(candidate => candidate.TimelineEvents).WithOne(item => item.ReleaseCandidate).HasForeignKey(item => item.ReleaseCandidateId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}