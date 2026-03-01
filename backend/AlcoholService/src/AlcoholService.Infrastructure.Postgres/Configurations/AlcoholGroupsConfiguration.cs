using AlcoholService.Entities;
using AlcoholService.Entities.ValueObjects.Alcohols;
using AlcoholService.Entities.ValueObjects.Groups;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlcoholService.Infrastructure.Postgres.Configurations
{
    public class AlcoholGroupsConfiguration : IEntityTypeConfiguration<AlcoholGroup>
    {
        public void Configure(EntityTypeBuilder<AlcoholGroup> builder)
        {
            builder.ToTable("alcohol_groups");

            builder
                .HasKey(ag => new { ag.AlcoId, ag.GroupId })
                .HasName("pk_alcohol_groups");

            builder.Property(ag => ag.AlcoId)
                .IsRequired()
                .HasConversion(
                    value => value.Value,
                    value => AlcoId.GetCurrent(value))
                .HasColumnName("alcohol_id");

            builder.Property(ag => ag.GroupId)
                .IsRequired()
                .HasConversion(
                    value => value.Value,
                    value => GroupId.GetCurrent(value))
                .HasColumnName("group_id");

            builder.Property(ag => ag.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            builder.Property(ag => ag.UpdatedAt)
                .IsRequired()
                .HasColumnName("updated_at");

            builder.HasIndex(ag => new { ag.AlcoId, ag.GroupId }).IsUnique();
        }
    }
}
