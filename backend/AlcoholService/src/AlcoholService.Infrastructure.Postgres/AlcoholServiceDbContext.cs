using AlcoholService.Core.Database;
using AlcoholService.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Wolverine.EntityFrameworkCore;

namespace AlcoholService.Infrastructure.Postgres
{
    public class AlcoholServiceDbContext: DbContext, IReadDbContext
    {
        private readonly string _connectionString;

        public AlcoholServiceDbContext(string connectionString)
        {
            _connectionString = connectionString;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(_connectionString);
            optionsBuilder.UseLoggerFactory(CreateLoggerFactory()); // логирование в консольку
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasPostgresExtension("ltree");
            modelBuilder.MapWolverineEnvelopeStorage();
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AlcoholServiceDbContext).Assembly);
        }

        private ILoggerFactory CreateLoggerFactory() =>
            LoggerFactory.Create(builder => { builder.AddConsole(); });

        public DbSet<Alcohol> Alcohols => Set<Alcohol>();

        public DbSet<Group> Groups => Set<Group>();

        public DbSet<AlcoholGroup> AlcoholGroups => Set<AlcoholGroup>();

        public IQueryable<Alcohol> AlcoholsRead => Set<Alcohol>().AsNoTracking();

        public IQueryable<Group> GroupsRead => Set<Group>().AsNoTracking();

        public IQueryable<AlcoholGroup> AlcoholGroupsRead => Set<AlcoholGroup>().AsNoTracking();
    }
}