using AlcoholService.Entities;
using AlcoholService.Entities.ValueObjects.Groups;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlcoholService.Infrastructure.Postgres.Configurations
{
    public class GroupConfiguration : IEntityTypeConfiguration<Group>
    {
        public void Configure(EntityTypeBuilder<Group> builder)
        {
            builder.ToTable("groups");

            builder.HasKey(g => g.Id).HasName("pk_groups");

            builder.Property(g => g.Id)
                .HasConversion(g => g.Value, id => GroupId.GetCurrent(id))
                .HasColumnName("id");

            builder.OwnsOne(g => g.Name, nb =>
            {
                nb.Property(n => n.Name)
                    .IsRequired()
                    .HasMaxLength(LengthConsts.LENGTH_100)
                    .HasColumnName("name");

                nb.HasIndex(n => new { n.Name })
                    .IsUnique();
            });

            builder.Navigation(g => g.Parent).IsRequired(false);
            builder.HasIndex(g => g.ParentId);

            builder.Property(g => g.ParentId)
                .IsRequired(false)
                .HasColumnName("parent_id");

            builder
                .HasOne(g => g.Parent)
                .WithMany(g => g.Childrens)
                .HasForeignKey(g => g.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(g => g.IsActive)
                .IsRequired()
                .HasColumnName("is_active");

            builder.Property(g => g.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            builder.Property(g => g.UpdatedAt)
                .IsRequired()
                .HasColumnName("updated_at");

            builder.HasMany(g => g.Alcohols)
                .WithOne()
                .HasForeignKey(ag => ag.GroupId);
        }
    }
}